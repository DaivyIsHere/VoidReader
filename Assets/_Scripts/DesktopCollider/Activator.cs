using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Activator : MonoBehaviour
{
    public GameObject targetVisual;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other) 
    {
        if(other.GetComponent<PlayerDesktop>())
        {
            targetVisual.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other) 
    {
        if(other.GetComponent<PlayerDesktop>())
        {
            targetVisual.SetActive(false);
        }
    }
}
