// Project: Plinko
// FileName: BefitRaceTraffic.cs
// Author: AX
// CreateDate: 20230508
// CreateTime: 16:04
// Description:

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class 
    BefitRaceTraffic : MonoBehaviour
{
    public static BefitRaceTraffic Instance;
[UnityEngine.Serialization.FormerlySerializedAs("progressImg")]
    public Image AffinityDew;

    private int SwellCedar;
    private int SwellRace;

    private int ItalianRace;
    private int ItalianWall;
[UnityEngine.Serialization.FormerlySerializedAs("isFeverTime")]
    public bool WeBefitRace;

    private double TowerFolk;
    private double endFolk;

    private bool RelyBefitRace;

    private void Awake()
    {
        Instance = this;
        WeBefitRace = false;
        RelyBefitRace = false;
        SwellCedar = LagFlowDon.instance.FactYarn.fever_limit;
        SwellRace = LagFlowDon.instance.FactYarn.fever_time;
    }

    private void Start()
    {
        ArgonYarn();
    }


    private void Update()
    {
        if (WeBefitRace)
        {
            if (!RelyBefitRace)
            {
                AffinityDew.fillAmount -= Time.deltaTime / SwellRace;
                if (AffinityDew.fillAmount == 0)
                {
                    TodayBefitRace();
                }
            }
        }
    }

    public void DropBefit()
    {
        RelyBefitRace = true;
    }

    public void IDWouldBefitRace()
    {
        RelyBefitRace = false;
    }

    public void ArgonYarn()
    {
        ItalianWall = CardYarnTraffic.UseBow(CFeeble.By_Swell_Pont_Italian);
        OptimalHardwood();
    }


    public void SitBefitWall()
    {
        if (WeBefitRace) return;

        ItalianWall++;
        CardYarnTraffic.YewBow(CFeeble.By_Swell_Pont_Italian, ItalianWall);
        OptimalHardwood();
        if (ItalianWall == SwellCedar)
        {
            WouldBefitRace();
        }
    }

    private void WouldBefitRace()
    {
        CardYarnTraffic.YewBow(CFeeble.By_Swell_Pont_Italian, 0);
        ComeSquatHunger.UseCustomer().UrgeSquat("1006");

        SuiteDon.UseCustomer().HissOx(SuiteSill.UIMusic.sound_fever_bgm);

        TowerFolk = CardYarnTraffic.UseBoomer(CFeeble.By_CompetenceFolk);
        WeBefitRace = true;
        ItalianRace = SwellRace;
        FriendTraffic.Instance?.TodayGinCatFriend();
        ScoreWallTraffic.Instance.WouldBefitRaceViaScoreWall();
        FriendTraffic.Instance?.FriendReplyRuin();
        Fx_Reply.Instance.FX_Befit.SetActive(true);
        if (EndingMine.SoAlong())
        {
            InvokeRepeating(nameof(NormGeneWall), 0, 1);
        }
    }
    private void NormGeneWall()
    {
        ScoreWallTraffic.Instance.NormGeneWall(3);
    }

    private void TodayBefitRace()
    {
        SuiteDon.UseCustomer().HissOx(SuiteSill.UIMusic.sound_bgm);

        Fx_Reply.Instance.FX_Befit.SetActive(false);
        WeBefitRace = false;
        ScoreWallTraffic.Instance.TodayBefitRaceViaScoreWall();
        ArgonYarn();
        if (EndingMine.SoAlong())
        {
            CancelInvoke(nameof(NormGeneWall));
            return;
        }

        endFolk = CardYarnTraffic.UseBoomer(CFeeble.By_CompetenceFolk);
        double cash = Math.Round((endFolk - TowerFolk), 2);
        CardYarnTraffic.YewBoomer(CFeeble.By_Arc_Lie_Ship, cash);
        ThreadTraffic.Instance.DropFact();

        CardYarnTraffic.YewMakeup(CFeeble.By_Arc_Lie_Moat, "1007");
        CardYarnTraffic.YewMakeup(CFeeble.By_Arc_Lie_So_Up, "3");

        UITraffic.UseCustomer().LaneUIMovie("GinCatGoodsIndus");
    }

    private void OptimalHardwood()
    {
        AffinityDew.fillAmount = 1f * ItalianWall / SwellCedar;
    }
}