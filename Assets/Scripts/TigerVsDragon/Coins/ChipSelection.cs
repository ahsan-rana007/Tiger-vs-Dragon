using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChipSelection : MonoBehaviour
{
    public int chipType = -1;
    private Transform currentObj;

    private void Start()
    {
        currentObj = this.gameObject.transform;
        settingSelectedChip();
    }

    public void settingSelectedChip()
    {
        for(int i = 0; i<currentObj.childCount; i++)
        {
            currentObj.GetChild(i).gameObject.SetActive(false);
        }
        currentObj.GetChild(chipType).gameObject.SetActive(true);
    }

}
