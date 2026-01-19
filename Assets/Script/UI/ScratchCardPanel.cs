// Project: Plinko
// FileName: ScratchCardPanel.cs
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

public class ScratchCardPanel : BaseUIForms
{
    public SkeletonGraphic titleAnim;

    public Button closeBtn;

    public ScratchCardManager targetCard;
    public ScratchCardManager mainCard;

    public float cardLessProgress;

    public Text targetNum01;
    public Text targetNum02;

    public List<ScratchObjController> mainCardObjList;


    private bool targetCardFlag;
    private bool mainCardFlag;

    private int scratchWinMaxCount;
    private int thisWinCount;

    private List<int> targetNumList;

    private Dictionary<RewardType, double> rewardMap;


    public override void Display()
    {
        base.Display();

        PostEventScript.GetInstance().SendEvent("1008");

        titleAnim.AnimationState.SetAnimation(0, "chuxian", false);
        titleAnim.AnimationState.AddAnimation(0, "xunhuan", true, 0f);

        targetCardFlag = false;
        mainCardFlag = false;

        InitGameData();
    }

    protected override void Awake()
    {
        base.Awake();
        scratchWinMaxCount = NetInfoMgr.instance.GameData.scratch_win_max_count;
        thisWinCount = 0;
    }

    private void Start()
    {
        closeBtn.onClick.AddListener(() => { CloseScratchCardPanel(); });


        MessageCenterLogic.GetInstance().Register(CConfig.msg_close_panel_and_start,
            (messageData) => { CloseScratchCardPanel(); });
    }

    private void Update()
    {
        if (!targetCardFlag && targetCard.Progress.GetProgress() > 0.7f)
        {
            targetCardFlag = true;
            targetCard.FillScratchCard();
            if (mainCardFlag)
            {
                ShowScratchBonus();
            }
        }

        if (!mainCardFlag && mainCard.Progress.GetProgress() > cardLessProgress)
        {
            mainCardFlag = true;
            mainCard.FillScratchCard();
            if (targetCardFlag)
            {
                ShowScratchBonus();
            }
        }
    }


    private void ShowLittleBonusPanel()
    {
        if (rewardMap.Count > 0)
        {
            SaveDataManager.SetString(CConfig.sv_normal_win_type, "1009");
            SaveDataManager.SetString(CConfig.sv_normal_win_ad_id, "4");
            OpenUIForm("NormalWinBonusPanel");
            NormalWinBonusPanel.Instance.InitData(rewardMap, GetType().Name);
        }
        else
        {
            CloseScratchCardPanel();
        }
    }

    private void ShowScratchBonus()
    {
        List<ScratchObjController> objList = new List<ScratchObjController>();


        foreach (ScratchObjController obj in mainCardObjList)
        {
            if (targetNumList.Contains(obj.mainNum))
            {
                string type = obj.scratchObjData.ScratchObjType.ToString();
                RewardType rewardType = (RewardType) Enum.Parse(typeof(RewardType), type);
                if (rewardMap.ContainsKey(rewardType))
                {
                    rewardMap[rewardType] =
                        rewardMap[rewardType] + obj.scratchObjData.RewardNum;
                }
                else
                {
                    rewardMap.Add(rewardType, obj.scratchObjData.RewardNum);
                }

                objList.Add(obj);
            }
        }

        float timeTemp = 0f;

        for (int i = 0; i < objList.Count; i++)
        {
            ScratchObjController obj = objList[i];
            obj.transform.DOScale(1, 0f).SetDelay(timeTemp).OnComplete(() => { obj.ShowTarget(); });

            timeTemp += 0.15f;
        }

        Invoke(nameof(ShowLittleBonusPanel), 0.6f + timeTemp);
    }


    private int GetRandomObjNum()
    {
        return Random.Range(1, 71);
    }

    private void InitGameData()
    {
        rewardMap = new Dictionary<RewardType, double>();
        targetNumList = GetTargetList();
        thisWinCount = Random.Range(0, scratchWinMaxCount);

        List<int> mainNumList = new List<int>();
        for (int i = 0; i < thisWinCount; i++)
        {
            int index = Random.Range(0, 2);
            int num = targetNumList[index];
            mainNumList.Add(num);
        }

        while (mainNumList.Count < 9)
        {
            int num = GetRandomObjNum();
            if (!mainNumList.Contains(num))
            {
                mainNumList.Add(num);
            }
        }

        mainNumList = RandomUtil.RandomSort(mainNumList);

        for (int i = 0; i < mainNumList.Count; i++)
        {
            mainCardObjList[i].InitData(mainNumList[i], targetNumList.Contains(mainNumList[i]));
        }
    }

    private List<int> GetTargetList()
    {
        List<int> targetList = new List<int>();
        int num1 = GetRandomObjNum();
        targetList.Add(num1);
        int num2 = GetRandomObjNum();
        while (num1 == num2)
        {
            num2 = GetRandomObjNum();
        }

        targetList.Add(num2);
        targetNum01.text = num1.ToString();
        targetNum02.text = num2.ToString();

        return targetList;
    }

    private void CloseScratchCardPanel()
    {
        if (!gameObject.activeInHierarchy) return;
        targetCard.ClearScratchCard();
        mainCard.ClearScratchCard();
        Invoke(nameof(ClosePanel), 0.1f);
    }

    private void ClosePanel()
    {
        SaveDataManager.SetInt(CConfig.sv_ad_trial_num, SaveDataManager.GetInt(CConfig.sv_ad_trial_num) + 1);

        CloseUIForm(GetType().Name);
        PillarManager.Instance.StartLittleGameTimeBar();
        PlinkoManager.Instance.ReStartGame();
        SlotManager.Instance.inLittleGame = false;
    }
}