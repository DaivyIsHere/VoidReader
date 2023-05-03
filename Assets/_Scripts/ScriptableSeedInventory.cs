using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSeedInventory", menuName = "VoidReader/SeedInventory")]
public class ScriptableSeedInventory : ScriptableObject
{
    public List<ScriptablePlant> seeds = new List<ScriptablePlant>();
}
