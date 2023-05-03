using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    private Vector3 originalPos;
    public Vector3 offset;
    
    public Transform Desktop;
    public Transform Void;

    public bool followPlayer = false;
    public GameObject playerObject;

    private void Start() 
    {
        originalPos = transform.position;
        offset = new Vector3(0,0,originalPos.z);
    }

    private void LateUpdate() 
    {
        if(followPlayer && playerObject)
        {
            transform.position = playerObject.transform.position + offset;
        }
        else
        {
            FocusDesktop();
        }
    }

    public void FocusDesktop()
    {
        transform.position = Desktop.position + offset;//new Vector3(Desktop.position.x, Desktop.position.y, originalPos.z);
    }

    public void FocusVoid()
    {
        followPlayer = true;
        //transform.position = new Vector3(Void.position.x, Void.position.y, originalPos.z);
    }
}
