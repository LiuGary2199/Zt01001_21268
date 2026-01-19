// Project: Plinko
// FileName: DomainTyrannical.cs
// Author: AX
// CreateDate: 20230504
// CreateTime: 14:05
// Description:

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Lofelt.NiceVibrations;

public class DomainTyrannical : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("goldObj")]    public GameObject ToneToo;
[UnityEngine.Serialization.FormerlySerializedAs("cashObj")]    public GameObject ShipToo;
[UnityEngine.Serialization.FormerlySerializedAs("amazonObj")]    public GameObject MetricToo;
[UnityEngine.Serialization.FormerlySerializedAs("BG")]    public GameObject BG;
[UnityEngine.Serialization.FormerlySerializedAs("RewardImage")]    public GameObject EnrichLocal;
[UnityEngine.Serialization.FormerlySerializedAs("lightOff")]
    public GameObject RelicTar;
[UnityEngine.Serialization.FormerlySerializedAs("rewardText")]    public Text MandanLieu;
[UnityEngine.Serialization.FormerlySerializedAs("bucketObjType")]

    public BucketObjType OptionTooSill;
[UnityEngine.Serialization.FormerlySerializedAs("rewardNum")]
    public double MandanCry;
[UnityEngine.Serialization.FormerlySerializedAs("backlight_coin_drop")]
    public GameObject Workforce_Holy_Fair;


    private void Awake()
    {
        MandanCry = 0;
        OptionTooSill = BucketObjType.Gold;
    }

    private void Start()
    {
        SizeTooYarn();
        if (CardYarnTraffic.UseBow(gameObject.name) == 0)
        {
            TodayRoyal();
        }
        else
        {
            WickRoyal();
        }
    }


    private void TodayDew()
    {
        ToneToo.gameObject.SetActive(false);
        ShipToo.gameObject.SetActive(false);
        MetricToo.gameObject.SetActive(false);
    }

    private void LaneDew()
    {
        switch (OptionTooSill)
        {
            case BucketObjType.Cash:
                ShipToo.gameObject.SetActive(true);
                break;
            case BucketObjType.Amazon:
                MetricToo.gameObject.SetActive(true);
                break;
            default:
                ToneToo.gameObject.SetActive(true);
                break;
        }

        MandanLieu.text = MandanCry + "";
    }

    private void SizeTooYarn()
    {
        List<BoxDataItem> boxDataList = LagFlowDon.instance.FactYarn.BoxDataList;
        Dictionary<BoxDataItem, int> boxWeightDic = new Dictionary<BoxDataItem, int>();
        for (int i = 0; i < boxDataList.Count; i++)
        {
            BoxDataItem data = boxDataList[i];
            boxWeightDic.Add(data, (int)data.weight);
        }

        int index = JoinerMine.UseResistJoinerLipid(boxWeightDic);
        BoxDataItem dataItem = boxDataList[index];

        OptionTooSill = EndingMine.SoAlong()
            ? BucketObjType.Gold
            : (BucketObjType)Enum.Parse(typeof(BucketObjType), dataItem.type);

        SizeDomainOfSill(dataItem);
    }

    public void SizeFolkDomain()
    {
        List<BoxDataItem> boxDataList = LagFlowDon.instance.FactYarn.BoxDataList;
        Dictionary<BoxDataItem, int> boxWeightDic = new Dictionary<BoxDataItem, int>();
        for (int i = 0; i < boxDataList.Count; i++)
        {
            BoxDataItem data = boxDataList[i];
            if (data.type == "Cash")
            {
                boxWeightDic.Add(data, (int)data.weight);
            }
        }

        int index = JoinerMine.UseResistJoinerLipid(boxWeightDic);
        BoxDataItem dataItem = boxDataList[index];
        OptionTooSill = EndingMine.SoAlong()
            ? BucketObjType.Gold
            : BucketObjType.Cash;
        SizeDomainOfSill(dataItem);
    }

    private void SizeDomainOfSill(BoxDataItem dataItem)
    {
        MandanCry = dataItem.reward_num;
        switch (OptionTooSill)
        {
            case BucketObjType.Cash:
                double cashReward = MandanCry * GameUtil.GetCashMultiWithOutRandom();
                MandanCry = Math.Round(cashReward, 2);
                break;
            case BucketObjType.Amazon:
                //Debug.Log("base:" + rewardNum + " ,multi:" + GameUtil.GetAmazonMulti() + ", sum:" + rewardNum * GameUtil.GetAmazonMulti());
                MandanCry = MandanCry * GameUtil.GetAmazonMulti();
                break;
            default:
                //Debug.Log("base:" + rewardNum + " ,multi:" + GameUtil.GetGoldMulti() + ", sum:" + rewardNum * GameUtil.GetGoldMulti());
                MandanCry = MandanCry * GameUtil.GetGoldMulti();
                break;
        }

        TodayDew();
        AstuteLocal();
    }


    private void WickRoyal()
    {
        BG.GetComponent<Image>().material = LikeTraffic.instance.Learn_MatureRoyal;
        if (RelicTar.gameObject.activeInHierarchy)
        {
            CardYarnTraffic.YewBow(gameObject.name, 1);
            RelicTar.gameObject.SetActive(false);
            SellTraffic.Instance.SitDomainCry();
        }
    }

    public void TodayRoyal()
    {
        BG.GetComponent<Image>().material = null;
        RelicTar.gameObject.SetActive(true);
    }

    public void TodayCardSill()
    {
        CardYarnTraffic.YewBow(gameObject.name, 0);
    }


    private void OnTriggerEnter2D(Collider2D ballObj)
    {
        GameObject FX_inBox = Instantiate(Workforce_Holy_Fair, gameObject.transform);

        SuiteDon.UseCustomer().HissRatify(SuiteSill.SceneMusic.sound_enter_box);
        HapticPatterns.PlayPreset(HapticPatterns.PresetType.Selection);
        SitEnrich();
        SizeTooYarn();

        WickRoyal();
        BefitRaceTraffic.Instance.SitBefitWall();
        FactIndus.Instance.SitAnimalGinCry();
        Destroy(ballObj.gameObject);
    }


    private void SitEnrich()
    {
        switch (OptionTooSill)
        {
            case BucketObjType.Cash:
                GoldsmithTyrannical.EnrichCryLane(gameObject, MandanCry, 1);
                FactIndus.Instance.SitFolk(MandanCry);
                break;
            case BucketObjType.Amazon:
                GoldsmithTyrannical.EnrichCryLane(gameObject, MandanCry, 0);
                FactIndus.Instance.SitColony(MandanCry);
                break;
            default:
                GoldsmithTyrannical.EnrichCryLane(gameObject, MandanCry, 0);
                FactIndus.Instance.SitPrey(MandanCry);
                break;
        }
    }

    public void AstuteLocal()
    {
        EnrichLocal.transform.DOScale(0, 0.1f).SetEase(Ease.InBack).OnComplete(() =>
        {
            LaneDew();
            EnrichLocal.transform.DOScale(1, 0.1f).SetEase(Ease.OutBack);
        });
    }
}