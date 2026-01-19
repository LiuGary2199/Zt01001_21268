using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BallLevelUpPanel : BaseUIForms
{
    public Button CloseBtn;

    // 小球升级信息
    public Text BallLevel;
    public Text CurTime;
    public Text NextTime;
    public Button BallLevelUpBtn;
    public Text BallLevelUpCost;

    // 得分升级奖励
    public Text ScoreLevel;
    public Text CurMulti;
    public Text NextMulti;
    public Button ScoreLevelUpBtn;
    public Text ScoreLevelUpCost;


    // Start is called before the first frame update
    void Start()
    {
        CloseBtn.onClick.AddListener(() =>
        {
            CloseUIForm(GetType().Name);
        });

        BallLevelUpBtn.onClick.AddListener(() => {
            int level = GameDataManager.GetInstance().GetBallLevel();
            int cost = GameDataManager.GetInstance().GetLevelUpCost(level);
            if (GameDataManager.GetInstance().GetGold() < cost)
            {
                ToastManager.GetInstance().ShowToast("Gold is not enough");
                BallLevelUpBtn.interactable = false;
            }
            else
            {
                GameDataManager.GetInstance().AddBallLevel();
                RefreshBallLevelInfo();
                RefreshBtn();
            }
        });

        ScoreLevelUpBtn.onClick.AddListener(() => {
            int level = GameDataManager.GetInstance().GetSoreLevel();
            int cost = GameDataManager.GetInstance().GetLevelUpCost(level);
            if (GameDataManager.GetInstance().GetGold() < cost)
            {
                ToastManager.GetInstance().ShowToast("Gold is not enough");
                ScoreLevelUpBtn.interactable = false;
            }
            else
            {
                GameDataManager.GetInstance().AddScoreLevel();
                RefreshScoreLevelInfo();
                RefreshBtn();
            }
        });
    }

    public override void Display()
    {
        base.Display();

        RefreshBallLevelInfo();
        RefreshScoreLevelInfo();
        RefreshBtn();
    }

    private void RefreshBallLevelInfo()
    {
        int level = GameDataManager.GetInstance().GetBallLevel();
        BallLevel.text = "Level" + (level + 1);
        CurTime.text = GameDataManager.GetInstance().GetBallRecoverTime() + "s";
        NextTime.text = GameDataManager.GetInstance().GetNextBallRecoverTime() + "s";
    }

    private void RefreshScoreLevelInfo()
    {
        int level = GameDataManager.GetInstance().GetSoreLevel();
        ScoreLevel.text = "Level " + (level + 1);
        CurMulti.text = GameDataManager.GetInstance().GetScoreMulti() * 100 + "%";
        NextMulti.text = GameDataManager.GetInstance().GetNextScoreMulti() * 100 + "%";
    }

    private void RefreshBtn()
    {
        int ballLevel = GameDataManager.GetInstance().GetBallLevel();
        int ballCost = GameDataManager.GetInstance().GetLevelUpCost(ballLevel);
        BallLevelUpCost.text = ballCost.ToString();
        BallLevelUpBtn.interactable = GameDataManager.GetInstance().GetGold() >= ballCost;

        int scoreLevel = GameDataManager.GetInstance().GetSoreLevel();
        int scoreCost = GameDataManager.GetInstance().GetLevelUpCost(scoreLevel);
        ScoreLevelUpCost.text = scoreCost.ToString();
        ScoreLevelUpBtn.interactable = GameDataManager.GetInstance().GetGold() >= scoreCost;
    }
}
