using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopActivator : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other) 
    {
        if(other.GetComponent<PlayerDesktop>())
        {
            Shop.instance.OnEnterShop();
        }
    }

    private void OnTriggerExit2D(Collider2D other) 
    {
        if(other.GetComponent<PlayerDesktop>())
        {
            Shop.instance.OnLeaveShop();
        }
    }
}
