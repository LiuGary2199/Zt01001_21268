using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GreetWheelOxIndus : DietUIMovie
{
[UnityEngine.Serialization.FormerlySerializedAs("LevelText")]    public Text WheelLieu;
[UnityEngine.Serialization.FormerlySerializedAs("GetBtn")]    public Button GetPen;
[UnityEngine.Serialization.FormerlySerializedAs("GetMoreBtn")]    public Button UsePagePen;
[UnityEngine.Serialization.FormerlySerializedAs("RewardText")]    public Text EnrichLieu;
    
    private int MandanCry= 30;

    // Start is called before the first frame update
    void Start()
    {
        GetPen.onClick.AddListener(() => {
            ScoreWallTraffic.Instance.SitKeaScoreWall(MandanCry);
            FactIndus.Instance.SitPrey(500);
            TodayUIArch(GetType().Name);
        });

        UsePagePen.onClick.AddListener(() => {
            ADTraffic.Customer.WrenEnrichTwist((success) => {
                DOTween.To(() => MandanCry, x => EnrichLieu.text = "+" + x.ToString(), MandanCry * 2, 0.5f).OnComplete(() =>
                {
                    ScoreWallTraffic.Instance.SitKeaScoreWall(MandanCry * 2);
                    TodayUIArch(GetType().Name);
                });
            }, "");
        });
    }

    public override void Display()
    {
        base.Display();

        WheelLieu.text = (FactYarnTraffic.UseCustomer().UseWheel() + 1).ToString();
        EnrichLieu.text = "+" + MandanCry;
    }

    public override void Hidding()
    {
        base.Hidding();
        ThreadTraffic.Instance.HireTraffic.OptimalNaked();
        FriendAlongTraffic.Instance.OptimalPortion();
    }
}
