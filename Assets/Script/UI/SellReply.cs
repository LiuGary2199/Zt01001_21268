using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SellReply : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("InitGroup")]    public GameObject SizeReply;

    private GameObject JunctionHillyFrisky;
    private float SoloRecur= 130f; // 两个item的position.x之差

    // Start is called before the first frame update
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
                fangkuai.transform.localPosition = new Vector3(x + SoloRecur * multiCount * i + SoloRecur * j, JunctionHillyFrisky.transform.localPosition.y, 0);
                fangkuai.transform.Find("Text").GetComponent<Text>().text = "×" + LagFlowDon.instance.SizeYarn.slot_group[j].multi;
            }
        }
    }

    public void SledHilly()
    {
        SizeReply.GetComponent<RectTransform>().localPosition = new Vector3(0, -10, 0);
    }

    public void Dirt(int index, Action<int> finish)
    {
        SuiteDon.UseCustomer().HissRatify(SuiteSill.UIMusic.Sound_OneArmBandit);
        GoldsmithTyrannical.ComplexityAdjust(SizeReply, -(SoloRecur * 2 + SoloRecur * LagFlowDon.instance.SizeYarn.slot_group.Count * 3 + SoloRecur * (index + 1)), () =>
        {
            finish?.Invoke(LagFlowDon.instance.SizeYarn.slot_group[index].multi);
        });
    }
}
