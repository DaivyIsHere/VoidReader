using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DataDisplay : MonoBehaviour
{
    public TMP_Text dataType;
    public TMP_Text dataSize;

    public void UpdateDisplay(DataByPlantType data)
    {
        dataType.text = "." + data.plantType;
        dataSize.text = "[" + data.size.ToString() + " MB]";
    }
}
