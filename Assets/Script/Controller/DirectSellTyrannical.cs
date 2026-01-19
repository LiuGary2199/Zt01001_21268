// Project: Plinko
// FileName: DirectSellTyrannical.cs
// Author: AX
// CreateDate: 20230515
// CreateTime: 16:03
// Description:

using UnityEngine;
using System;
using UnityEngine.UI;


public class DirectSellTyrannical : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("InitGroup")]    public GameObject SizeReply;

    private GameObject JunctionHillyFrisky;
    private float SoloRecur= 130f; // 两个item的position.x之差

    void Start()
    {
        JunctionHillyFrisky = SizeReply.transform.Find("SlotCard_1").gameObject;
        float x = SoloRecur * 3;
        int multiCount = LagFlowDon.instance.SizeYarn.slot_group.Count;
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < multiCount; j++)
            {
                GameObject fangkuai = Instantiate(JunctionHillyFrisky, SizeReply.transform);
                fangkuai.transform.localPosition = new Vector3(x + SoloRecur * multiCount * i + SoloRecur * j,
                    JunctionHillyFrisky.transform.localPosition.y, 0);
                fangkuai.transform.Find("Text").GetComponent<Text>().text =
                    "×" + LagFlowDon.instance.SizeYarn.slot_group[j].multi;
            }
        }
    }

    public void SizeHilly()
    {
        SizeReply.GetComponent<RectTransform>().localPosition = new Vector3(0, 6.6f, 0);
    }

    public void LeadSell(int index, Action<int> finish)
    {
        SuiteDon.UseCustomer().HissRatify(SuiteSill.UIMusic.sound_bigwin1_wheel);
        GoldsmithTyrannical.ComplexityAdjust(SizeReply,
            -(SoloRecur * 2 + SoloRecur * LagFlowDon.instance.SizeYarn.slot_group.Count * 3 + SoloRecur * (index + 1)),
            () => { finish?.Invoke(LagFlowDon.instance.SizeYarn.slot_group[index].multi); });
    }

}