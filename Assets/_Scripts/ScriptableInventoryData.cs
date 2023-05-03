using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewInventoryData", menuName = "VoidReader/InventoryData")]
public class ScriptableInventoryData : ScriptableObject
{
    public List<DataByPlantType> data = new List<DataByPlantType>();
}
