// Project: Plinko
// FileName: AnimalMountGoodsIndus.cs
// Author: AX
// CreateDate: 20230510
// CreateTime: 14:41
// Description:

using System;
using UnityEngine;
using UnityEngine.UI;
using Random = System.Random;

public class AnimalMountGoodsIndus : DietUIMovie
{
[UnityEngine.Serialization.FormerlySerializedAs("getRewardBtn")]    public Button GasEnrichPen;
[UnityEngine.Serialization.FormerlySerializedAs("closeBtn")]    public Button AdoptPen;
[UnityEngine.Serialization.FormerlySerializedAs("rewardNum")]
    public Text MandanCry;
[UnityEngine.Serialization.FormerlySerializedAs("descNum")]    public Text CultCry;
[UnityEngine.Serialization.FormerlySerializedAs("adImg")]
    public GameObject SoDew;

    private double ShipEnrichCry;

    private string TenthSill;

    I2.Loc.LocalizedString HolyBurn= "coinSign";

    public override void Display()
    {
        base.Display();
        SizeYarn();
    }

    private void Start()
    {
        GasEnrichPen.onClick.AddListener(() =>
        {
            ADTraffic.Customer.WrenEnrichTwist((success) =>
            {
                TenthSill = "1";
                UseEnrich();
            }, "7");

        });

        AdoptPen.onClick.AddListener(() =>
        {
            TenthSill = "0";
            ADTraffic.Customer.SoAwhileSitHobby();
            TodayAnimalIndus();
        });
    }


    public void SizeYarn()
    {
        double num = LagFlowDon.instance.FactYarn.golden_piggy_cash_num * GameUtil.GetCashMulti();
        ShipEnrichCry = Math.Round(num, 2);
        MandanCry.text = ShipEnrichCry.ToString();
        CultCry.text = ShipEnrichCry.ToString();
    }


    private void UseEnrich()
    {
        TenthSill = "1";
        FactIndus.Instance.SitFolkEaseCry(transform, ShipEnrichCry);
        FactIndus.Instance.ArgonAnimalMount();
        TodayAnimalIndus();
    }

    private void TodayAnimalIndus()
    {
        ComeSquatHunger.UseCustomer().UrgeSquat("1014", TenthSill, ShipEnrichCry.ToString());
        TodayUIArch(GetType().Name);
        ThreadTraffic.Instance.IDWouldFact();
    }


}