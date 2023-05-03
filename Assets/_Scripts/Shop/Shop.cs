using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shop : MonoBehaviour
{
    public static Shop instance;

    private void Awake()
    {
        if (!instance)
            instance = this;
    }

    public GameObject shopVisual;
    public Transform itemContainer;
    public GameObject itemPref;
    public GameObject inventory;

    void Start()
    {
        
    }

    void Update() 
    {
        
    }

    public void OnEnterShop()
    {
        shopVisual.SetActive(true);
        ContructShopItems();
        inventory.SetActive(true);
    }

    public void OnLeaveShop()
    {
        shopVisual.SetActive(false);
        DeconstructShopItems();
        inventory.SetActive(false);
    }

    public void ContructShopItems()
    {
        DeconstructShopItems();

        foreach (var item in PlayerProgress.instance.allItems)
        {
            if (!item.bought)
            {
                GameObject itemObject = Instantiate(itemPref, itemContainer);
                itemObject.GetComponent<ShopItem>().item = item;
                itemObject.GetComponent<ShopItem>().UpdateDisplay();
            }
        }
    }

    public void DeconstructShopItems()
    {
        for (int i = 0; i < itemContainer.childCount; i++)
        {
            Destroy(itemContainer.GetChild(i).gameObject);
        }
    }
}
