// Project: Plinko
// FileName: SellTooTyrannical.cs
// Author: AX
// CreateDate: 20230512
// CreateTime: 14:21
// Description:

using System;
using UnityEngine;
using UnityEngine.UI;

public class SellTooTyrannical : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("bombImg")]    public GameObject BengDew;
[UnityEngine.Serialization.FormerlySerializedAs("cashImg")]    public GameObject ShipDew;
[UnityEngine.Serialization.FormerlySerializedAs("ballImg")]    public GameObject CanyDew;
[UnityEngine.Serialization.FormerlySerializedAs("divisionImg")]    public GameObject TemporalDew;
[UnityEngine.Serialization.FormerlySerializedAs("bigWinImg")]    public GameObject ArcCatDew;
[UnityEngine.Serialization.FormerlySerializedAs("numText")]
    public Text DueLieu;
[UnityEngine.Serialization.FormerlySerializedAs("slotObjData")]
    public SlotObjData DirtTooYarn;


    public void SizeYarnJoiner()
    {
        DirtTooYarn = GameUtil.GetSlotObjDataWithOutThanks();
        SizeYarnOfYarn(DirtTooYarn);
    }

    public void SizeYarnOfYarn(SlotObjData targetObj)
    {
        if (EndingMine.SoAlong())
        {
            if (targetObj.SlotObjType == SlotObjType.Cash)
            {
                targetObj.SlotObjType = SlotObjType.Ball;
            }
        }

        DirtTooYarn = targetObj;
        TodayDew();
        LaneDew();
    }


    private void TodayDew()
    {
        BengDew.gameObject.SetActive(false);
        ShipDew.gameObject.SetActive(false);
        CanyDew.gameObject.SetActive(false);
        TemporalDew.gameObject.SetActive(false);
        ArcCatDew.gameObject.SetActive(false);
    }


    private void LaneDew()
    {
        switch (DirtTooYarn.SlotObjType)
        {
            case SlotObjType.Bomb:
                BengDew.gameObject.SetActive(true);
                DueLieu.text = DirtTooYarn.RewardNum + "";
                break;
            case SlotObjType.Ball:
                CanyDew.gameObject.SetActive(true);
                DueLieu.text = DirtTooYarn.RewardNum + "";
                break;
            case SlotObjType.Cash:
                ShipDew.gameObject.SetActive(true);
                DueLieu.text = DirtTooYarn.RewardNum + "";
                break;
            case SlotObjType.Division:
                TemporalDew.gameObject.SetActive(true);
                DueLieu.text = DirtTooYarn.RewardNum + "";
                break;
            default:
                ArcCatDew.gameObject.SetActive(true);
                DueLieu.text = "";
                break;
        }
    }
}