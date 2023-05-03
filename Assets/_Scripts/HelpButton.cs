using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelpButton : MonoBehaviour
{
    public GameObject voidHelp;
    public GameObject desktopHelp;

    public bool show = false;
    
    public void TogglePanel()
    {
        if(!show)
        {
            show = true;
            voidHelp.SetActive(false);
            desktopHelp.SetActive(false);

            if(PlayerDesktop.instance.canMove)//In desktop
                desktopHelp.SetActive(true);
            else
                voidHelp.SetActive(true);//In void
        }
        else
        {
            show = false;
            voidHelp.SetActive(false);
            desktopHelp.SetActive(false);
        }
    }
}
