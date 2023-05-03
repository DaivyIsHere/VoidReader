using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class PlayerDesktop : MonoBehaviour
{
    public static PlayerDesktop instance;

    void Awake()
    {
        if (!instance)
            instance = this;
    }

    public GameObject focusIndicator;

    public float moveSpeed = 5;
    private Vector2 movementInput;

    public float jumpForce = 5;

    public bool isAtHome;
    public bool isAtPortal;

    public bool canMove = true;
    public bool isShowingBuilding = true;

    public SpriteRenderer greenHouseBuilding;
    public SpriteRenderer shopBuilding;
    public SpriteRenderer voidPortalBuilding;

    public bool isMoving;
    public SpriteRenderer playerSprite;
    public Transform moveAnimateTarget;
    public Sequence playerMoveAnimation;

    public GameObject voidCD;
    public GameObject help;

    void Start()
    {
        IndicatorHover();
        PlayerMoveAnimation();
    }

    void Update()
    {
        if (canMove)
        {
            Jump();
            OnPortal();
        }

        ChangeColor();

        if (isShowingBuilding && isAtHome)
        {
            ShowHideDesktopBuilding(false);
            isShowingBuilding = false;
        }
        else if (!isShowingBuilding && !isAtHome)
        {
            ShowHideDesktopBuilding(true);
            isShowingBuilding = true;
        }

        HandlePlayerAnimation();
    }

    void FixedUpdate()
    {
        if (canMove)
            Movement();
    }

    void OnDestroy() 
    {
        if (moveAnimateTarget && IsPlayingMoveAnimation())
            playerMoveAnimation.Kill();    
    }

    public void ChangeColor()
    {
        if (isAtHome)
        {
            playerSprite.color = new Color(1, 1, 1, 0.5f);
            if (isAtPortal)
            {
                playerSprite.color = new Color(1, 1, 1, 1f);
            }
            voidCD.SetActive(false);
            help.SetActive(false);
        }
        else
        {
            playerSprite.color = new Color(1, 1, 1, 1f);
            voidCD.SetActive(true);
            help.SetActive(true);
        }
    }

    public void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GetComponent<Rigidbody2D>().velocity = new Vector2(0, jumpForce * 1);
        }
    }

    public void OnPortal()
    {
        if (!isAtPortal)
            return;

        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            TryEnterVoid();
        }
    }

    public void Movement()
    {
        float xMove = Input.GetAxis("Horizontal");
        //float yMove = Input.GetAxis("Vertical");
        if(Mathf.Abs(xMove) > 0.1f)
            isMoving = true;
        else
            isMoving = false;

        if (xMove > 0.1f)
            playerSprite.flipX = false;
        else if (xMove < -0.1f)
            playerSprite.flipX = true;

        movementInput = new Vector2(xMove, 0);

        transform.position += (Vector3)movementInput * moveSpeed * Time.deltaTime;
    }

    public void TryEnterVoid()
    {
        NetworkHud.instacne.OnClick_Client();
    }

    public void OnEnterVoid()
    {
        Camera.main.GetComponent<CameraController>().FocusVoid();
        WindowDisplay.instance.forceFocus = true;
        canMove = false;
        //TODO set window to normal
    }

    public void OnLeaveVoid()
    {
        if (Camera.main && Camera.main.GetComponent<CameraController>())
            Camera.main.GetComponent<CameraController>().FocusDesktop();

        WindowDisplay.instance.forceFocus = false;
        canMove = true;
        //TODO set window to normal
    }

    void OnApplicationFocus(bool hasFocus)
    {
        focusIndicator.SetActive(!hasFocus);
    }

    public void IndicatorHover()
    {
        focusIndicator.transform.DOLocalMoveY(focusIndicator.transform.localPosition.y + 0.1f, 1).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<HomeCollider>())
            isAtHome = true;
        if (other.GetComponent<VoidPortalCollider>())
            isAtPortal = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<HomeCollider>())
            isAtHome = false;
        if (other.GetComponent<VoidPortalCollider>())
            isAtPortal = false;
    }

    public void ShowHideDesktopBuilding(bool show)
    {
        if (show)
        {
            greenHouseBuilding.DOFade(1, 1).SetEase(Ease.InOutSine);
            shopBuilding.DOFade(1, 1).SetEase(Ease.InOutSine);
            voidPortalBuilding.DOFade(1, 1).SetEase(Ease.InOutSine);
        }
        else
        {
            greenHouseBuilding.DOFade(0, 1).SetEase(Ease.InOutSine);
            shopBuilding.DOFade(0, 1).SetEase(Ease.InOutSine);
            voidPortalBuilding.DOFade(0, 1).SetEase(Ease.InOutSine);
        }
    }

    public void HandlePlayerAnimation()
    {
        if(!isMoving)
        {
            if(IsPlayingMoveAnimation())
                StopMoveAnimation();
        }
        else
        {   
            if(!IsPlayingMoveAnimation())
                PlayMoveAnimation();
        }
    }

    public void PlayerMoveAnimation()
    {
        playerMoveAnimation = DOTween.Sequence();
        playerMoveAnimation.Append(moveAnimateTarget.DOLocalRotate(new Vector3(0, 0, 5f), 0.5f).SetEase(Ease.InOutSine));
        playerMoveAnimation.Append(moveAnimateTarget.DOLocalRotate(new Vector3(0, 0, -5f), 0.5f).SetEase(Ease.InOutSine));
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
        
        moveAnimateTarget.DOLocalRotate(new Vector3(0, 0, 0f), 0.5f);
        //moveAnimateTarget.localEulerAngles = Vector3.zero;
    }

    public void PlayMoveAnimation()
    {
        PlayerMoveAnimation();
    }

}
