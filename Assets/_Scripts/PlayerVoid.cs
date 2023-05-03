using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;
using FishNet.Connection;
using FishNet.Object.Synchronizing;
using DG.Tweening;

public class PlayerVoid : NetworkBehaviour
{
    //[SerializeField]
    //private float movementSpeed;
    [SerializeField]
    private float groundCheckRadius;
    [SerializeField]
    private float jumpForce;
    [SerializeField]
    private float slopeCheckDistance;
    [SerializeField]
    private float maxSlopeAngle;
    [SerializeField]
    private Transform groundCheck;
    [SerializeField]
    private LayerMask whatIsGround;
    [SerializeField]
    private PhysicsMaterial2D noFriction;
    [SerializeField]
    private PhysicsMaterial2D fullFriction;

    private float xInput;
    private float slopeDownAngle;
    private float slopeSideAngle;
    private float lastSlopeAngle;

    private int facingDirection = 1;

    [SerializeField]
    private bool isGrounded;
    [SerializeField]
    private bool isOnSlope;
    [SerializeField]
    private bool isJumping;
    [SerializeField]
    private bool canWalkOnSlope;
    [SerializeField]
    private bool canJump;

    public bool canMove;

    private Vector2 newVelocity;
    private Vector2 newForce;
    private Vector2 capsuleColliderSize;

    private Vector2 slopeNormalPerp;

    public Rigidbody2D rb2d;

    //Progress
    public float movementSpeed = 2f;

    public float totalFlyTime = 0f;

    [field: SyncVar(OnChange = nameof(OnSetLight))]
    public int lightRadius { get; [ServerRpc] set; } = 2;
    [field: SyncVar(OnChange = nameof(OnSetSpecialEffect))]
    public bool hasSpeicalEffect { get; [ServerRpc] set; } = false;
    [field: SyncVar(OnChange = nameof(OnSetSpecialSkin))]
    public bool hasSpecialSKin { get; [ServerRpc] set; } = false;

    //fly
    public bool canFly;
    public float currentFlytime = 0f;
    public float flySpeed;
    public bool isPressingFly;
    public ParticleSystem hoverParticle;

    [field: SyncVar(OnChange = nameof(OnFlyingChange))]
    public bool isFlying { get; [ServerRpc] set; } = false;

    //plant
    public VoidPlant targetPlant;

    //portal
    public bool isOnPortal = false;

    //light
    public SpriteRenderer lightSource;
    public Color defaultLightColor;
    public Color betterLightColor;

    public SpriteRenderer playerSprite;
    public Sprite defaultSkin;
    public Sprite specialSkin;

    public ParticleSystem defaultParticle;
    public ParticleSystem specialParticle;

    //animation
    [field: SyncVar]
    public bool isMoving { get; [ServerRpc] set; }
    //[SyncVar]
    //public bool isMoving;
    public Transform playerSpriteRoot;
    public Sequence playerMoveAnimation;

    public GameObject audioBGM;

    public override void OnStartClient()
    {
        base.OnStartClient();
        if (IsOwner)
        {
            PlayerDesktop.instance.OnEnterVoid();
            Camera.main.GetComponent<CameraController>().playerObject = this.gameObject;
            SetProgress();
            audioBGM.SetActive(true);
        }
        else
        {
            rb2d.isKinematic = true;
            rb2d.simulated = false;
        }
    }

    public override void OnStopClient()
    {
        base.OnStopClient();
        if (IsOwner)
        {
            if (PlayerDesktop.instance)
                PlayerDesktop.instance.OnLeaveVoid();
        }
    }

    void OnDestroy() 
    {
        if (playerSpriteRoot && IsPlayingMoveAnimation())
            playerMoveAnimation.Kill();    
    }

    void Start()
    {

    }

    void Update()
    {
        if (IsOwner)
        {
            if (canMove)
                CheckInput();

            HarvestPlant();
            OnHomePortal();
        }

        HandlePlayerAnimation();
    }

    void FixedUpdate()
    {
        if (IsOwner && canMove)
        {
            CheckGround();
            SlopeCheck();
            ApplyMovement();
        }
    }

    private void CheckInput()
    {
        xInput = Input.GetAxisRaw("Horizontal");

        if (Mathf.Abs(xInput) > 0.1f)
        {
            if (!isMoving)//prevent sending Rpc every set
                isMoving = true;
        }
        else
        {
            if (isMoving)//prevent sending Rpc every set
                isMoving = false;
        }

        if (xInput == 1 && facingDirection == -1)
        {
            Flip();
        }
        else if (xInput == -1 && facingDirection == 1)
        {
            Flip();
        }

        if (Input.GetButtonDown("Jump"))
        {
            Jump();
        }

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            currentFlytime += Time.deltaTime;
            isPressingFly = true;
        }
        else
        {
            isPressingFly = false;
        }

    }

    private void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, whatIsGround);

        if (rb2d.velocity.y <= 0.0f)
        {
            isJumping = false;
        }

        if (isGrounded && !isJumping && slopeDownAngle <= maxSlopeAngle)
        {
            canJump = true;
        }

        if (isGrounded)
        {
            currentFlytime = 0f;
        }
    }

    private void SlopeCheck()
    {
        Vector2 checkPos = transform.position - (Vector3)(new Vector2(0.0f, capsuleColliderSize.y / 2));

        SlopeCheckHorizontal(checkPos);
        SlopeCheckVertical(checkPos);
    }

    private void SlopeCheckHorizontal(Vector2 checkPos)
    {
        RaycastHit2D slopeHitFront = Physics2D.Raycast(checkPos, transform.right, slopeCheckDistance, whatIsGround);
        RaycastHit2D slopeHitBack = Physics2D.Raycast(checkPos, -transform.right, slopeCheckDistance, whatIsGround);

        if (slopeHitFront)
        {
            isOnSlope = true;

            slopeSideAngle = Vector2.Angle(slopeHitFront.normal, Vector2.up);

        }
        else if (slopeHitBack)
        {
            isOnSlope = true;

            slopeSideAngle = Vector2.Angle(slopeHitBack.normal, Vector2.up);
        }
        else
        {
            slopeSideAngle = 0.0f;
            isOnSlope = false;
        }

    }

    private void SlopeCheckVertical(Vector2 checkPos)
    {
        RaycastHit2D hit = Physics2D.Raycast(checkPos, Vector2.down, slopeCheckDistance, whatIsGround);

        if (hit)
        {

            slopeNormalPerp = Vector2.Perpendicular(hit.normal).normalized;

            slopeDownAngle = Vector2.Angle(hit.normal, Vector2.up);

            if (slopeDownAngle != lastSlopeAngle)
            {
                isOnSlope = true;
            }

            lastSlopeAngle = slopeDownAngle;

            Debug.DrawRay(hit.point, slopeNormalPerp, Color.blue);
            Debug.DrawRay(hit.point, hit.normal, Color.green);

        }

        if (slopeDownAngle > maxSlopeAngle || slopeSideAngle > maxSlopeAngle)
        {
            canWalkOnSlope = false;
        }
        else
        {
            canWalkOnSlope = true;
        }

        if (isOnSlope && canWalkOnSlope && xInput == 0.0f)
        {
            rb2d.sharedMaterial = fullFriction;
        }
        else
        {
            rb2d.sharedMaterial = noFriction;
        }
    }

    private void Jump()
    {
        if (canJump)
        {
            canJump = false;
            isJumping = true;
            newVelocity.Set(0.0f, 0.0f);
            rb2d.velocity = newVelocity;
            newForce.Set(0.0f, jumpForce);
            rb2d.AddForce(newForce, ForceMode2D.Impulse);
        }
    }

    private void ApplyMovement()
    {
        bool flying = false;

        if (isPressingFly && (currentFlytime < totalFlyTime))
        {
            newVelocity.Set(movementSpeed * xInput, flySpeed);
            rb2d.velocity = newVelocity;
            flying = true;
        }
        else if (isGrounded && !isOnSlope && !isJumping) //if not on slope
        {
            newVelocity.Set(movementSpeed * xInput, 0.0f);
            rb2d.velocity = newVelocity;
        }
        else if (isGrounded && isOnSlope && canWalkOnSlope && !isJumping) //If on slope
        {
            newVelocity.Set(movementSpeed * slopeNormalPerp.x * -xInput, movementSpeed * slopeNormalPerp.y * -xInput);
            rb2d.velocity = newVelocity;
        }
        else if (!isGrounded) //If in air
        {
            newVelocity.Set(movementSpeed * xInput, rb2d.velocity.y);
            rb2d.velocity = newVelocity;
        }

        if (isFlying != flying)//prevent sending Rpc every set
            isFlying = flying;
    }

    private void Flip()
    {
        facingDirection *= -1;
        //playerSprite.flipX = !playerSprite.flipX;
        transform.Rotate(0.0f, 180.0f, 0.0f);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }

    public void SetProgress()
    {
        if (!PlayerProgress.instance)
            return;

        PlayerProgress pg = PlayerProgress.instance;
        totalFlyTime = 0f;
        movementSpeed = 2f;
        lightRadius = 2;
        hasSpeicalEffect = false;
        hasSpecialSKin = false;

        if (pg.HasItem("Speed+"))
            movementSpeed = 3f;
        if (pg.HasItem("Speed++"))
            movementSpeed = 4f;

        if (pg.HasItem("Void Lantern"))
            lightRadius = 3;
        if (pg.HasItem("Void Lantern+"))
            lightRadius = 4;
        if (pg.HasItem("Void Lantern++"))
            lightRadius = 6;

        if (pg.HasItem("Jetpack S"))
            totalFlyTime = 1;
        if (pg.HasItem("Jetpack M"))
            totalFlyTime = 2;
        if (pg.HasItem("Jetpack L"))
            totalFlyTime = 3;
        if (pg.HasItem("Jetpack XL"))
            totalFlyTime = 5;

        if (pg.HasItem("Special Effect"))
            hasSpeicalEffect = true;
        if (pg.HasItem("Special Skin"))
            hasSpecialSKin = true;
    }

    public void OnSetLight(int prev, int next, bool asServer)
    {
        lightSource.transform.localScale = next * Vector3.one;
        if (next >= 5)
            lightSource.color = betterLightColor;
        else
            lightSource.color = defaultLightColor;
    }

    public void OnSetSpecialSkin(bool prev, bool next, bool asServer)
    {
        if (next)
            playerSprite.sprite = specialSkin;
        else
            playerSprite.sprite = defaultSkin;
    }

    public void OnSetSpecialEffect(bool prev, bool next, bool asServer)
    {
        if (next)
        {
            defaultParticle.gameObject.SetActive(false);
            specialParticle.gameObject.SetActive(true);
        }
        else
        {
            defaultParticle.gameObject.SetActive(true);
            specialParticle.gameObject.SetActive(false);
        }
    }

    public void HarvestPlant()
    {
        if (!targetPlant)
            return;

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            targetPlant.RpcHarvestPlant(this);
        }
    }

    public void OnHomePortal()
    {
        if (Input.GetKeyDown(KeyCode.R))
            NetworkHud.instacne.OnClick_Client();

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            if (isOnPortal)
                NetworkHud.instacne.OnClick_Client();
        }
    }

    [TargetRpc]
    public void RpcHarvestSuccessful(NetworkConnection conn, string plantName)
    {
        print("Harvested " + plantName);
        PlayerProgress.instance.AddSeed(plantName);
    }

    public void OnFlyingChange(bool prev, bool next, bool asServer)
    {
        if (next)
            hoverParticle.Play();
        else
            hoverParticle.Stop();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsOwner)
            return;

        if (other.GetComponent<VoidPlant>())
        {
            targetPlant = other.GetComponent<VoidPlant>();
        }

        if (other.GetComponent<VoidHomePortal>())
            isOnPortal = true;

    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!IsOwner)
            return;

        if (other.GetComponent<VoidPlant>())
        {
            targetPlant = null;
        }

        if (other.GetComponent<VoidHomePortal>())
            isOnPortal = false;
    }

    //Animation
    public void HandlePlayerAnimation()
    {
        if (!isMoving)
        {
            if (IsPlayingMoveAnimation())
                StopMoveAnimation();
        }
        else
        {
            if (!IsPlayingMoveAnimation())
                PlayMoveAnimation();
        }
    }

    public void PlayerMoveAnimation()
    {
        playerMoveAnimation = DOTween.Sequence();
        playerMoveAnimation.Append(playerSpriteRoot.DOLocalRotate(new Vector3(0, 0, 5f), 0.5f).SetEase(Ease.InOutSine));
        playerMoveAnimation.Append(playerSpriteRoot.DOLocalRotate(new Vector3(0, 0, -5f), 0.5f).SetEase(Ease.InOutSine));
        playerMoveAnimation.OnComplete(() => PlayerMoveAnimation());
    }

    public bool IsPlayingMoveAnimation()
    {
        return playerMoveAnimation.IsActive();
    }

    public void StopMoveAnimation()
    {
        if (IsPlayingMoveAnimation())
            playerMoveAnimation.Kill();

        playerSpriteRoot.DOLocalRotate(new Vector3(0, 0, 0f), 0.5f);
        //moveAnimateTarget.localEulerAngles = Vector3.zero;
    }

    public void PlayMoveAnimation()
    {
        PlayerMoveAnimation();
    }


}
