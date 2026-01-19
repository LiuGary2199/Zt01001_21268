// Project: Plinko
// FileName: NewMoreRewardPanel.cs
// Author: AX
// CreateDate: 20230510
// CreateTime: 10:00
// Description:

using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class NewMoreRewardPanel : BaseUIForms
{
    public Button closeBtn;
    public Button getRewardBtn;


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
            if (CommonUtil.IsApple())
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
                //if (GameDataManager.GetInstance().GetGold() < 1000)
                //{
                //    CloseThisPanel();
                //    UIManger.GetInstance().ShowUIForms(nameof(GameOverPanel));
                //}
                //else
                //{
                //    GamePanel.Instance.AddGold(-1000);
                //    GetReward();
                //}
                //SaveDataManager.SetString(CConfig.sv_first_add_ball, "done");

            }
            else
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
            }
        });

        ballNum.text = "" + NetInfoMgr.instance.GameData.ball_limit;
    }


    public override void Display()
    {
        base.Display();

        if (CommonUtil.IsApple())
        {
            adImg.gameObject.SetActive(false);
            goldImg.gameObject.SetActive(true);
            getBtnText.transform.localPosition = new Vector3(37f, 0f, 0f);
            closeBtn.gameObject.SetActive(true);
        }
        else
        {
            goldImg.gameObject.SetActive(false);
            if (SaveDataManager.GetString(CConfig.sv_first_add_ball) == "new")
            {
                adImg.gameObject.SetActive(false);
                closeBtn.gameObject.SetActive(false);
                getBtnText.transform.localPosition = new Vector3(0f, 0f, 0f);
            }
            else
            {
                getBtnText.transform.localPosition = new Vector3(37f, 0f, 0f);
                adImg.gameObject.SetActive(true);
                closeBtn.gameObject.SetActive(true);
                closeBtn.GetComponent<CanvasGroup>().alpha = 0f;
                closeBtn.enabled = false;

                DOTween.To(x => closeBtn.GetComponent<CanvasGroup>().alpha = x, 0, 1, 0.3f).SetDelay(2f)
                    .OnComplete(() => { closeBtn.enabled = true; });
            }
        }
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