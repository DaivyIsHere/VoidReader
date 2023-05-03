using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisableInBatchmode : MonoBehaviour
{
    void Awake() 
    {
        if(Application.isBatchMode)
        {
            gameObject.SetActive(false);
        }    
    }
}
