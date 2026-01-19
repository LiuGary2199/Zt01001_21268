// Project: Plinko
// FileName: BucketController.cs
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

public class BucketController : MonoBehaviour
{
    public GameObject goldObj;
    public GameObject cashObj;
    public GameObject amazonObj;
    public GameObject BG;
    public GameObject RewardImage;

    public GameObject lightOff;
    public Text rewardText;


    public BucketObjType bucketObjType;

    public double rewardNum;

    public GameObject backlight_coin_drop;


    private void Awake()
    {
        rewardNum = 0;
        bucketObjType = BucketObjType.Gold;
    }

    private void Start()
    {
        InitObjData();
        if (SaveDataManager.GetInt(gameObject.name) == 0)
        {
            CloseLight();
        }
        else
        {
            OpenLight();
        }
    }


    private void CloseImg()
    {
        goldObj.gameObject.SetActive(false);
        cashObj.gameObject.SetActive(false);
        amazonObj.gameObject.SetActive(false);
    }

    private void ShowImg()
    {
        switch (bucketObjType)
        {
            case BucketObjType.Cash:
                cashObj.gameObject.SetActive(true);
                break;
            case BucketObjType.Amazon:
                amazonObj.gameObject.SetActive(true);
                break;
            default:
                goldObj.gameObject.SetActive(true);
                break;
        }

        rewardText.text = rewardNum + "";
    }

    private void InitObjData()
    {
        List<BoxDataItem> boxDataList = NetInfoMgr.instance.GameData.BoxDataList;
        Dictionary<BoxDataItem, int> boxWeightDic = new Dictionary<BoxDataItem, int>();
        for (int i = 0; i < boxDataList.Count; i++)
        {
            BoxDataItem data = boxDataList[i];
            boxWeightDic.Add(data, (int)data.weight);
        }

        int index = RandomUtil.GetWeightRandomIndex(boxWeightDic);
        BoxDataItem dataItem = boxDataList[index];

        bucketObjType = CommonUtil.IsApple()
            ? BucketObjType.Gold
            : (BucketObjType)Enum.Parse(typeof(BucketObjType), dataItem.type);

        InitBucketByType(dataItem);
    }

    public void InitCashBucket()
    {
        List<BoxDataItem> boxDataList = NetInfoMgr.instance.GameData.BoxDataList;
        Dictionary<BoxDataItem, int> boxWeightDic = new Dictionary<BoxDataItem, int>();
        for (int i = 0; i < boxDataList.Count; i++)
        {
            BoxDataItem data = boxDataList[i];
            if (data.type == "Cash")
            {
                boxWeightDic.Add(data, (int)data.weight);
            }
        }

        int index = RandomUtil.GetWeightRandomIndex(boxWeightDic);
        BoxDataItem dataItem = boxDataList[index];
        bucketObjType = CommonUtil.IsApple()
            ? BucketObjType.Gold
            : BucketObjType.Cash;
        InitBucketByType(dataItem);
    }

    private void InitBucketByType(BoxDataItem dataItem)
    {
        rewardNum = dataItem.reward_num;
        switch (bucketObjType)
        {
            case BucketObjType.Cash:
                double cashReward = rewardNum * GameUtil.GetCashMultiWithOutRandom();
                rewardNum = Math.Round(cashReward, 2);
                break;
            case BucketObjType.Amazon:
                //Debug.Log("base:" + rewardNum + " ,multi:" + GameUtil.GetAmazonMulti() + ", sum:" + rewardNum * GameUtil.GetAmazonMulti());
                rewardNum = rewardNum * GameUtil.GetAmazonMulti();
                break;
            default:
                //Debug.Log("base:" + rewardNum + " ,multi:" + GameUtil.GetGoldMulti() + ", sum:" + rewardNum * GameUtil.GetGoldMulti());
                rewardNum = rewardNum * GameUtil.GetGoldMulti();
                break;
        }

        CloseImg();
        ChangeImage();
    }


    private void OpenLight()
    {
        BG.GetComponent<Image>().material = MainManager.instance.Unlit_BottomLight;
        if (lightOff.gameObject.activeInHierarchy)
        {
            SaveDataManager.SetInt(gameObject.name, 1);
            lightOff.gameObject.SetActive(false);
            SlotManager.Instance.AddBucketNum();
        }
    }

    public void CloseLight()
    {
        BG.GetComponent<Image>().material = null;
        lightOff.gameObject.SetActive(true);
    }

    public void CloseSaveType()
    {
        SaveDataManager.SetInt(gameObject.name, 0);
    }


    private void OnTriggerEnter2D(Collider2D ballObj)
    {
        GameObject FX_inBox = Instantiate(backlight_coin_drop, gameObject.transform);

        MusicMgr.GetInstance().PlayEffect(MusicType.SceneMusic.sound_enter_box);
        HapticPatterns.PlayPreset(HapticPatterns.PresetType.Selection);
        AddReward();
        InitObjData();

        OpenLight();
        FeverTimeManager.Instance.AddFeverBall();
        GamePanel.Instance.AddGoldenPigNum();
        Destroy(ballObj.gameObject);
    }


    private void AddReward()
    {
        switch (bucketObjType)
        {
            case BucketObjType.Cash:
                AnimationController.RewardNumShow(gameObject, rewardNum, 1);
                GamePanel.Instance.AddCash(rewardNum);
                break;
            case BucketObjType.Amazon:
                AnimationController.RewardNumShow(gameObject, rewardNum, 0);
                GamePanel.Instance.AddAmazon(rewardNum);
                break;
            default:
                AnimationController.RewardNumShow(gameObject, rewardNum, 0);
                GamePanel.Instance.AddGold(rewardNum);
                break;
        }
    }

    public void ChangeImage()
    {
        RewardImage.transform.DOScale(0, 0.1f).SetEase(Ease.InBack).OnComplete(() =>
        {
            ShowImg();
            RewardImage.transform.DOScale(1, 0.1f).SetEase(Ease.OutBack);
        });
    }
}