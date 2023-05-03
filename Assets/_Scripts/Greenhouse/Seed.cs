using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Seed : MonoBehaviour
{
    public int index;
    public ScriptablePlant plant;
    public DataPlant target;

    public Image displayImage;

    void Start()
    {
        displayImage.sprite = plant.plantSprite;
    }

    public void OnSelectSeed()
    {
        PlayerHarvest.instance.OnSelectSeed(this);
    }
}
