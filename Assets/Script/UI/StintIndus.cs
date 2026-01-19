// Project: Plinko
// FileName: StintIndus.cs
// Author: AX
// CreateDate: 20230523
// CreateTime: 10:05
// Description:

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StintIndus : DietUIMovie
{
    public static StintIndus Instance;
[UnityEngine.Serialization.FormerlySerializedAs("playBtn")]
    public Button WrenPen;
[UnityEngine.Serialization.FormerlySerializedAs("closeBtn")]
    public Button AdoptPen;
[UnityEngine.Serialization.FormerlySerializedAs("lottoGroup")]
    public LottoGroup DressReply;
    private Dictionary<RewardType, double> MandanShe;

    private bool WeRevolt;


    protected override void Awake()
    {
        base.Awake();
        Instance = this;
    }


    public override void Display()
    {
        base.Display();
        AdoptPen.gameObject.SetActive(true);
        ComeSquatHunger.UseCustomer().UrgeSquat("1010");
        WrenPen.gameObject.SetActive(true);
        DressReply.Init();
    }

    public override void Hidding()
    {
        base.Hidding();
    }

    private void Start()
    {
        WrenPen.onClick.AddListener(() =>
        {
            WeRevolt = false;
            AdoptPen.gameObject.SetActive(false);
            WrenPen.gameObject.SetActive(false);
            DressReply.startLotto();
        });

        AdoptPen.onClick.AddListener(() => { TodayStintIndus(); });

        AntennaBreastForty.UseCustomer()
            .Squirrel(CFeeble.msg_Adopt_Quill_and_Tower, (messageData) => { TodayStintIndus(); });
    }


    public void LaneStintGoods(LottoObjData lottoObjData)
    {
        if (WeRevolt) return;
        WeRevolt = true;

        MandanShe = new Dictionary<RewardType, double>();

        switch (lottoObjData.LottoObjType)
        {
            case LottoObjType.Gold:
                lottoObjData.RewardNum = lottoObjData.RewardNum * GameUtil.GetGoldMulti();
                break;
            case LottoObjType.Cash:
                double cashReward = lottoObjData.RewardNum * GameUtil.GetCashMultiWithOutRandom();
                lottoObjData.RewardNum = Math.Round(cashReward, 2);
                break;
            case LottoObjType.Amazon:
                lottoObjData.RewardNum = lottoObjData.RewardNum * GameUtil.GetAmazonMulti();
                break;
        }

        string type = lottoObjData.LottoObjType.ToString();
        RewardType MandanSill= (RewardType) Enum.Parse(typeof(RewardType), type);
        MandanShe.Add(MandanSill, lottoObjData.RewardNum);

        CardYarnTraffic.YewMakeup(CFeeble.By_Design_Lie_Moat, "1011");
        CardYarnTraffic.YewMakeup(CFeeble.By_Design_Lie_So_Up, "5");
        WickUIArch("DirectCatGoodsIndus");
        DirectCatGoodsIndus.Instance.SizeYarn(MandanShe, GetType().Name);
    }


    private void TodayStintIndus()
    {
        if (!gameObject.activeInHierarchy) return;
        CardYarnTraffic.YewBow(CFeeble.By_So_Rural_Due, CardYarnTraffic.UseBow(CFeeble.By_So_Rural_Due) + 1);
        //lottoGroup.stopRotate();
        DressReply.OnHide();
        TodayUIArch(GetType().Name);
        ThreadTraffic.Instance.IDWouldFact();
        FriendTraffic.Instance.WouldMagnetFactRaceUse();
        SellTraffic.Instance.IfMagnetFact = false;
    }
}