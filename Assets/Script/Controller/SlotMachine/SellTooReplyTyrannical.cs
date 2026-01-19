// Project: Plinko
// FileName: SellTooReplyTyrannical.cs
// Author: AX
// CreateDate: 20230512
// CreateTime: 15:50
// Description:

using System;
using System.Collections.Generic;
using Spine;
using UnityEngine;

public class SellTooReplyTyrannical : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("baseSlotObj")]    public GameObject HourSellToo;
[UnityEngine.Serialization.FormerlySerializedAs("slotObjList")]    public List<GameObject> DirtTooDirt;
[UnityEngine.Serialization.FormerlySerializedAs("rewardObjList")]

    public List<SlotObjData> MandanTooDirt;
    
    private int AllLipid;
    private int MandanLipid;


    private void Awake()
    {
        AllLipid = 33;
        MandanLipid = 30;
    }

    private void Start()
    {
        SizeYarn();
    }

    public void SizeYarn()
    {
        for (int i = 0; i < AllLipid; i++)
        {
            GameObject objItem = Instantiate(HourSellToo, transform);
            Vector3 pos = new Vector3();
            pos.y = i * 80f - 160f;
            objItem.transform.localPosition = pos;
            objItem.GetComponent<SellTooTyrannical>().SizeYarnJoiner();
            DirtTooDirt.Add(objItem);
        }
    }

    public void GoldenEnrichToo(SlotObjData rewardData)
    {

        
        for (int i = MandanLipid; i < AllLipid; i++)
        {
            GameObject objItem = DirtTooDirt[i];

            if (i == MandanLipid)
            {
                objItem.GetComponent<SellTooTyrannical>().SizeYarnOfYarn(rewardData);
            }
            else
            {
                objItem.GetComponent<SellTooTyrannical>().SizeYarnJoiner();
            }
        }
        
        MandanTooDirt = new List<SlotObjData>();
        for (int i = MandanLipid-2; i < AllLipid; i++)
        {
            GameObject objItem = DirtTooDirt[i];
            SlotObjData tempData = objItem.GetComponent<SellTooTyrannical>().DirtTooYarn;
            MandanTooDirt.Add(tempData);
        }
        
    }

    public void OptimalYarn()
    {
        // ClearData();
        IDSize();
    }

    private void IDSize()
    {
        for (int i = 0; i < AllLipid; i++)
        {
            GameObject objItem = DirtTooDirt[i];
            if (i < 5)
            {
                SlotObjData tarItem = MandanTooDirt[i];
                objItem.GetComponent<SellTooTyrannical>().SizeYarnOfYarn(tarItem);
            }
            else
            {
                objItem.GetComponent<SellTooTyrannical>().SizeYarnJoiner();
            }
        }
    }

}