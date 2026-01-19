using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using Spine;
using UnityEngine;
using Random = UnityEngine.Random;

public class GameUtil
{

    public static string GetCurrencySign()
    {
        I2.Loc.LocalizedString coinSign = "coinSign";
        return coinSign;
    }

    public static BubbleObjData GetBubbleObjData()
    {
        BubbleObjData bubbleObjData = new BubbleObjData();
        List<BubbleDataItem> bubbleDataList = NetInfoMgr.instance.GameData.bubble_data_list;
        double maxWeight = 0;
        foreach (BubbleDataItem item in bubbleDataList)
        {
            double weight = item.weight;
            if (item.type == "Cash")
            {
                weight *= GetCashWeightMulti();
                item.weight = weight;
            }

            maxWeight += weight;
        }

        float randomNum = Random.Range(0, (float)maxWeight);

        double tempNum = 0;

        foreach (BubbleDataItem item in bubbleDataList)
        {
            tempNum += item.weight;
            if (tempNum >= randomNum)
            {
                bubbleObjData.BubbleObjType = (BubbleObjType)Enum.Parse(typeof(BubbleObjType), item.type);
                bubbleObjData.RewardNum = item.reward_num;
                break;
            }
        }

        switch (bubbleObjData.BubbleObjType)
        {
            case BubbleObjType.Gold:
                bubbleObjData.RewardNum = bubbleObjData.RewardNum * GetGoldMulti();
                break;
            case BubbleObjType.Cash:
                double cashReward = bubbleObjData.RewardNum * GetCashMulti();
                bubbleObjData.RewardNum = Math.Round(cashReward, 2);
                break;
            case BubbleObjType.Amazon:
                bubbleObjData.RewardNum = bubbleObjData.RewardNum * GetAmazonMulti();
                break;
        }

        return bubbleObjData;
    }

    public static LottoObjData GetLottoObjData()
    {
        LottoObjData lottoObjData = new LottoObjData();
        List<LottoDataItem> lottoDataList = NetInfoMgr.instance.GameData.lotto_data_list;
        double maxWeight = 0;
        foreach (LottoDataItem item in lottoDataList)
        {
            double weight = item.weight;
            // if (item.type == "Cash")
            // {
            //     weight *= GetCashWeightMulti();
            //     item.weight = weight;
            // }

            maxWeight += weight;
        }

        float randomNum = Random.Range(0, (float)maxWeight);

        double tempNum = 0;
        int index = 0;
        foreach (LottoDataItem item in lottoDataList)
        {
            tempNum += item.weight;
            if (tempNum >= randomNum)
            {
                lottoObjData.LottoObjType = (LottoObjType)Enum.Parse(typeof(LottoObjType), item.type);
                lottoObjData.RewardNum = item.reward_num;
                lottoObjData.ObjIndex = index;
                break;
            }

            index++;
        }

        return lottoObjData;
    }


    public static ScratchObjData GetScratchObjData()
    {
        ScratchObjData scratchObjData = new ScratchObjData();
        List<ScratchDataItem> scratchDataList = NetInfoMgr.instance.GameData.scratch_data_list;
        double maxWeight = 0;
        foreach (ScratchDataItem item in scratchDataList)
        {
            double weight = item.weight;
            // if (item.type == "Cash")
            // {
            //     weight *= GetCashWeightMulti();
            //     item.weight = weight;
            // }

            maxWeight += weight;
        }

        float randomNum = Random.Range(0, (float)maxWeight);

        double tempNum = 0;
        foreach (ScratchDataItem item in scratchDataList)
        {
            tempNum += item.weight;
            if (tempNum >= randomNum)
            {
                scratchObjData.ScratchObjType = (ScratchObjType)Enum.Parse(typeof(ScratchObjType), item.type);
                scratchObjData.RewardNum = item.reward_num;
                break;
            }
        }

        return scratchObjData;
    }

    public static SlotObjData GetSlotObjData()
    {
        SlotObjData slotObjData = new SlotObjData();

        List<SlotDataItem> slotList = new List<SlotDataItem>(NetInfoMgr.instance.GameData.slot_data_list);

        // foreach (SlotDataItem item in slotList)
        // {
        //     if (item.type == "Cash")
        //     {
        //         item.weight = item.weight * GetCashWeightMulti();
        //     }
        // }


        double maxWeight = 0;
        foreach (SlotDataItem item in slotList)
        {
            maxWeight += item.weight;
        }

        float randomNum = Random.Range(0, (float)maxWeight);

        double tempNum = 0;
        foreach (SlotDataItem item in slotList)
        {
            tempNum += item.weight;
            if (tempNum >= randomNum)
            {
                slotObjData.SlotObjType = (SlotObjType)Enum.Parse(typeof(SlotObjType), item.type);
                slotObjData.RewardNum = item.reward_num;
                break;
            }
        }

        return slotObjData;
    }


    public static SlotObjData GetSlotObjDataWithOutThanks()
    {
        SlotObjData slotObjData = new SlotObjData();

        List<SlotDataItem> slotList = new List<SlotDataItem>(NetInfoMgr.instance.GameData.slot_data_list);

        List<SlotDataItem> newList = slotList.Where(item => item.type != SlotObjType.Thanks.ToString()).ToList();

        SlotDataItem randomOne = newList[Random.Range(0, newList.Count)];

        slotObjData.SlotObjType = (SlotObjType)Enum.Parse(typeof(SlotObjType), randomOne.type);
        slotObjData.RewardNum = randomOne.reward_num;

        return slotObjData;
    }

    /// <summary>
    /// 获取multi系数
    /// </summary>
    /// <returns></returns>
    private static double GetMulti(RewardType type, double cumulative, MultiGroup[] multiGroup)
    {
        foreach (MultiGroup item in multiGroup)
        {
            if (item.max > cumulative)
            {
                if (type == RewardType.Cash)
                {
                    float A = (float)ParseDouble(NetInfoMgr.instance.InitData.cash_random[0]);
                    float B = (float)ParseDouble(NetInfoMgr.instance.InitData.cash_random[1]);
                    float random = UnityEngine.Random.Range(A, B);
                    return item.multi * (1 + random);
                }
                else
                {
                    return item.multi;
                }
            }
        }

        return 1;
    }
    private static double ParseDouble(string s)
    {
        if (string.IsNullOrEmpty(s))
            return 0;
        double result;
        if (double.TryParse(s, out result))
            return result;
        // 尝试将逗号替换为点后解析
        s = s.Replace(",", ".");
        if (double.TryParse(s, out result))
            return result;
        // 如果上一步失败，尝试将点替换为逗号后解析
        s = s.Replace(".", ",");
        return double.TryParse(s, out result) ? result : 0;
    }


    // 获取现金系数 不随机
    private static double GetMultiWithOutRandom(double cumulative, MultiGroup[] multiGroup)
    {
        foreach (MultiGroup item in multiGroup)
        {
            if (item.max > cumulative)
            {
                return item.multi;
            }
        }

        return 1;
    }


    // 获取权重系数
    private static double GetWeightMulti(double cumulative, MultiGroup[] multiGroup)
    {
        foreach (MultiGroup item in multiGroup)
        {
            if (item.max > cumulative)
            {
                return item.weight_multi;
            }
        }

        return 1;
    }


    // 获取现金权重系数
    public static double GetCashWeightMulti()
    {
        return GetWeightMulti(SaveDataManager.GetDouble(CConfig.sv_CumulativeCash),
            NetInfoMgr.instance.InitData.cash_group_real);
    }

    public static double GetGoldMulti()
    {
        return GetMulti(RewardType.Gold, SaveDataManager.GetDouble(CConfig.sv_CumulativeGoldCoin),
            NetInfoMgr.instance.InitData.gold_group);
    }

    public static double GetCashMulti()
    {
        return GetMulti(RewardType.Cash, SaveDataManager.GetDouble(CConfig.sv_CumulativeCash),
            NetInfoMgr.instance.InitData.cash_group_real);
    }

    public static double GetCashMultiWithOutRandom()
    {
        return GetMultiWithOutRandom(SaveDataManager.GetDouble(CConfig.sv_CumulativeCash),
            NetInfoMgr.instance.InitData.cash_group_real);
    }

    public static double GetAmazonMulti()
    {
        return GetMulti(RewardType.Amazon, SaveDataManager.GetDouble(CConfig.sv_CumulativeAmazon),
            NetInfoMgr.instance.InitData.amazon_group);
    }

    public static List<T> ListClone<T>(object List)
    {
        using (Stream objectStream = new MemoryStream())
        {
            IFormatter formatter = new BinaryFormatter();
            formatter.Serialize(objectStream, List);
            objectStream.Seek(0, SeekOrigin.Begin);
            return formatter.Deserialize(objectStream) as List<T>;
        }
    }
}


/// <summary>
/// 奖励类型
/// </summary>
public enum RewardType
{
    Gold,
    Cash,
    Amazon
}

public class SlotObjData
{
    public SlotObjType SlotObjType;
    public double RewardNum;
}

public class ScratchObjData
{
    public ScratchObjType ScratchObjType;
    public double RewardNum;
}

public class LottoObjData
{
    public LottoObjType LottoObjType;
    public double RewardNum;
    public int ObjIndex;
}

public class BubbleObjData
{
    public BubbleObjType BubbleObjType;
    public double RewardNum;
}