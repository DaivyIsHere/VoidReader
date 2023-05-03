using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ShopItem : MonoBehaviour
{
    public ScriptableShopItem item;

    public Image itemImage;
    public TMP_Text nameText;
    public TMP_Text info;
    public TMP_Text price;

    public Color affordableColor;
    public Color unaffordableColor;

    public void UpdateDisplay()
    {
        itemImage.sprite = item.sprite;
        nameText.text = item.itemName;
        info.text = item.itemInfo;
        price.text = "price: "+item.cost.size.ToString() + " MB "+ "."+ item.cost.plantType;

        if(PlayerProgress.instance.CanAfford(item.cost))
            price.color = affordableColor;
        else
            price.color = unaffordableColor;
    }

    public void OnClickBuy()
    {        
        if(!item)
            return;
        
        if(PlayerProgress.instance.TryBuyItem(item))
        {
            item.bought = true;
            Shop.instance.ContructShopItems();
        }
    }
}
