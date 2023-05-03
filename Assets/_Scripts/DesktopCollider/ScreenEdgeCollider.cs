using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenEdgeCollider : MonoBehaviour
{
    private float colliderExtend = 5f;

    void Start()
    {
        CreateColldiers();
    }

    public void CreateColldiers()
    {
        Camera cam = Camera.main;
        BoxCollider2D topCollider = this.gameObject.AddComponent<BoxCollider2D>();
        BoxCollider2D btmCollider = this.gameObject.AddComponent<BoxCollider2D>();
        BoxCollider2D leftCollider = this.gameObject.AddComponent<BoxCollider2D>();
        BoxCollider2D rightCollider = this.gameObject.AddComponent<BoxCollider2D>();
        
        Vector3 cameraPos = Camera.main.transform.position;
        Vector2 screenExtend;
        screenExtend.x = Vector2.Distance (cam.ScreenToWorldPoint(new Vector2(0,0)),cam.ScreenToWorldPoint(new Vector2(Screen.width, 0))) * 0.5f;
        screenExtend.y = Vector2.Distance (cam.ScreenToWorldPoint(new Vector2(0,0)),cam.ScreenToWorldPoint(new Vector2(0, Screen.height))) * 0.5f;
        
        topCollider.size = new Vector2(screenExtend.x * 2, colliderExtend);
        topCollider.offset = new Vector2(cameraPos.x, cameraPos.y + screenExtend.y + (topCollider.size.y * 0.5f));
        btmCollider.size = new Vector2(screenExtend.x * 2, colliderExtend);
        btmCollider.offset = new Vector2(cameraPos.x, cameraPos.y - screenExtend.y - (btmCollider.size.y * 0.5f));
        leftCollider.size = new Vector2(colliderExtend, screenExtend.y * 2);
        leftCollider.offset = new Vector2(cameraPos.x - screenExtend.x - (leftCollider.size.x * 0.5f), cameraPos.y);
        rightCollider.size = new Vector2(colliderExtend, screenExtend.y * 2);
        rightCollider.offset = new Vector2(cameraPos.x + screenExtend.x + (rightCollider.size.x * 0.5f), cameraPos.y);

    }
}
