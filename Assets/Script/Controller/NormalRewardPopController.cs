// Project: Plinko
// FileName: NormalRewardPopController.cs
// Author: AX
// CreateDate: 20230522
// CreateTime: 16:53
// Description:

using System;
using UnityEngine;
using UnityEngine.UI;

public class NormalRewardPopController : MonoBehaviour
{
    public GameObject goldImg;
    public GameObject cashImg;
    public GameObject amazonImg;

    public Text rewardNumText;

    private RewardType rewardType;
    private double rewardNum;


    public void InitData(RewardType thisType, double num)
    {
        rewardType = thisType;
        rewardNum = num;
        CloseImg();
        ShowImg();
        rewardNumText.text = "+ " + rewardNum;
    }


    private void CloseImg()
    {
        goldImg.gameObject.SetActive(false);
        cashImg.gameObject.SetActive(false);
        amazonImg.gameObject.SetActive(false);
    }

    private void ShowImg()
    {
        switch (rewardType)
        {
            case RewardType.Amazon:
                amazonImg.gameObject.SetActive(true);
                break;
            case RewardType.Cash:
                cashImg.gameObject.SetActive(true);
                break;
            default:
                goldImg.gameObject.SetActive(true);
                break;
        }
    }

    public void ChangeNumAnim(int multi)
    {
        AnimationController.ChangeNumber(rewardNum, rewardNum * multi, 0, rewardNumText, "+", () =>
        {
            rewardNum = rewardNum * multi;
            rewardNumText.text = "+" + NumberUtil.DoubleToStr(rewardNum);
        });
    }


    public void GetNormalWinReward()
    {
        switch (rewardType)
        {
            case RewardType.Amazon:
                GamePanel.Instance.AddAmazonWithNum(amazonImg.transform,rewardNum);
                break;
            case RewardType.Cash:
                GamePanel.Instance.AddCashWithNum(cashImg.transform ,rewardNum);
                break;
            default:
                GamePanel.Instance.AddGoldWithNum(goldImg.transform,rewardNum);
                break;
        }
        
    }


}