using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Greenhouse : MonoBehaviour
{
    public static Greenhouse instance;

    private void Awake()
    {
        if (!instance)
            instance = this;
    }

    public Transform startPos;
    public Transform potContainer;
    public GameObject potPref;

    void Start()
    {
        IniAllPots();
    }

    public void IniAllPots()
    {
        int potNum = 1;
        foreach (var item in PlayerProgress.instance.allItems)
        {
            if (item.itemName == "Plant Pot" && item.bought)
                potNum += 1;
        }

        for (int i = 0; i < potNum; i++)
        {
            Instantiate(potPref, startPos.position + new Vector3(1.5f, 0, 0) * i, Quaternion.identity, potContainer);
        }
    }

    public void OnBuyPot()
    {
        Instantiate(potPref, new Vector3(0f, 0, 0), Quaternion.identity, potContainer);
    }
}
