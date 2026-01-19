// Project: Plinko
// FileName: CalciumTooTyrannical.cs
// Author: AX
// CreateDate: 20230522
// CreateTime: 10:13
// Description:

using System;
using UnityEngine;
using UnityEngine.UI;

public class CalciumTooTyrannical : MonoBehaviour
{
    public static CalciumTooTyrannical Instance;
[UnityEngine.Serialization.FormerlySerializedAs("cashImg")]
    public GameObject ShipDew;
[UnityEngine.Serialization.FormerlySerializedAs("goldImg")]    public GameObject ToneDew;
[UnityEngine.Serialization.FormerlySerializedAs("amazonImg")]    public GameObject MetricDew;
[UnityEngine.Serialization.FormerlySerializedAs("circleImg")]    public GameObject BarrelDew;
[UnityEngine.Serialization.FormerlySerializedAs("mainNumText")]
    public Text RookCryLieu;
[UnityEngine.Serialization.FormerlySerializedAs("rewardNumText")]    public Text MandanCryLieu;
[UnityEngine.Serialization.FormerlySerializedAs("mainNum")]
    public int RookCry;
[UnityEngine.Serialization.FormerlySerializedAs("rewardNum")]    public double MandanCry;
[UnityEngine.Serialization.FormerlySerializedAs("scratchObjData")]
    public ScratchObjData StorageTooYarn;

    private void Awake()
    {
        Instance = this;
    }


    private void TodayDew()
    {
        ToneDew.gameObject.SetActive(false);
        ShipDew.gameObject.SetActive(false);
        MetricDew.gameObject.SetActive(false);
        BarrelDew.gameObject.SetActive(false);
    }

    private void LaneDew()
    {
        switch (StorageTooYarn.ScratchObjType)
        {
            case ScratchObjType.Amazon:
                MandanCry = StorageTooYarn.RewardNum * GameUtil.GetAmazonMulti();
                MandanCryLieu.text = "" + MandanCry;
                MetricDew.gameObject.SetActive(true);
                break;
            case ScratchObjType.Cash:
                double cashNum = StorageTooYarn.RewardNum * GameUtil.GetCashMultiWithOutRandom();
                MandanCry = Math.Round(cashNum, 2);
                MandanCryLieu.text = "" + MandanCry;
                ShipDew.gameObject.SetActive(true);
                break;
            default:
                MandanCry = StorageTooYarn.RewardNum * GameUtil.GetGoldMulti();
                MandanCryLieu.text = "" + MandanCry;
                ToneDew.gameObject.SetActive(true);
                break;
        }
        StorageTooYarn.RewardNum = MandanCry;
    }

    public void LaneEntail()
    {
        SuiteDon.UseCustomer().HissRatify(SuiteSill.UIMusic.sound_scratch_reward);
        BarrelDew.gameObject.SetActive(true);
        RookCryLieu.color = new Color(1f, 1f, 0f);
    }

    public void SizeYarn(int num, bool isRewardNumber = false)
    {
        RookCry = num;
        RookCryLieu.text = num + "";
        RookCryLieu.color = new Color(1f, 1f, 1f);
        if (isRewardNumber)
        {
            StorageTooYarn = GameUtil.GetScratchObjData();
        }
        else
        {
            int count = LagFlowDon.instance.FactYarn.scratch_data_list.Count;
            ScratchDataItem item = LagFlowDon.instance.FactYarn.scratch_data_list[UnityEngine.Random.Range(0, count)];
            StorageTooYarn = new ScratchObjData();
            StorageTooYarn.RewardNum = item.reward_num;
            StorageTooYarn.ScratchObjType = (ScratchObjType)Enum.Parse(typeof(ScratchObjType), item.type);
        }

        if (EndingMine.SoAlong())
        {
            StorageTooYarn.ScratchObjType = ScratchObjType.Gold;
        }

        TodayDew();
        LaneDew();
    }
}