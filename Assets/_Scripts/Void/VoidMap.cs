using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet;
using FishNet.Object;

public class VoidMap : NetworkBehaviour
{
    public List<PlantSpawn> spawns = new List<PlantSpawn>();
    public List<GameObject> allPlants = new List<GameObject>();

    public void SpawnAll()
    {
        foreach (var sp in spawns)
        {
            GameObject plant = Instantiate(sp.plantPref, sp.spawnLocation.position, Quaternion.identity);
            InstanceFinder.ServerManager.Spawn(plant);
            allPlants.Add(plant);
        }
    }

    public void DespawnAll()
    {
        foreach (var p in allPlants)
        {
            if(p)
                InstanceFinder.ServerManager.Despawn(p);
        }
        allPlants.Clear();
    }
}

[System.Serializable]
public class PlantSpawn
{
    public Transform spawnLocation;
    public GameObject plantPref;
}