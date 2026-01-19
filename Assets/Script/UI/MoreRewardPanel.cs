// Project: Plinko
// FileName: MoreRewardPanel.cs
// Author: AX
// CreateDate: 20230510
// CreateTime: 10:00
// Description:

using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class MoreRewardPanel : BaseUIForms
{
    public Button closeBtn;
    public Button getRewardBtn;
    public Button getRewardBtn_Gold;
    public Text getRewardBtn_Gold_Text;

    public GameObject adImg;
    public GameObject goldImg;

    public GameObject getBtnText;

    public Text ballNum;

    private string eventType;


    private void Start()
    {
        closeBtn.onClick.AddListener(() =>
        {
            eventType = "0";
            ADManager.Instance.NoThanksAddCount();
            CloseThisPanel();
            if (CommonUtil.IsApple())
            {
                // 如果没有小球，则弹出游戏失败弹窗
                UIManager.GetInstance().ShowUIForms(nameof(GameOverPanel));
            }
        });

        getRewardBtn.onClick.AddListener(() =>
        {
            if (SaveDataManager.GetString(CConfig.sv_first_add_ball) == "new")
            {
                SaveDataManager.SetString(CConfig.sv_first_add_ball, "done");
                GetReward();
            }
            else
            {
                ADManager.Instance.playRewardVideo((success) => { GetReward(); }, "8");
            }

        });

        getRewardBtn_Gold.onClick.AddListener(() =>
        {
            if (GameDataManager.GetInstance().GetGold() < GetBuyBallPrice())
            {
                ToastManager.GetInstance().ShowToast("Gold is not enough");
            }
            else
            {
                GamePanel.Instance.AddGold(-GetBuyBallPrice());
                GetReward();
                SaveDataManager.SetInt("BuyBallCount", SaveDataManager.GetInt("BuyBallCount") + 1);
            }
            SaveDataManager.SetString(CConfig.sv_first_add_ball, "done");
        });


        ballNum.text = "" + NetInfoMgr.instance.GameData.ball_limit;
    }


    public override void Display()
    {
        base.Display();

        goldImg.gameObject.SetActive(false);
        if (SaveDataManager.GetString(CConfig.sv_first_add_ball) == "new")
        {
            adImg.gameObject.SetActive(false);
            closeBtn.gameObject.SetActive(false);
            getBtnText.transform.localPosition = new Vector3(0f, 0f, 0f);
            getRewardBtn_Gold.gameObject.SetActive(false);
        }
        else
        {
            getRewardBtn_Gold.gameObject.SetActive(true);
            getRewardBtn_Gold_Text.text = GetBuyBallPrice().ToString();
            getBtnText.transform.localPosition = new Vector3(37f, 0f, 0f);
            adImg.gameObject.SetActive(true);
            closeBtn.gameObject.SetActive(true);
            closeBtn.GetComponent<CanvasGroup>().alpha = 0f;
            closeBtn.enabled = false;

            DOTween.To(x => closeBtn.GetComponent<CanvasGroup>().alpha = x, 0, 1, 0.3f).SetDelay(2f)
                .OnComplete(() => { closeBtn.enabled = true; });
        }
    }

    int GetBuyBallPrice()
    {
        int buyBallCount = SaveDataManager.GetInt("BuyBallCount");
        if (buyBallCount == 0)
            return 3000;
        else if (buyBallCount == 1)
            return 6000;
        else if (buyBallCount == 2)
            return 9000;
        else if (buyBallCount == 3)
            return 12000;
        return 15000;
    }

    private void GetReward()
    {
        eventType = "1";
        SteelBallManager.Instance.AddSteelBall();
        CloseThisPanel();
    }


    private void CloseThisPanel()
    {
        PostEventScript.GetInstance().SendEvent("1015", eventType);
        CloseUIForm(GetType().Name);
        if (!CommonUtil.IsApple())
        {
            PlinkoManager.Instance.ReStartGame();
        }
        else
        {
            PlinkoManager.Instance.ToNorthVoteApple();
        }
        if (SlotManager.Instance != null)
        {
            SlotManager.Instance.inLittleGame = false;
        }

    }
}