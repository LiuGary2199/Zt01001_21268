// Project: Plinko
// FileName: SlotObjGroupController.cs
// Author: AX
// CreateDate: 20230512
// CreateTime: 15:50
// Description:

using System;
using System.Collections.Generic;
using Spine;
using UnityEngine;

public class SlotObjGroupController : MonoBehaviour
{
    public GameObject baseSlotObj;
    public List<GameObject> slotObjList;


    public List<SlotObjData> rewardObjList;
    
    private int maxIndex;
    private int rewardIndex;


    private void Awake()
    {
        maxIndex = 33;
        rewardIndex = 30;
    }

    private void Start()
    {
        InitData();
    }

    public void InitData()
    {
        for (int i = 0; i < maxIndex; i++)
        {
            GameObject objItem = Instantiate(baseSlotObj, transform);
            Vector3 pos = new Vector3();
            pos.y = i * 80f - 160f;
            objItem.transform.localPosition = pos;
            objItem.GetComponent<SlotObjController>().InitDataRandom();
            slotObjList.Add(objItem);
        }
    }

    public void CreateRewardObj(SlotObjData rewardData)
    {

        
        for (int i = rewardIndex; i < maxIndex; i++)
        {
            GameObject objItem = slotObjList[i];

            if (i == rewardIndex)
            {
                objItem.GetComponent<SlotObjController>().InitDataByData(rewardData);
            }
            else
            {
                objItem.GetComponent<SlotObjController>().InitDataRandom();
            }
        }
        
        rewardObjList = new List<SlotObjData>();
        for (int i = rewardIndex-2; i < maxIndex; i++)
        {
            GameObject objItem = slotObjList[i];
            SlotObjData tempData = objItem.GetComponent<SlotObjController>().slotObjData;
            rewardObjList.Add(tempData);
        }
        
    }

    public void RefreshData()
    {
        // ClearData();
        ReInit();
    }

    private void ReInit()
    {
        for (int i = 0; i < maxIndex; i++)
        {
            GameObject objItem = slotObjList[i];
            if (i < 5)
            {
                SlotObjData tarItem = rewardObjList[i];
                objItem.GetComponent<SlotObjController>().InitDataByData(tarItem);
            }
            else
            {
                objItem.GetComponent<SlotObjController>().InitDataRandom();
            }
        }
    }

}