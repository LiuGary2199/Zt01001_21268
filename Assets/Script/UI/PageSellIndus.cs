// Project: Plinko
// FileName: PageSellIndus.cs
// Author: AX
// CreateDate: 20230510
// CreateTime: 9:23
// Description:

using System;
using UnityEngine;
using UnityEngine.UI;

public class PageSellIndus : DietUIMovie
{
[UnityEngine.Serialization.FormerlySerializedAs("closeBtn")]    public Button AdoptPen;
[UnityEngine.Serialization.FormerlySerializedAs("getBtn")]    public Button GasPen;
[UnityEngine.Serialization.FormerlySerializedAs("getBtnText")]

    public GameObject GasPenLieu;
[UnityEngine.Serialization.FormerlySerializedAs("adImg")]    public GameObject SoDew;


    private string TenthSill;

    private void Start()
    {
        AdoptPen.onClick.AddListener(() =>
        {
            TenthSill = "0";
            ADTraffic.Customer.SoAwhileSitHobby();
            TodayWeekIndus();
        });

        GasPen.onClick.AddListener(() =>
        {
            if (CardYarnTraffic.UseMakeup(CFeeble.By_Blood_slot_Final) == "new")
            {
                CardYarnTraffic.YewMakeup(CFeeble.By_Blood_slot_Final, "done");
                UseEnrich();
            }
            else
            {
                ADTraffic.Customer.WrenEnrichTwist((success) => { UseEnrich(); }, "1");
            }
        });
    }

    public override void Display()
    {
        base.Display();

        if (CardYarnTraffic.UseMakeup(CFeeble.By_Blood_slot_Final) == "new")
        {
            SoDew.gameObject.SetActive(false);
            GasPenLieu.transform.localPosition = new Vector3(0f, 0f, 0f);
        }
        else
        {
            GasPenLieu.transform.localPosition = new Vector3(37f, 0f, 0f);
            SoDew.gameObject.SetActive(true);
        }
    }


    private void UseEnrich()
    {
        TenthSill = "1";
        SellTraffic.Instance.HissSell();
        TodayWeekIndus();
    }


    private void TodayWeekIndus()
    {
        ComeSquatHunger.UseCustomer().UrgeSquat("1004", TenthSill);
        TodayUIArch(GetType().Name);
        ThreadTraffic.Instance.IDWouldFact();
    }
}