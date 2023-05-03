using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragObject : MonoBehaviour
{
    public bool isDragging = false;

    void Start()
    {

    }

    void Update()
    {
        if (isDragging)
        {
            if (!Input.GetMouseButton(0))
            {
                isDragging = false;
            }
            else
            {
                Camera mainCam = Camera.main;
                Vector3 mousePos = Input.mousePosition;
                mousePos.z = mainCam.nearClipPlane;
                Vector3 mouseWorldPosition = mainCam.ScreenToWorldPoint(mousePos);

                mouseWorldPosition.z = this.transform.position.y;
                transform.position = mouseWorldPosition;
            }
        }

        if (Input.GetMouseButtonDown(0))
        {
            Camera mainCam = Camera.main;
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = mainCam.nearClipPlane;
            Vector3 mouseWorldPosition = mainCam.ScreenToWorldPoint(mousePos);

            Collider2D[] colliders = Physics2D.OverlapPointAll(mouseWorldPosition);

            foreach (var c in colliders)
            {
                if (c.GetComponent<DragObject>())
                {
                    if (c.gameObject == this.gameObject)
                    {
                        isDragging = true;
                    }
                    break;
                }
            }
        }
    }

    void OnDisable()
    {
        isDragging = false;
    }
}
