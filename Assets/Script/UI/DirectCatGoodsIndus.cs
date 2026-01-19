// Project: Plinko
// FileName: DirectCatGoodsIndus.cs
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

public class DirectCatGoodsIndus : DietUIMovie
{
    public static DirectCatGoodsIndus Instance;
[UnityEngine.Serialization.FormerlySerializedAs("normalSlot")]
    public DirectSellTyrannical DesignSell;
[UnityEngine.Serialization.FormerlySerializedAs("getMoreBtn")]
    public Button GasPagePen;
[UnityEngine.Serialization.FormerlySerializedAs("getBtn")]    public Button GasPen;
[UnityEngine.Serialization.FormerlySerializedAs("rewardPop01")]
    public GameObject MandanTow01;
[UnityEngine.Serialization.FormerlySerializedAs("rewardPop02")]    public GameObject MandanTow02;
[UnityEngine.Serialization.FormerlySerializedAs("rewardPop03")]    public GameObject MandanTow03;


    private Dictionary<RewardType, double> MandanShe;


    private string TenthSill;

    private string Color2;
    private string Color3;

    private void Start()
    {
        GasPagePen.onClick.AddListener(() =>
        {
            ADTraffic.Customer.WrenEnrichTwist((success) =>
            {
                TenthSill = "1";
                GasPagePen.gameObject.SetActive(false);
                GasPen.gameObject.SetActive(false);
                HissSell();
            }, CardYarnTraffic.UseMakeup(CFeeble.By_Design_Lie_So_Up));
        });

        GasPen.onClick.AddListener(() =>
        {
            ADTraffic.Customer.SoAwhileSitHobby();
            TenthSill = "0";
            UseEnrich();
        });
    }

    protected override void Awake()
    {
        base.Awake();
        Instance = this;
        MandanShe = new Dictionary<RewardType, double>();
    }

    public void SizeYarn(Dictionary<RewardType, double> map, string rewardSource)
    {
        SuiteDon.UseCustomer().HissRatify(SuiteSill.UIMusic.sound_bigwin1_open);

        DesignSell.SizeHilly();
        GasPagePen.gameObject.SetActive(true);
        GasPen.gameObject.SetActive(true);
        GasPen.GetComponent<CanvasGroup>().alpha = 0f;
        GasPen.enabled = false;

        DOTween.To(x => GasPen.GetComponent<CanvasGroup>().alpha = x, 0, 1, 0.3f).SetDelay(2f).OnComplete(() =>
        {
            GasPen.enabled = true;
        });
        MandanShe = map;

        MandanTow02.gameObject.SetActive(false);
        MandanTow02.gameObject.SetActive(false);
        MandanTow03.gameObject.SetActive(false);
        MandanTow01.transform.localScale = new Vector3(1f, 1f, 1f);
        MandanTow02.transform.localScale = new Vector3(1f, 1f, 1f);
        MandanTow03.transform.localScale = new Vector3(1f, 1f, 1f);

        List<RewardType> keyList = new List<RewardType>();
        List<double> valueList = new List<double>();

        foreach (var item in MandanShe)
        {
            keyList.Add(item.Key);
            valueList.Add(item.Value);
        }

        if (MandanShe.Count == 1)
        {
            MandanTow01.transform.localPosition = new Vector3(0f, 380f, 0f);
            MandanTow01.gameObject.SetActive(true);
            MandanTow01.gameObject.GetComponent<DirectEnrichTowTyrannical>().SizeYarn(keyList[0], valueList[0]);
            Color2 = valueList[0].ToString();
            Color3 = UseParam3(keyList[0]);
        }

        if (MandanShe.Count == 2)
        {
            MandanTow01.transform.localPosition = new Vector3(-220f, 350f, 0f);
            MandanTow02.transform.localPosition = new Vector3(220f, 350f, 0f);

            MandanTow01.gameObject.SetActive(true);
            MandanTow02.gameObject.SetActive(true);
            MandanTow01.gameObject.GetComponent<DirectEnrichTowTyrannical>().SizeYarn(keyList[0], valueList[0]);
            MandanTow02.gameObject.GetComponent<DirectEnrichTowTyrannical>().SizeYarn(keyList[1], valueList[1]);
            Color2 = "0";
            Color3 = "0";
            for (int i = 0; i < keyList.Count; i++)
            {
                if (keyList[i] == RewardType.Cash)
                {
                    Color2 = valueList[i].ToString();
                    Color3 = "1";
                }
            }
        }

        if (MandanShe.Count == 3)
        {
            MandanTow01.transform.localPosition = new Vector3(0f, 500f, 0f);
            MandanTow02.transform.localPosition = new Vector3(-240f, 250f, 0f);
            MandanTow03.transform.localPosition = new Vector3(240f, 250f, 0f);

            MandanTow01.transform.localScale *= 0.8f;
            MandanTow02.transform.localScale *= 0.8f;
            MandanTow03.transform.localScale *= 0.8f;

            MandanTow01.gameObject.SetActive(true);
            MandanTow02.gameObject.SetActive(true);
            MandanTow03.gameObject.SetActive(true);

            MandanTow01.gameObject.GetComponent<DirectEnrichTowTyrannical>().SizeYarn(keyList[0], valueList[0]);
            MandanTow02.gameObject.GetComponent<DirectEnrichTowTyrannical>().SizeYarn(keyList[1], valueList[1]);
            MandanTow03.gameObject.GetComponent<DirectEnrichTowTyrannical>().SizeYarn(keyList[2], valueList[2]);

            Color2 = "0";
            Color3 = "0";
            for (int i = 0; i < keyList.Count; i++)
            {
                if (keyList[i] == RewardType.Cash)
                {
                    Color2 = valueList[i].ToString();
                    Color3 = "1";
                }
            }
        }
    }

    private int UseSellLipid()
    {
        int sumWeight = 0;
        foreach (SlotItem wg in LagFlowDon.instance.SizeYarn.slot_group)
        {
            sumWeight += wg.weight;
        }

        int r = Random.Range(0, sumWeight);
        int nowWeight = 0;
        int index = 0;
        foreach (SlotItem wg in LagFlowDon.instance.SizeYarn.slot_group)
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


    private string UseParam3(RewardType type)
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


    private void HissSell()
    {
        int index = UseSellLipid();
        DesignSell.LeadSell(index, (multi) =>
        {
            if (MandanTow01.activeInHierarchy)
            {
                MandanTow01.gameObject.GetComponent<DirectEnrichTowTyrannical>().AstuteCryInch(multi);
            }

            if (MandanTow02.activeInHierarchy)
            {
                MandanTow02.gameObject.GetComponent<DirectEnrichTowTyrannical>().AstuteCryInch(multi);
            }

            if (MandanTow03.activeInHierarchy)
            {
                MandanTow03.gameObject.GetComponent<DirectEnrichTowTyrannical>().AstuteCryInch(multi);
            }

            Invoke(nameof(UseEnrich), 1f);
        });
    }

    private void TodayDirectIndus()
    {
        ComeSquatHunger.UseCustomer()
            .UrgeSquat(CardYarnTraffic.UseMakeup(CFeeble.By_Design_Lie_Moat), TenthSill, Color2, Color3);
        AntennaBreastForty.UseCustomer().Urge(CFeeble.msg_Adopt_Quill_and_Tower);
        AntennaBreastForty.UseCustomer().Urge(CFeeble.Fly_Wear_Ship_Must);

        TodayUIArch(GetType().Name);
    }

    private void UseEnrich()
    {
        if (MandanTow01.activeInHierarchy)
        {
            MandanTow01.gameObject.GetComponent<DirectEnrichTowTyrannical>().UseDirectCatEnrich();
        }

        if (MandanTow02.activeInHierarchy)
        {
            MandanTow02.gameObject.GetComponent<DirectEnrichTowTyrannical>().UseDirectCatEnrich();
        }

        if (MandanTow03.activeInHierarchy)
        {
            MandanTow03.gameObject.GetComponent<DirectEnrichTowTyrannical>().UseDirectCatEnrich();
        }

        TodayDirectIndus();
    }
}