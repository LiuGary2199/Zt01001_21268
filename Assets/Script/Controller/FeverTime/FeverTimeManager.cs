// Project: Plinko
// FileName: FeverTimeManager.cs
// Author: AX
// CreateDate: 20230508
// CreateTime: 16:04
// Description:

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class 
    FeverTimeManager : MonoBehaviour
{
    public static FeverTimeManager Instance;

    public Image progressImg;

    private int feverLimit;
    private int feverTime;

    private int currentTime;
    private int currentBall;

    public bool isFeverTime;

    private double startCash;
    private double endCash;

    private bool passFeverTime;

    private void Awake()
    {
        Instance = this;
        isFeverTime = false;
        passFeverTime = false;
        feverLimit = NetInfoMgr.instance.GameData.fever_limit;
        feverTime = NetInfoMgr.instance.GameData.fever_time;
    }

    private void Start()
    {
        ClearData();
    }


    private void Update()
    {
        if (isFeverTime)
        {
            if (!passFeverTime)
            {
                progressImg.fillAmount -= Time.deltaTime / feverTime;
                if (progressImg.fillAmount == 0)
                {
                    CloseFeverTime();
                }
            }
        }
    }

    public void StopFever()
    {
        passFeverTime = true;
    }

    public void ReStartFeverTime()
    {
        passFeverTime = false;
    }

    public void ClearData()
    {
        currentBall = SaveDataManager.GetInt(CConfig.sv_fever_time_current);
        RefreshProgress();
    }


    public void AddFeverBall()
    {
        if (isFeverTime) return;

        currentBall++;
        SaveDataManager.SetInt(CConfig.sv_fever_time_current, currentBall);
        RefreshProgress();
        if (currentBall == feverLimit)
        {
            StartFeverTime();
        }
    }

    private void StartFeverTime()
    {
        SaveDataManager.SetInt(CConfig.sv_fever_time_current, 0);
        PostEventScript.GetInstance().SendEvent("1006");

        MusicMgr.GetInstance().PlayBg(MusicType.UIMusic.sound_fever_bgm);

        startCash = SaveDataManager.GetDouble(CConfig.sv_CumulativeCash);
        isFeverTime = true;
        currentTime = feverTime;
        PillarManager.Instance?.CloseBigWinPillar();
        SteelBallManager.Instance.StartFeverTimeForSteelBall();
        PillarManager.Instance?.PillarGroupMove();
        Fx_Group.Instance.FX_Fever.SetActive(true);
        if (CommonUtil.IsApple())
        {
            InvokeRepeating(nameof(AutoDropBall), 0, 1);
        }
    }
    private void AutoDropBall()
    {
        SteelBallManager.Instance.AutoDropBall(3);
    }

    private void CloseFeverTime()
    {
        MusicMgr.GetInstance().PlayBg(MusicType.UIMusic.sound_bgm);

        Fx_Group.Instance.FX_Fever.SetActive(false);
        isFeverTime = false;
        SteelBallManager.Instance.CloseFeverTimeForSteelBall();
        ClearData();
        if (CommonUtil.IsApple())
        {
            CancelInvoke(nameof(AutoDropBall));
            return;
        }

        endCash = SaveDataManager.GetDouble(CConfig.sv_CumulativeCash);
        double cash = Math.Round((endCash - startCash), 2);
        SaveDataManager.SetDouble(CConfig.sv_big_win_cash, cash);
        PlinkoManager.Instance.StopGame();

        SaveDataManager.SetString(CConfig.sv_big_win_type, "1007");
        SaveDataManager.SetString(CConfig.sv_big_win_ad_id, "3");

        UIManager.GetInstance().ShowUIForms("BigWinBonusPanel");
    }

    private void RefreshProgress()
    {
        progressImg.fillAmount = 1f * currentBall / feverLimit;
    }
}