// Project: Plinko
// FileName: BigWinBonusPanel.cs
// Author: AX
// CreateDate: 20230510
// CreateTime: 16:00
// Description:

using System;
using DG.Tweening;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class BigWinBonusPanel : BaseUIForms
{
    public static BigWinBonusPanel Instance;

    public SkeletonGraphic bigWinBGAnim;
    public SkeletonGraphic bigWinWordAnim;

    public Button getMoreBtn;
    public Button getBtn;

    public GameObject adImg;
    public GameObject getBtnText;

    public GameObject cashImg;

    public Text rewardText;

    public BigWinType bigWinType;

    private double rewardNum;

    private string eventType;

    public GameObject RewardImage;


    public override void Display()
    {
        base.Display();
        InitData();

    }


    private void Start()
    {
        getMoreBtn.onClick.AddListener(() =>
        {
            if (SaveDataManager.GetString(CConfig.sv_first_big_win) == "new")
            {
                SaveDataManager.SetString(CConfig.sv_first_big_win, "done");
                GetReward();
            }
            else
            {
                ADManager.Instance.playRewardVideo((success) =>
                {
                    eventType = "1";
                    GetReward();
                }, SaveDataManager.GetString(CConfig.sv_big_win_ad_id));

            }
        });

        getBtn.onClick.AddListener(() =>
        {
            eventType = "0";
            ADManager.Instance.NoThanksAddCount();
            ClosePanel();
        });
    }

    public void InitData()
    {
        MusicMgr.GetInstance().PlayEffect(MusicType.UIMusic.sound_bigwin2_open);
        rewardNum = SaveDataManager.GetDouble(CConfig.sv_big_win_cash);

        rewardText.text = "" + rewardNum;
        InitAnim();

        if (SaveDataManager.GetString(CConfig.sv_first_big_win) == "new")
        {
            getBtn.gameObject.SetActive(false);
            adImg.gameObject.SetActive(false);
            getBtnText.transform.localPosition = new Vector3(0f, 0f, 0f);
        }
        else
        {
            getBtnText.transform.localPosition = new Vector3(37f, 0f, 0f);
            adImg.gameObject.SetActive(true);
            getBtn.gameObject.SetActive(true);
            getBtn.GetComponent<CanvasGroup>().alpha = 0f;
            getBtn.enabled = false;

            DOTween.To(x => getBtn.GetComponent<CanvasGroup>().alpha = x, 0, 1, 0.3f).SetDelay(2f).OnComplete(() =>
            {
                getBtn.enabled = true;
            });

        }

    }


    private void InitAnim()
    {
        switch (bigWinType)
        {
            case BigWinType.BigWin:

                bigWinBGAnim.AnimationState.SetAnimation(0, "BigWin", false);
                bigWinBGAnim.AnimationState.AddAnimation(0, "BigWinX", true, 0f);
                bigWinWordAnim.AnimationState.SetAnimation(0, "Big", false);
                bigWinWordAnim.AnimationState.AddAnimation(0, "Big2", true, 0f);

                break;
            case BigWinType.HugeWin:
                bigWinBGAnim.AnimationState.SetAnimation(0, "HugeWin", false);
                bigWinBGAnim.AnimationState.AddAnimation(0, "HugeWinX", true, 0f);
                bigWinWordAnim.AnimationState.SetAnimation(0, "Huge", false);
                bigWinWordAnim.AnimationState.AddAnimation(0, "Huge2", true, 0f);
                break;
            default:
                bigWinBGAnim.AnimationState.SetAnimation(0, "MegaWin", false);
                bigWinBGAnim.AnimationState.AddAnimation(0, "MegaWinX", true, 0f);
                bigWinWordAnim.AnimationState.SetAnimation(0, "Mega", false);
                bigWinWordAnim.AnimationState.AddAnimation(0, "Mega2", true, 0f);
                break;
        }
    }


    private void GetReward()
    {
        eventType = "1";

        GamePanel.Instance.AddCashWithNum(cashImg.transform, rewardNum);

        AnimationController.CollectAni(GamePanel.Instance.cashImage.transform.position,
            RewardImage, new Vector3(0, 0, 0), GamePanel.Instance.transform,
            () => { });
        ClosePanel();
    }

    private void ClosePanel()
    {

        if (SaveDataManager.GetString(CConfig.sv_start_little_game) == "new")
        {
            SaveDataManager.SetString(CConfig.sv_start_little_game, "done");
        }

        MessageCenterLogic.GetInstance().Send(CConfig.msg_show_cash_mask);

        PostEventScript.GetInstance().SendEvent(SaveDataManager.GetString(CConfig.sv_big_win_type), eventType, rewardNum.ToString());
        CloseUIForm(GetType().Name);
        PlinkoManager.Instance.ReStartGame();
    }
}