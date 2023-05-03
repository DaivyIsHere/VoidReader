using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "VoidReader/Item")]
public class ScriptableShopItem : ScriptableObject
{
    public Sprite sprite;
    public string itemName;
    public string itemInfo;
    public DataByPlantType cost;
    
    public bool bought;
}
