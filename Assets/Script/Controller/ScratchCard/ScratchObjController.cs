// Project: Plinko
// FileName: ScratchObjController.cs
// Author: AX
// CreateDate: 20230522
// CreateTime: 10:13
// Description:

using System;
using UnityEngine;
using UnityEngine.UI;

public class ScratchObjController : MonoBehaviour
{
    public static ScratchObjController Instance;

    public GameObject cashImg;
    public GameObject goldImg;
    public GameObject amazonImg;
    public GameObject circleImg;

    public Text mainNumText;
    public Text rewardNumText;

    public int mainNum;
    public double rewardNum;

    public ScratchObjData scratchObjData;

    private void Awake()
    {
        Instance = this;
    }


    private void CloseImg()
    {
        goldImg.gameObject.SetActive(false);
        cashImg.gameObject.SetActive(false);
        amazonImg.gameObject.SetActive(false);
        circleImg.gameObject.SetActive(false);
    }

    private void ShowImg()
    {
        switch (scratchObjData.ScratchObjType)
        {
            case ScratchObjType.Amazon:
                rewardNum = scratchObjData.RewardNum * GameUtil.GetAmazonMulti();
                rewardNumText.text = "" + rewardNum;
                amazonImg.gameObject.SetActive(true);
                break;
            case ScratchObjType.Cash:
                double cashNum = scratchObjData.RewardNum * GameUtil.GetCashMultiWithOutRandom();
                rewardNum = Math.Round(cashNum, 2);
                rewardNumText.text = "" + rewardNum;
                cashImg.gameObject.SetActive(true);
                break;
            default:
                rewardNum = scratchObjData.RewardNum * GameUtil.GetGoldMulti();
                rewardNumText.text = "" + rewardNum;
                goldImg.gameObject.SetActive(true);
                break;
        }
        scratchObjData.RewardNum = rewardNum;
    }

    public void ShowTarget()
    {
        MusicMgr.GetInstance().PlayEffect(MusicType.UIMusic.sound_scratch_reward);
        circleImg.gameObject.SetActive(true);
        mainNumText.color = new Color(1f, 1f, 0f);
    }

    public void InitData(int num, bool isRewardNumber = false)
    {
        mainNum = num;
        mainNumText.text = num + "";
        mainNumText.color = new Color(1f, 1f, 1f);
        if (isRewardNumber)
        {
            scratchObjData = GameUtil.GetScratchObjData();
        }
        else
        {
            int count = NetInfoMgr.instance.GameData.scratch_data_list.Count;
            ScratchDataItem item = NetInfoMgr.instance.GameData.scratch_data_list[UnityEngine.Random.Range(0, count)];
            scratchObjData = new ScratchObjData();
            scratchObjData.RewardNum = item.reward_num;
            scratchObjData.ScratchObjType = (ScratchObjType)Enum.Parse(typeof(ScratchObjType), item.type);
        }

        if (CommonUtil.IsApple())
        {
            scratchObjData.ScratchObjType = ScratchObjType.Gold;
        }

        CloseImg();
        ShowImg();
    }
}