using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class PlayerProgress : MonoBehaviour
{
    public static PlayerProgress instance;

    private void Awake() 
    {
        if(!instance)
            instance = this;

        foreach (var dItem in defaultshopItems)
        {
            allItems.Add(Instantiate(dItem) as ScriptableShopItem);
        }

        //allItems = Resources.LoadAll<ScriptableShopItem>("SOItems").ToList();
        plantDatabase = Resources.LoadAll<ScriptablePlant>("SOPlants").ToList();

        inventoryData = Instantiate(defaultInventoryData) as ScriptableInventoryData;
        avaliableSeeds = Instantiate(defaultSeedInventory) as ScriptableSeedInventory;
    }
    
    void Start() 
    {
        
    }

    //public List<DataByPlantType> inventoryData = new List<DataByPlantType>();

    //public List<ScriptablePlant> avaliableSeeds = new List<ScriptablePlant>();

    public ScriptableInventoryData defaultInventoryData;

    public ScriptableSeedInventory defaultSeedInventory;

    public ScriptableInventoryData inventoryData;

    public ScriptableSeedInventory avaliableSeeds;

    public List<ScriptablePlant> plantDatabase = new List<ScriptablePlant>();

    ///We put it manually in order to sort;
    public List<ScriptableShopItem> defaultshopItems = new List<ScriptableShopItem>();

    public List<ScriptableShopItem> allItems = new List<ScriptableShopItem>();

    public void AddPlantData(DataByPlantType data)
    {
        foreach (var pd in inventoryData.data)
        {
            if (pd.plantType == data.plantType)
            {
                pd.size += data.size;
                return;
            }
        }

        inventoryData.data.Add(data);
        DataInventory.instance.ContructInventory();
    }

    public bool SubtractPlantData(DataByPlantType data)
    {
        foreach (var pd in inventoryData.data)
        {
            if (pd.plantType == data.plantType)
            {
                if (pd.size >= data.size)
                {
                    pd.size -= data.size;

                    if (pd.size <= 0)
                        inventoryData.data.Remove(pd);

                    DataInventory.instance.ContructInventory();
                    return true;
                }
            }
        }
        return false;
    }

    public bool CanAfford(DataByPlantType data)
    {
        foreach (var pd in inventoryData.data)
        {
            if (pd.plantType == data.plantType)
            {
                if (pd.size >= data.size)
                {
                    return true;
                }
            }
        }
        return false;
    }

    public void AddSeed(string plantName)
    {
        foreach (var p in plantDatabase)
        {
            if(p.plantName == plantName)
            {
                avaliableSeeds.seeds.Add(p);
                print("Added "+ p.plantName);
                return;
            }
        }
        print("Plant name not found!");
    }

    public void RemoveSeed(int index)
    {
        avaliableSeeds.seeds.RemoveAt(index);
    }

    public bool TryBuyItem(ScriptableShopItem item)
    {
        if(SubtractPlantData(item.cost))
        {
            OnBuyItem(item);
            return true;
        }
        else
        {
            print("cannot buy this item");
            return false;
        }
    }

    public bool HasItem(string itemName)
    {
        foreach (var item in allItems)
        {
            if(item.itemName == itemName)
            {
                if(item.bought)
                    return true;
            }
        }
        return false;
    }

    public void OnBuyItem(ScriptableShopItem item)
    {
        if(item.itemName == "Plant Pot")
            Greenhouse.instance.OnBuyPot();
    }

}

[System.Serializable]
public class DataByPlantType
{
    public int size;//in MB
    public string plantType;

    public DataByPlantType(int size, string type)
    {
        this.size = size;
        this.plantType = type;
    }
}
