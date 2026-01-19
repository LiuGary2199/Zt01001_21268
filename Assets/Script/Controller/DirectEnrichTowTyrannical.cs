// Project: Plinko
// FileName: DirectEnrichTowTyrannical.cs
// Author: AX
// CreateDate: 20230522
// CreateTime: 16:53
// Description:

using System;
using UnityEngine;
using UnityEngine.UI;

public class DirectEnrichTowTyrannical : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("goldImg")]    public GameObject ToneDew;
[UnityEngine.Serialization.FormerlySerializedAs("cashImg")]    public GameObject ShipDew;
[UnityEngine.Serialization.FormerlySerializedAs("amazonImg")]    public GameObject MetricDew;
[UnityEngine.Serialization.FormerlySerializedAs("rewardNumText")]
    public Text MandanCryLieu;

    private RewardType MandanSill;
    private double MandanCry;


    public void SizeYarn(RewardType thisType, double num)
    {
        MandanSill = thisType;
        MandanCry = num;
        TodayDew();
        LaneDew();
        MandanCryLieu.text = "+ " + MandanCry;
    }


    private void TodayDew()
    {
        ToneDew.gameObject.SetActive(false);
        ShipDew.gameObject.SetActive(false);
        MetricDew.gameObject.SetActive(false);
    }

    private void LaneDew()
    {
        switch (MandanSill)
        {
            case RewardType.Amazon:
                MetricDew.gameObject.SetActive(true);
                break;
            case RewardType.Cash:
                ShipDew.gameObject.SetActive(true);
                break;
            default:
                ToneDew.gameObject.SetActive(true);
                break;
        }
    }

    public void AstuteCryInch(int multi)
    {
        GoldsmithTyrannical.AstuteAgency(MandanCry, MandanCry * multi, 0, MandanCryLieu, "+", () =>
        {
            MandanCry = MandanCry * multi;
            MandanCryLieu.text = "+" + AgencyMine.BoomerMyFog(MandanCry);
        });
    }


    public void UseDirectCatEnrich()
    {
        switch (MandanSill)
        {
            case RewardType.Amazon:
                FactIndus.Instance.SitColonyEaseCry(MetricDew.transform,MandanCry);
                break;
            case RewardType.Cash:
                FactIndus.Instance.SitFolkEaseCry(ShipDew.transform ,MandanCry);
                break;
            default:
                FactIndus.Instance.SitPreyEaseCry(ToneDew.transform,MandanCry);
                break;
        }
        
    }


}