using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreLevelUpPanel : BaseUIForms
{
    public Text LevelText;
    public Button GetBtn;
    public Button GetMoreBtn;
    public Text RewardText;
    
    private int rewardNum = 30;

    // Start is called before the first frame update
    void Start()
    {
        GetBtn.onClick.AddListener(() => {
            SteelBallManager.Instance.AddOneSteelBall(rewardNum);
            GamePanel.Instance.AddGold(500);
            CloseUIForm(GetType().Name);
        });

        GetMoreBtn.onClick.AddListener(() => {
            ADManager.Instance.playRewardVideo((success) => {
                DOTween.To(() => rewardNum, x => RewardText.text = "+" + x.ToString(), rewardNum * 2, 0.5f).OnComplete(() =>
                {
                    SteelBallManager.Instance.AddOneSteelBall(rewardNum * 2);
                    CloseUIForm(GetType().Name);
                });
            }, "");
        });
    }

    public override void Display()
    {
        base.Display();

        LevelText.text = (GameDataManager.GetInstance().GetLevel() + 1).ToString();
        RewardText.text = "+" + rewardNum;
    }

    public override void Hidding()
    {
        base.Hidding();
        PlinkoManager.Instance.wallManager.RefreshWalls();
        PillarAppleManager.Instance.RefreshPillars();
    }
}
