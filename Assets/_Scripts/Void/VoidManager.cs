using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using System;

public class VoidManager : NetworkBehaviour
{
    public VoidMap map;

    public DateTime lastSpawnTime;
    public DateTime nextSpawnTime;

    [SyncVar(OnChange = nameof(StoreNextSpawnTime))]
    public string nextSpawnTimeString;

    public int SpawnInterval;//min

    public override void OnStartServer()
    {
        base.OnStartServer();
        SpawnMap();
        StartCoroutine(RepawnPlantsOvertime());
    }

    public IEnumerator RepawnPlantsOvertime()
    {
        while(true)
        {
            if(nextSpawnTime < DateTime.UtcNow)
                SpawnMap();
            yield return new WaitForSecondsRealtime(2f);
        }
    }

    public void SpawnMap()
    {
        lastSpawnTime = DateTime.UtcNow;
        nextSpawnTime = lastSpawnTime + new TimeSpan(0,SpawnInterval,0);
        nextSpawnTimeString = nextSpawnTime.ToString();
        map.DespawnAll();
        map.SpawnAll();
        print("Respawn all plants");
    }

    public void StoreNextSpawnTime(string prev, string next, bool asServer)
    {
        if(IsServerOnly)
            return;
        
        //print("set");
        PlayerPrefs.SetString("nextVoidRespawn", next);
    }
}
