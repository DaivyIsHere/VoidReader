using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[CreateAssetMenu(fileName = "NewPlant", menuName = "VoidReader/Plant")]
public class ScriptablePlant : ScriptableObject
{
    public int totalGrowthSecond;
    public int plantProduce;
    public string plantName;
    public string plantType;
    public Sprite plantSprite;

    public DataByPlantType GetPlantData()
    {
        return new DataByPlantType(plantProduce, plantType);
    }
}
