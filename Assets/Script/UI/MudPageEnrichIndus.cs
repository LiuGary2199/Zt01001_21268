// Project: Plinko
// FileName: MudPageEnrichIndus.cs
// Author: AX
// CreateDate: 20230510
// CreateTime: 10:00
// Description:

using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class MudPageEnrichIndus : DietUIMovie
{
[UnityEngine.Serialization.FormerlySerializedAs("closeBtn")]    public Button AdoptPen;
[UnityEngine.Serialization.FormerlySerializedAs("getRewardBtn")]    public Button GasEnrichPen;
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
            if (EndingMine.SoAlong())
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
                //if (FactYarnTraffic.GetInstance().GetGold() < 1000)
                //{
                //    CloseThisPanel();
                //    UIManger.GetInstance().ShowUIForms(nameof(FactPantIndus));
                //}
                //else
                //{
                //    FactIndus.Instance.AddGold(-1000);
                //    GetReward();
                //}
                //CardYarnTraffic.SetString(CFeeble.sv_first_add_ball, "done");

            }
            else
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
            }
        });

        CanyCry.text = "" + LagFlowDon.instance.FactYarn.ball_limit;
    }


    public override void Display()
    {
        base.Display();

        if (EndingMine.SoAlong())
        {
            SoDew.gameObject.SetActive(false);
            ToneDew.gameObject.SetActive(true);
            GasPenLieu.transform.localPosition = new Vector3(37f, 0f, 0f);
            AdoptPen.gameObject.SetActive(true);
        }
        else
        {
            ToneDew.gameObject.SetActive(false);
            if (CardYarnTraffic.UseMakeup(CFeeble.By_Blood_Gem_Cany) == "new")
            {
                SoDew.gameObject.SetActive(false);
                AdoptPen.gameObject.SetActive(false);
                GasPenLieu.transform.localPosition = new Vector3(0f, 0f, 0f);
            }
            else
            {
                GasPenLieu.transform.localPosition = new Vector3(37f, 0f, 0f);
                SoDew.gameObject.SetActive(true);
                AdoptPen.gameObject.SetActive(true);
                AdoptPen.GetComponent<CanvasGroup>().alpha = 0f;
                AdoptPen.enabled = false;

                DOTween.To(x => AdoptPen.GetComponent<CanvasGroup>().alpha = x, 0, 1, 0.3f).SetDelay(2f)
                    .OnComplete(() => { AdoptPen.enabled = true; });
            }
        }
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