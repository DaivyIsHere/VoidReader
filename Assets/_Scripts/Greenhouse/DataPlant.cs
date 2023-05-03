using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;

public class DataPlant : MonoBehaviour
{
    public DateTime startGrowthTime;
    public ScriptablePlant plant;

    public SpriteRenderer plantSprite;
    public TextMeshPro nameText;
    public TextMeshPro infoText;
    public Transform progressBar;

    public Sprite emptyDisplay;

    void Start()
    {

    }

    void Update()
    {
        UpdateInfo();
        UpdatePlant();
    }

    public void UpdateInfo()
    {
        if (plant)
        {
            nameText.text = plant.plantName + ":";
            infoText.text = GetGrowByte() + " / " + plant.plantProduce + " MB" + "\n." + plant.plantType;
            progressBar.localScale = new Vector3(GetGrowthPercentage() * 0.01f * 1, 1, 1);
            progressBar.localPosition = new Vector3(-0.5f + progressBar.localScale.x * 0.5f, 0, 0);
        }
        else
        {
            nameText.text = "";
            infoText.text = "Click To Plant";
            progressBar.localScale = new Vector3(0, 1, 1);
            progressBar.localPosition = new Vector3(-0.5f, 0, 0);
        }
    }

    public void UpdatePlant()
    {
        if (!plant)
        {
            plantSprite.sprite = emptyDisplay;
            plantSprite.color = new Color(1, 1, 1, 0.6f);
            return;
        }
        else
            plantSprite.sprite = plant.plantSprite;

        if (GetGrowthPercentage() == 100)
        {
            plantSprite.color = Color.white;
        }
        else
        {
            plantSprite.color = new Color(1, 1, 1, 0.2f);
        }
    }

    public void OnPlantedSeed(ScriptablePlant seed)
    {
        this.plant = seed;
        startGrowthTime = DateTime.Now;
    }

    public void TryHarvestPlant()
    {
        if (!plant)
            return;

        if (!IsGrown())
            return;

        PlayerProgress.instance.AddPlantData(plant.GetPlantData());
        plant = null;
    }

    public bool IsGrown()
    {
        return GetGrowthPercentage() >= 100;
    }

    public int GetGrowByte()
    {
        return (int)MathF.Round((plant.plantProduce * GetGrowthPercentage() * 0.01f), 2);
    }

    public int GetGrowthPercentage()
    {
        TimeSpan growth;
        TimeSpan totalGrowthTime = new TimeSpan(0, 0, plant.totalGrowthSecond);
        growth = DateTime.Now - startGrowthTime;
        if (growth > totalGrowthTime)
            return 100;
        else
        {
            return Mathf.RoundToInt((float)(growth / totalGrowthTime) * 100);
        }
        //print("Growth : "+ growth.ToString("hh\\:mm\\:ss"));
    }
}

// [System.Serializable]
// public class ByteSize
// {
//     private int _currentValue;
//     public int currentValue
//     {
//         set 
//         {
//             if(value > 1024)
//             {

//             }
//         }
//         get
//         {
//             return _currentValue;
//         }
//     }
//     public SizeUnits units;

//     public string ToSizeString()
//     {
//         return _currentValue + units.ToString();
//         // float n = 1024;
//         // if (value < n)
//         //     return value + "Byte";
//         // if (value < Math.Pow(n, 2))
//         //     return ((float)value / n).ToString() + " KB"; //kb
//         // if (value < Math.Pow(n, 3))
//         //     return ((float)value / Math.Pow(n, 2)).ToString() + " MB"; //M
//         // if (value < Math.Pow(n, 4))
//         //     return ((float)value / Math.Pow(n, 3)).ToString() + " GB"; //G
//         // return ((float)value / Math.Pow(n, 4)).ToString() + " TB"; //T

//         //return (value / (double)Math.Pow(1024, (int)unit)).ToString("0.00");
//     }

//     public int ToByte()
//     {
//         return (int)Mathf.Pow(1024, (float)units);
//     }
// }

// public enum SizeUnits
// {
//     Byte, KB, MB, GB, TB
// }
