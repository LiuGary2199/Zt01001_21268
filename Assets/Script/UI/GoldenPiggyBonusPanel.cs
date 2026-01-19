// Project: Plinko
// FileName: GoldenPiggyBonusPanel.cs
// Author: AX
// CreateDate: 20230510
// CreateTime: 14:41
// Description:

using System;
using UnityEngine;
using UnityEngine.UI;
using Random = System.Random;

public class GoldenPiggyBonusPanel : BaseUIForms
{
    public Button getRewardBtn;
    public Button closeBtn;

    public Text rewardNum;
    public Text descNum;

    public GameObject adImg;

    private double cashRewardNum;

    private string eventType;

    I2.Loc.LocalizedString coinSign = "coinSign";

    public override void Display()
    {
        base.Display();
        InitData();
    }

    private void Start()
    {
        getRewardBtn.onClick.AddListener(() =>
        {
            ADManager.Instance.playRewardVideo((success) =>
            {
                eventType = "1";
                GetReward();
            }, "7");

        });

        closeBtn.onClick.AddListener(() =>
        {
            eventType = "0";
            ADManager.Instance.NoThanksAddCount();
            CloseGoldenPanel();
        });
    }


    public void InitData()
    {
        double num = NetInfoMgr.instance.GameData.golden_piggy_cash_num * GameUtil.GetCashMulti();
        cashRewardNum = Math.Round(num, 2);
        rewardNum.text = cashRewardNum.ToString();
        descNum.text = cashRewardNum.ToString();
    }


    private void GetReward()
    {
        eventType = "1";
        GamePanel.Instance.AddCashWithNum(transform, cashRewardNum);
        GamePanel.Instance.ClearGoldenPiggy();
        CloseGoldenPanel();
    }

    private void CloseGoldenPanel()
    {
        PostEventScript.GetInstance().SendEvent("1014", eventType, cashRewardNum.ToString());
        CloseUIForm(GetType().Name);
        PlinkoManager.Instance.ReStartGame();
    }


}