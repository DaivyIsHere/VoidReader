using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataInventory : MonoBehaviour
{
    public static DataInventory instance;

    void Awake() 
    {
        if(!instance)
            instance = this;
    }
    
    public Transform dataContainer;
    public GameObject dataDisplayPref;

    void Start()
    {
        ContructInventory();
    }

    void Update()
    {

    }

    void OnEnable() 
    {
        ContructInventory();
    }

    public void ContructInventory()
    {
        DecontructInventory();

        foreach (var data in PlayerProgress.instance.inventoryData.data)
        {
            GameObject dataDisplay = Instantiate(dataDisplayPref, dataContainer);
            dataDisplay.GetComponent<DataDisplay>().UpdateDisplay(data);
        }
    }

    public void DecontructInventory()
    {
        for (int i = 0; i < dataContainer.childCount; i++)
        {
            Destroy(dataContainer.GetChild(i).gameObject);
        }
    }
}
