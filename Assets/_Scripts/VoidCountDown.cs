using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;

public class VoidCountDown : MonoBehaviour
{
    public TMP_Text countDownText;

    void Update()
    {
        countDownText.gameObject.SetActive(PlayerDesktop.instance.canMove);
        DisplayCountdown();
    }

    public void DisplayCountdown()
    {
        if (!PlayerPrefs.HasKey("nextVoidRespawn"))
        {
            countDownText.text = "";
            return;
        }

        DateTime nextSpawnTime = DateTime.Parse(PlayerPrefs.GetString("nextVoidRespawn"));
        if (DateTime.UtcNow > nextSpawnTime)
        {
            countDownText.text = "Void Refresh In\n" + new TimeSpan(0, 0, 0).ToString("hh\\:mm\\:ss");
        }
        else
        {
            TimeSpan diff = nextSpawnTime - DateTime.UtcNow;
            countDownText.text = "Void Refresh In\n" + diff.ToString("hh\\:mm\\:ss");
        }
    }
}
