// Project: Plinko
// FileName: LottoPanel.cs
// Author: AX
// CreateDate: 20230523
// CreateTime: 10:05
// Description:

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LottoPanel : BaseUIForms
{
    public static LottoPanel Instance;

    public Button playBtn;

    public Button closeBtn;

    public LottoGroup lottoGroup;
    private Dictionary<RewardType, double> rewardMap;

    private bool isFinish;


    protected override void Awake()
    {
        base.Awake();
        Instance = this;
    }


    public override void Display()
    {
        base.Display();
        closeBtn.gameObject.SetActive(true);
        PostEventScript.GetInstance().SendEvent("1010");
        playBtn.gameObject.SetActive(true);
        lottoGroup.Init();
    }

    public override void Hidding()
    {
        base.Hidding();
    }

    private void Start()
    {
        playBtn.onClick.AddListener(() =>
        {
            isFinish = false;
            closeBtn.gameObject.SetActive(false);
            playBtn.gameObject.SetActive(false);
            lottoGroup.startLotto();
        });

        closeBtn.onClick.AddListener(() => { CloseLottoPanel(); });

        MessageCenterLogic.GetInstance()
            .Register(CConfig.msg_close_panel_and_start, (messageData) => { CloseLottoPanel(); });
    }


    public void ShowLottoBonus(LottoObjData lottoObjData)
    {
        if (isFinish) return;
        isFinish = true;

        rewardMap = new Dictionary<RewardType, double>();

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
        RewardType rewardType = (RewardType) Enum.Parse(typeof(RewardType), type);
        rewardMap.Add(rewardType, lottoObjData.RewardNum);

        SaveDataManager.SetString(CConfig.sv_normal_win_type, "1011");
        SaveDataManager.SetString(CConfig.sv_normal_win_ad_id, "5");
        OpenUIForm("NormalWinBonusPanel");
        NormalWinBonusPanel.Instance.InitData(rewardMap, GetType().Name);
    }


    private void CloseLottoPanel()
    {
        if (!gameObject.activeInHierarchy) return;
        SaveDataManager.SetInt(CConfig.sv_ad_trial_num, SaveDataManager.GetInt(CConfig.sv_ad_trial_num) + 1);
        //lottoGroup.stopRotate();
        lottoGroup.OnHide();
        CloseUIForm(GetType().Name);
        PlinkoManager.Instance.ReStartGame();
        PillarManager.Instance.StartLittleGameTimeBar();
        SlotManager.Instance.inLittleGame = false;
    }
}