// Project: Plinko
// FileName: PageEnrichIndus.cs
// Author: AX
// CreateDate: 20230510
// CreateTime: 10:00
// Description:

using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class PageEnrichIndus : DietUIMovie
{
[UnityEngine.Serialization.FormerlySerializedAs("closeBtn")]    public Button AdoptPen;
[UnityEngine.Serialization.FormerlySerializedAs("getRewardBtn")]    public Button GasEnrichPen;
[UnityEngine.Serialization.FormerlySerializedAs("getRewardBtn_Gold")]    public Button GasEnrichPen_Prey;
[UnityEngine.Serialization.FormerlySerializedAs("getRewardBtn_Gold_Text")]    public Text GasEnrichPen_Prey_Lieu;
[UnityEngine.Serialization.FormerlySerializedAs("adImg")]
    public GameObject SoDew;
[UnityEngine.Serialization.FormerlySerializedAs("goldImg")]    public GameObject ToneDew;
[UnityEngine.Serialization.FormerlySerializedAs("getBtnText")]
    public GameObject GasPenLieu;
[UnityEngine.Serialization.FormerlySerializedAs("ballNum")]
    public Text CanyCry;

    private string TenthSill;


    private void Start()
    {
        AdoptPen.onClick.AddListener(() =>
        {
            TenthSill = "0";
            ADTraffic.Customer.SoAwhileSitHobby();
            TodayWeekIndus();
            if (EndingMine.SoAlong())
            {
                // 如果没有小球，则弹出游戏失败弹窗
                UITraffic.UseCustomer().LaneUIMovie(nameof(FactPantIndus));
            }
        });

        GasEnrichPen.onClick.AddListener(() =>
        {
            if (CardYarnTraffic.UseMakeup(CFeeble.By_Blood_Gem_Cany) == "new")
            {
                CardYarnTraffic.YewMakeup(CFeeble.By_Blood_Gem_Cany, "done");
                UseEnrich();
            }
            else
            {
                ADTraffic.Customer.WrenEnrichTwist((success) => { UseEnrich(); }, "8");
            }

        });

        GasEnrichPen_Prey.onClick.AddListener(() =>
        {
            if (FactYarnTraffic.UseCustomer().UsePrey() < UseCabWallAmino())
            {
                OasisTraffic.UseCustomer().LaneOasis("Gold is not enough");
            }
            else
            {
                FactIndus.Instance.SitPrey(-UseCabWallAmino());
                UseEnrich();
                CardYarnTraffic.YewBow("BuyBallCount", CardYarnTraffic.UseBow("BuyBallCount") + 1);
            }
            CardYarnTraffic.YewMakeup(CFeeble.By_Blood_Gem_Cany, "done");
        });


        CanyCry.text = "" + LagFlowDon.instance.FactYarn.ball_limit;
    }


    public override void Display()
    {
        base.Display();

        ToneDew.gameObject.SetActive(false);
        if (CardYarnTraffic.UseMakeup(CFeeble.By_Blood_Gem_Cany) == "new")
        {
            SoDew.gameObject.SetActive(false);
            AdoptPen.gameObject.SetActive(false);
            GasPenLieu.transform.localPosition = new Vector3(0f, 0f, 0f);
            GasEnrichPen_Prey.gameObject.SetActive(false);
        }
        else
        {
            GasEnrichPen_Prey.gameObject.SetActive(true);
            GasEnrichPen_Prey_Lieu.text = UseCabWallAmino().ToString();
            GasPenLieu.transform.localPosition = new Vector3(37f, 0f, 0f);
            SoDew.gameObject.SetActive(true);
            AdoptPen.gameObject.SetActive(true);
            AdoptPen.GetComponent<CanvasGroup>().alpha = 0f;
            AdoptPen.enabled = false;

            DOTween.To(x => AdoptPen.GetComponent<CanvasGroup>().alpha = x, 0, 1, 0.3f).SetDelay(2f)
                .OnComplete(() => { AdoptPen.enabled = true; });
        }
    }

    int UseCabWallAmino()
    {
        int buyBallCount = CardYarnTraffic.UseBow("BuyBallCount");
        if (buyBallCount == 0)
            return 3000;
        else if (buyBallCount == 1)
            return 6000;
        else if (buyBallCount == 2)
            return 9000;
        else if (buyBallCount == 3)
            return 12000;
        return 15000;
    }

    private void UseEnrich()
    {
        TenthSill = "1";
        ScoreWallTraffic.Instance.SitScoreWall();
        TodayWeekIndus();
    }


    private void TodayWeekIndus()
    {
        ComeSquatHunger.UseCustomer().UrgeSquat("1015", TenthSill);
        TodayUIArch(GetType().Name);
        if (!EndingMine.SoAlong())
        {
            ThreadTraffic.Instance.IDWouldFact();
        }
        else
        {
            ThreadTraffic.Instance.MyCouldWeedAlong();
        }
        if (SellTraffic.Instance != null)
        {
            SellTraffic.Instance.IfMagnetFact = false;
        }

    }
}