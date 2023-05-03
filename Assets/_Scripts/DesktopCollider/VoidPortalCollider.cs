using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VoidPortalCollider : MonoBehaviour
{
    public float colliderWidthPortion = 0.1f;//collider width = 1/colliderPortion
    public float colliderHeightPortion = 0.15f;

    public Vector2 offset;
    public TaskBarCollider taskBarCollider;

    void Start()
    {
        offset.y += taskBarCollider.GetTaskBarHeight();
        CreateColldier();
    }

    public void CreateColldier()
    {
        Camera cam = Camera.main;
        BoxCollider2D collider = this.gameObject.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;

        Vector3 cameraPos = Camera.main.transform.position;
        Vector2 screenExtend;
        screenExtend.x = Vector2.Distance(cam.ScreenToWorldPoint(new Vector2(0, 0)), cam.ScreenToWorldPoint(new Vector2(Screen.width, 0))) * 0.5f;
        screenExtend.y = Vector2.Distance(cam.ScreenToWorldPoint(new Vector2(0, 0)), cam.ScreenToWorldPoint(new Vector2(0, Screen.height))) * 0.5f;
        transform.localScale = new Vector2(screenExtend.x * 2 * colliderWidthPortion, screenExtend.y * 2 * colliderHeightPortion);
        transform.position = offset + new Vector2(cameraPos.x + screenExtend.x - (transform.localScale.x * 0.5f), cameraPos.y - screenExtend.y + (transform.localScale.y * 0.5f));
    }
}
