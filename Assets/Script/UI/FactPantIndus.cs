using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FactPantIndus : DietUIMovie
{
[UnityEngine.Serialization.FormerlySerializedAs("CloseButton")]    public Button TodayRegime;

    // Start is called before the first frame update
    void Start()
    {
        TodayRegime.onClick.AddListener(() =>
        {
            TodayUIArch(GetType().Name);
        });
    }

    public override void Display()
    {
        base.Display();
        FriendAlongTraffic.Instance.UncleWheel();
    }

    public override void Hidding()
    {
        base.Hidding();
        FriendAlongTraffic.Instance.OptimalPortion();
    }
}
