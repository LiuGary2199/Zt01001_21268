// Project: Plinko
// FileName: CalciumGarbIndus.cs
// Author: AX
// CreateDate: 20230510
// CreateTime: 10:28
// Description:

using System;
using System.Collections.Generic;
using DG.Tweening;
using ScratchCardAsset;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class CalciumGarbIndus : DietUIMovie
{
[UnityEngine.Serialization.FormerlySerializedAs("titleAnim")]    public SkeletonGraphic ChartInch;
[UnityEngine.Serialization.FormerlySerializedAs("closeBtn")]
    public Button AdoptPen;
[UnityEngine.Serialization.FormerlySerializedAs("targetCard")]
    public ScratchCardManager AbsorbGarb;
[UnityEngine.Serialization.FormerlySerializedAs("mainCard")]    public ScratchCardManager RookGarb;
[UnityEngine.Serialization.FormerlySerializedAs("cardLessProgress")]
    public float TreePoolHardwood;
[UnityEngine.Serialization.FormerlySerializedAs("targetNum01")]
    public Text AbsorbCry01;
[UnityEngine.Serialization.FormerlySerializedAs("targetNum02")]    public Text AbsorbCry02;
[UnityEngine.Serialization.FormerlySerializedAs("mainCardObjList")]
    public List<CalciumTooTyrannical> RookGarbTooDirt;


    private bool AbsorbGarbFeed;
    private bool RookGarbFeed;

    private int StorageCatHutHobby;
    private int DimeCatHobby;

    private List<int> AbsorbCryDirt;

    private Dictionary<RewardType, double> MandanShe;


    public override void Display()
    {
        base.Display();

        ComeSquatHunger.UseCustomer().UrgeSquat("1008");

        ChartInch.AnimationState.SetAnimation(0, "chuxian", false);
        ChartInch.AnimationState.AddAnimation(0, "xunhuan", true, 0f);

        AbsorbGarbFeed = false;
        RookGarbFeed = false;

        SizeFactYarn();
    }

    protected override void Awake()
    {
        base.Awake();
        StorageCatHutHobby = LagFlowDon.instance.FactYarn.scratch_win_max_count;
        DimeCatHobby = 0;
    }

    private void Start()
    {
        AdoptPen.onClick.AddListener(() => { TodayCalciumGarbIndus(); });


        AntennaBreastForty.UseCustomer().Squirrel(CFeeble.msg_Adopt_Quill_and_Tower,
            (messageData) => { TodayCalciumGarbIndus(); });
    }

    private void Update()
    {
        if (!AbsorbGarbFeed && AbsorbGarb.Progress.GetProgress() > 0.7f)
        {
            AbsorbGarbFeed = true;
            AbsorbGarb.FillScratchCard();
            if (RookGarbFeed)
            {
                LaneCalciumGoods();
            }
        }

        if (!RookGarbFeed && RookGarb.Progress.GetProgress() > TreePoolHardwood)
        {
            RookGarbFeed = true;
            RookGarb.FillScratchCard();
            if (AbsorbGarbFeed)
            {
                LaneCalciumGoods();
            }
        }
    }


    private void LaneMagnetGoodsIndus()
    {
        if (MandanShe.Count > 0)
        {
            CardYarnTraffic.YewMakeup(CFeeble.By_Design_Lie_Moat, "1009");
            CardYarnTraffic.YewMakeup(CFeeble.By_Design_Lie_So_Up, "4");
            WickUIArch("DirectCatGoodsIndus");
            DirectCatGoodsIndus.Instance.SizeYarn(MandanShe, GetType().Name);
        }
        else
        {
            TodayCalciumGarbIndus();
        }
    }

    private void LaneCalciumGoods()
    {
        List<CalciumTooTyrannical> objList = new List<CalciumTooTyrannical>();


        foreach (CalciumTooTyrannical obj in RookGarbTooDirt)
        {
            if (AbsorbCryDirt.Contains(obj.RookCry))
            {
                string type = obj.StorageTooYarn.ScratchObjType.ToString();
                RewardType MandanSill= (RewardType) Enum.Parse(typeof(RewardType), type);
                if (MandanShe.ContainsKey(MandanSill))
                {
                    MandanShe[MandanSill] =
                        MandanShe[MandanSill] + obj.StorageTooYarn.RewardNum;
                }
                else
                {
                    MandanShe.Add(MandanSill, obj.StorageTooYarn.RewardNum);
                }

                objList.Add(obj);
            }
        }

        float timeTemp = 0f;

        for (int i = 0; i < objList.Count; i++)
        {
            CalciumTooTyrannical obj = objList[i];
            obj.transform.DOScale(1, 0f).SetDelay(timeTemp).OnComplete(() => { obj.LaneEntail(); });

            timeTemp += 0.15f;
        }

        Invoke(nameof(LaneMagnetGoodsIndus), 0.6f + timeTemp);
    }


    private int UseJoinerTooCry()
    {
        return Random.Range(1, 71);
    }

    private void SizeFactYarn()
    {
        MandanShe = new Dictionary<RewardType, double>();
        AbsorbCryDirt = UseEntailDirt();
        DimeCatHobby = Random.Range(0, StorageCatHutHobby);

        List<int> mainNumList = new List<int>();
        for (int i = 0; i < DimeCatHobby; i++)
        {
            int index = Random.Range(0, 2);
            int num = AbsorbCryDirt[index];
            mainNumList.Add(num);
        }

        while (mainNumList.Count < 9)
        {
            int num = UseJoinerTooCry();
            if (!mainNumList.Contains(num))
            {
                mainNumList.Add(num);
            }
        }

        mainNumList = JoinerMine.JoinerPart(mainNumList);

        for (int i = 0; i < mainNumList.Count; i++)
        {
            RookGarbTooDirt[i].SizeYarn(mainNumList[i], AbsorbCryDirt.Contains(mainNumList[i]));
        }
    }

    private List<int> UseEntailDirt()
    {
        List<int> targetList = new List<int>();
        int num1 = UseJoinerTooCry();
        targetList.Add(num1);
        int num2 = UseJoinerTooCry();
        while (num1 == num2)
        {
            num2 = UseJoinerTooCry();
        }

        targetList.Add(num2);
        AbsorbCry01.text = num1.ToString();
        AbsorbCry02.text = num2.ToString();

        return targetList;
    }

    private void TodayCalciumGarbIndus()
    {
        if (!gameObject.activeInHierarchy) return;
        AbsorbGarb.ClearScratchCard();
        RookGarb.ClearScratchCard();
        Invoke(nameof(TodayIndus), 0.1f);
    }

    private void TodayIndus()
    {
        CardYarnTraffic.YewBow(CFeeble.By_So_Rural_Due, CardYarnTraffic.UseBow(CFeeble.By_So_Rural_Due) + 1);

        TodayUIArch(GetType().Name);
        FriendTraffic.Instance.WouldMagnetFactRaceUse();
        ThreadTraffic.Instance.IDWouldFact();
        SellTraffic.Instance.IfMagnetFact = false;
    }
}