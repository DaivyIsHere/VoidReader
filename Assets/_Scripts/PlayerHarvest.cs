using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PlayerHarvest : MonoBehaviour
{
    public static PlayerHarvest instance;

    private void Awake() 
    {
        if(!instance)
            instance = this;
    }
    
    public DataPlant target;
    public GameObject seedSelectPanel;
    public Transform seedContainer;
    public GameObject seedPref;
    public GameObject greenhouseVisual;

    void Update()
    {        
        GetMouseTarget();
        OnClickHarvestable();
    }

    public void GetMouseTarget()
    {
        Camera mainCam = Camera.main;
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = mainCam.nearClipPlane;
        Vector3 mouseWorldPosition = mainCam.ScreenToWorldPoint(mousePos);

        Collider2D[] colliders = Physics2D.OverlapPointAll(mouseWorldPosition);
        target = null;
        foreach (var c in colliders)
        {
            if (c.GetComponent<Harvestable>())
            {
                target = c.GetComponentInParent<DataPlant>();
            }
        }
    }

    public void OnClickHarvestable()
    {
        if(seedSelectPanel.activeSelf)
        {
            if(Input.GetMouseButtonDown(0) && !MouseOverUI())
                DeconstructSeedInventory();
            else if(!IsGreenhouseUIOpen())
                DeconstructSeedInventory();
        }
        
        if(Input.GetMouseButtonDown(0) && target)
        {
            if(target.plant != null)
                target.TryHarvestPlant();
            else
            {
                if(!seedSelectPanel.activeSelf)
                    ConstructSeedInventory();
            }
        }
    }

    public void ConstructSeedInventory()
    {
        for (int i = 0; i < seedContainer.childCount; i++)
        {
            Destroy(seedContainer.GetChild(i).gameObject);
        }
        
        for (int i = 0; i < PlayerProgress.instance.avaliableSeeds.seeds.Count; i++)
        {
            GameObject seedObject = Instantiate(seedPref, seedContainer);
            seedObject.GetComponent<Seed>().plant = PlayerProgress.instance.avaliableSeeds.seeds[i];
            seedObject.GetComponent<Seed>().index = i;
            seedObject.GetComponent<Seed>().target = target;
        }
        
        seedSelectPanel.SetActive(true);
    }

    public void DeconstructSeedInventory()
    {
        seedSelectPanel.SetActive(false);
        for (int i = 0; i < seedContainer.childCount; i++)
        {
            Destroy(seedContainer.GetChild(i).gameObject);
        }
    }

    public void OnSelectSeed(Seed seed)
    {
        if(!seed.target)
            return;

        seed.target.OnPlantedSeed(seed.plant);
        PlayerProgress.instance.RemoveSeed(seed.index);
        DeconstructSeedInventory();
    }

    public bool MouseOverUI()
    {
        PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
        pointerEventData.position = Input.mousePosition;

        List<RaycastResult> raycastResultList = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerEventData, raycastResultList);

        bool result = false;
        for (int i = 0; i < raycastResultList.Count; i++)
        {
            RaycastResult curRaysastResult = raycastResultList[i];
            if (curRaysastResult.gameObject.layer == LayerMask.NameToLayer("UI"))
                result = true;
        }

        return result;
    }

    public bool IsGreenhouseUIOpen()
    {
        return greenhouseVisual.activeSelf;
    }
}
