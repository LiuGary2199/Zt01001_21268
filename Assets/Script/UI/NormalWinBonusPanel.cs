// Project: Plinko
// FileName: NormalWinBonusPanel.cs
// Author: AX
// CreateDate: 20230515
// CreateTime: 16:01
// Description:

using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class NormalWinBonusPanel : BaseUIForms
{
    public static NormalWinBonusPanel Instance;

    public NormalSlotController normalSlot;

    public Button getMoreBtn;
    public Button getBtn;

    public GameObject rewardPop01;
    public GameObject rewardPop02;
    public GameObject rewardPop03;


    private Dictionary<RewardType, double> rewardMap;


    private string eventType;

    private string param2;
    private string param3;

    private void Start()
    {
        getMoreBtn.onClick.AddListener(() =>
        {
            ADManager.Instance.playRewardVideo((success) =>
            {
                eventType = "1";
                getMoreBtn.gameObject.SetActive(false);
                getBtn.gameObject.SetActive(false);
                PlaySlot();
            }, SaveDataManager.GetString(CConfig.sv_normal_win_ad_id));
        });

        getBtn.onClick.AddListener(() =>
        {
            ADManager.Instance.NoThanksAddCount();
            eventType = "0";
            GetReward();
        });
    }

    protected override void Awake()
    {
        base.Awake();
        Instance = this;
        rewardMap = new Dictionary<RewardType, double>();
    }

    public void InitData(Dictionary<RewardType, double> map, string rewardSource)
    {
        MusicMgr.GetInstance().PlayEffect(MusicType.UIMusic.sound_bigwin1_open);

        normalSlot.InitMulti();
        getMoreBtn.gameObject.SetActive(true);
        getBtn.gameObject.SetActive(true);
        getBtn.GetComponent<CanvasGroup>().alpha = 0f;
        getBtn.enabled = false;

        DOTween.To(x => getBtn.GetComponent<CanvasGroup>().alpha = x, 0, 1, 0.3f).SetDelay(2f).OnComplete(() =>
        {
            getBtn.enabled = true;
        });
        rewardMap = map;

        rewardPop02.gameObject.SetActive(false);
        rewardPop02.gameObject.SetActive(false);
        rewardPop03.gameObject.SetActive(false);
        rewardPop01.transform.localScale = new Vector3(1f, 1f, 1f);
        rewardPop02.transform.localScale = new Vector3(1f, 1f, 1f);
        rewardPop03.transform.localScale = new Vector3(1f, 1f, 1f);

        List<RewardType> keyList = new List<RewardType>();
        List<double> valueList = new List<double>();

        foreach (var item in rewardMap)
        {
            keyList.Add(item.Key);
            valueList.Add(item.Value);
        }

        if (rewardMap.Count == 1)
        {
            rewardPop01.transform.localPosition = new Vector3(0f, 380f, 0f);
            rewardPop01.gameObject.SetActive(true);
            rewardPop01.gameObject.GetComponent<NormalRewardPopController>().InitData(keyList[0], valueList[0]);
            param2 = valueList[0].ToString();
            param3 = GetParam3(keyList[0]);
        }

        if (rewardMap.Count == 2)
        {
            rewardPop01.transform.localPosition = new Vector3(-220f, 350f, 0f);
            rewardPop02.transform.localPosition = new Vector3(220f, 350f, 0f);

            rewardPop01.gameObject.SetActive(true);
            rewardPop02.gameObject.SetActive(true);
            rewardPop01.gameObject.GetComponent<NormalRewardPopController>().InitData(keyList[0], valueList[0]);
            rewardPop02.gameObject.GetComponent<NormalRewardPopController>().InitData(keyList[1], valueList[1]);
            param2 = "0";
            param3 = "0";
            for (int i = 0; i < keyList.Count; i++)
            {
                if (keyList[i] == RewardType.Cash)
                {
                    param2 = valueList[i].ToString();
                    param3 = "1";
                }
            }
        }

        if (rewardMap.Count == 3)
        {
            rewardPop01.transform.localPosition = new Vector3(0f, 500f, 0f);
            rewardPop02.transform.localPosition = new Vector3(-240f, 250f, 0f);
            rewardPop03.transform.localPosition = new Vector3(240f, 250f, 0f);

            rewardPop01.transform.localScale *= 0.8f;
            rewardPop02.transform.localScale *= 0.8f;
            rewardPop03.transform.localScale *= 0.8f;

            rewardPop01.gameObject.SetActive(true);
            rewardPop02.gameObject.SetActive(true);
            rewardPop03.gameObject.SetActive(true);

            rewardPop01.gameObject.GetComponent<NormalRewardPopController>().InitData(keyList[0], valueList[0]);
            rewardPop02.gameObject.GetComponent<NormalRewardPopController>().InitData(keyList[1], valueList[1]);
            rewardPop03.gameObject.GetComponent<NormalRewardPopController>().InitData(keyList[2], valueList[2]);

            param2 = "0";
            param3 = "0";
            for (int i = 0; i < keyList.Count; i++)
            {
                if (keyList[i] == RewardType.Cash)
                {
                    param2 = valueList[i].ToString();
                    param3 = "1";
                }
            }
        }
    }

    private int GetSlotIndex()
    {
        int sumWeight = 0;
        foreach (SlotItem wg in NetInfoMgr.instance.InitData.slot_group)
        {
            sumWeight += wg.weight;
        }

        int r = Random.Range(0, sumWeight);
        int nowWeight = 0;
        int index = 0;
        foreach (SlotItem wg in NetInfoMgr.instance.InitData.slot_group)
        {
            nowWeight += wg.weight;
            if (nowWeight > r)
            {
                return index;
            }

            index++;
        }

        return 0;
    }


    private string GetParam3(RewardType type)
    {
        switch (type)
        {
            case RewardType.Cash:
                return "1";
            case RewardType.Gold:
                return "2";
            default:
                return "3";
        }
    }


    private void PlaySlot()
    {
        int index = GetSlotIndex();
        normalSlot.TakeSlot(index, (multi) =>
        {
            if (rewardPop01.activeInHierarchy)
            {
                rewardPop01.gameObject.GetComponent<NormalRewardPopController>().ChangeNumAnim(multi);
            }

            if (rewardPop02.activeInHierarchy)
            {
                rewardPop02.gameObject.GetComponent<NormalRewardPopController>().ChangeNumAnim(multi);
            }

            if (rewardPop03.activeInHierarchy)
            {
                rewardPop03.gameObject.GetComponent<NormalRewardPopController>().ChangeNumAnim(multi);
            }

            Invoke(nameof(GetReward), 1f);
        });
    }

    private void CloseNormalPanel()
    {
        PostEventScript.GetInstance()
            .SendEvent(SaveDataManager.GetString(CConfig.sv_normal_win_type), eventType, param2, param3);
        MessageCenterLogic.GetInstance().Send(CConfig.msg_close_panel_and_start);
        MessageCenterLogic.GetInstance().Send(CConfig.msg_show_cash_mask);

        CloseUIForm(GetType().Name);
    }

    private void GetReward()
    {
        if (rewardPop01.activeInHierarchy)
        {
            rewardPop01.gameObject.GetComponent<NormalRewardPopController>().GetNormalWinReward();
        }

        if (rewardPop02.activeInHierarchy)
        {
            rewardPop02.gameObject.GetComponent<NormalRewardPopController>().GetNormalWinReward();
        }

        if (rewardPop03.activeInHierarchy)
        {
            rewardPop03.gameObject.GetComponent<NormalRewardPopController>().GetNormalWinReward();
        }

        CloseNormalPanel();
    }
}