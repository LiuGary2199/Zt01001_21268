using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WallWheelOxIndus : DietUIMovie
{
[UnityEngine.Serialization.FormerlySerializedAs("CloseBtn")]    public Button TodayPen;
[UnityEngine.Serialization.FormerlySerializedAs("BallLevel")]
    // С��������Ϣ
    public Text WallWheel;
[UnityEngine.Serialization.FormerlySerializedAs("CurTime")]    public Text FurRace;
[UnityEngine.Serialization.FormerlySerializedAs("NextTime")]    public Text BathRace;
[UnityEngine.Serialization.FormerlySerializedAs("BallLevelUpBtn")]    public Button WallWheelUpPen;
[UnityEngine.Serialization.FormerlySerializedAs("BallLevelUpCost")]    public Text WallWheelOxLord;
[UnityEngine.Serialization.FormerlySerializedAs("ScoreLevel")]
    // �÷���������
    public Text GreetWheel;
[UnityEngine.Serialization.FormerlySerializedAs("CurMulti")]    public Text FurHilly;
[UnityEngine.Serialization.FormerlySerializedAs("NextMulti")]    public Text BathHilly;
[UnityEngine.Serialization.FormerlySerializedAs("ScoreLevelUpBtn")]    public Button GreetWheelOxPen;
[UnityEngine.Serialization.FormerlySerializedAs("ScoreLevelUpCost")]    public Text GreetWheelOxLord;


    // Start is called before the first frame update
    void Start()
    {
        TodayPen.onClick.AddListener(() =>
        {
            TodayUIArch(GetType().Name);
        });

        WallWheelUpPen.onClick.AddListener(() => {
            int level = FactYarnTraffic.UseCustomer().UseWallWheel();
            int cost = FactYarnTraffic.UseCustomer().UseWheelOxLord(level);
            if (FactYarnTraffic.UseCustomer().UsePrey() < cost)
            {
                OasisTraffic.UseCustomer().LaneOasis("Gold is not enough");
                WallWheelUpPen.interactable = false;
            }
            else
            {
                FactYarnTraffic.UseCustomer().SitWallWheel();
                OptimalWallWheelFlow();
                OptimalPen();
            }
        });

        GreetWheelOxPen.onClick.AddListener(() => {
            int level = FactYarnTraffic.UseCustomer().UseVoleWheel();
            int cost = FactYarnTraffic.UseCustomer().UseWheelOxLord(level);
            if (FactYarnTraffic.UseCustomer().UsePrey() < cost)
            {
                OasisTraffic.UseCustomer().LaneOasis("Gold is not enough");
                GreetWheelOxPen.interactable = false;
            }
            else
            {
                FactYarnTraffic.UseCustomer().SitGreetWheel();
                OptimalGreetWheelFlow();
                OptimalPen();
            }
        });
    }

    public override void Display()
    {
        base.Display();

        OptimalWallWheelFlow();
        OptimalGreetWheelFlow();
        OptimalPen();
    }

    private void OptimalWallWheelFlow()
    {
        int level = FactYarnTraffic.UseCustomer().UseWallWheel();
        WallWheel.text = "Level" + (level + 1);
        FurRace.text = FactYarnTraffic.UseCustomer().UseWallTragedyRace() + "s";
        BathRace.text = FactYarnTraffic.UseCustomer().UseBathWallTragedyRace() + "s";
    }

    private void OptimalGreetWheelFlow()
    {
        int level = FactYarnTraffic.UseCustomer().UseVoleWheel();
        GreetWheel.text = "Level " + (level + 1);
        FurHilly.text = FactYarnTraffic.UseCustomer().UseGreetHilly() * 100 + "%";
        BathHilly.text = FactYarnTraffic.UseCustomer().UseBathGreetHilly() * 100 + "%";
    }

    private void OptimalPen()
    {
        int ballLevel = FactYarnTraffic.UseCustomer().UseWallWheel();
        int ballCost = FactYarnTraffic.UseCustomer().UseWheelOxLord(ballLevel);
        WallWheelOxLord.text = ballCost.ToString();
        WallWheelUpPen.interactable = FactYarnTraffic.UseCustomer().UsePrey() >= ballCost;

        int scoreLevel = FactYarnTraffic.UseCustomer().UseVoleWheel();
        int scoreCost = FactYarnTraffic.UseCustomer().UseWheelOxLord(scoreLevel);
        GreetWheelOxLord.text = scoreCost.ToString();
        GreetWheelOxPen.interactable = FactYarnTraffic.UseCustomer().UsePrey() >= scoreCost;
    }
}
