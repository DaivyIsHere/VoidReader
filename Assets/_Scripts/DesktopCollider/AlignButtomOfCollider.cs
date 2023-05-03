using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlignButtomOfCollider : MonoBehaviour
{
    public Transform targetCollider;

    private void Update() 
    {
        if(targetCollider)
        {
            Vector2 offset = new Vector2(0,-targetCollider.lossyScale.y * 0.5f);
            transform.position = (Vector2)targetCollider.transform.position + offset;
        }    
    }
}
