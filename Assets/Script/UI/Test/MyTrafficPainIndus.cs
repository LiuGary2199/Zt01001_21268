using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MyTrafficPainIndus : DietUIMovie
{
[UnityEngine.Serialization.FormerlySerializedAs("LastPlayTimeCounterText")]    public Text LastHissRaceFlickerLieu;
[UnityEngine.Serialization.FormerlySerializedAs("Counter101Text")]    public Text Flicker101Lieu;
[UnityEngine.Serialization.FormerlySerializedAs("Counter102Text")]    public Text Flicker102Lieu;
[UnityEngine.Serialization.FormerlySerializedAs("Counter103Text")]    public Text Flicker103Lieu;
[UnityEngine.Serialization.FormerlySerializedAs("TrialNumText")]    public Text AsianCryLieu;
[UnityEngine.Serialization.FormerlySerializedAs("PlayRewardedAdButton")]    public Button HissTheorizeMyRegime;
[UnityEngine.Serialization.FormerlySerializedAs("PlayInterstitialAdButton")]    public Button HissRhythmicallyMyRegime;
[UnityEngine.Serialization.FormerlySerializedAs("NoThanksButton")]    public Button NoAwhileRegime;
[UnityEngine.Serialization.FormerlySerializedAs("TrialNumButton")]    public Button AsianCryRegime;
[UnityEngine.Serialization.FormerlySerializedAs("CloseButton")]    public Button TodayRegime;
[UnityEngine.Serialization.FormerlySerializedAs("TimeInterstitialText")]    public Text RaceRhythmicallyLieu;
[UnityEngine.Serialization.FormerlySerializedAs("PauseTimeInterstitialButton")]    public Button GlideRaceRhythmicallyRegime;
[UnityEngine.Serialization.FormerlySerializedAs("ResumeTimeInterstitialButton")]    public Button ExemptRaceRhythmicallyRegime;

    private void Start()
    {
        InvokeRepeating(nameof(LaneFlickerLieu), 0, 0.5f);

        TodayRegime.onClick.AddListener(() => {
            TodayUIArch(GetType().Name);
        });

        HissTheorizeMyRegime.onClick.AddListener(() => {
            ADTraffic.Customer.WrenEnrichTwist((success) => { }, "10");
        });

        HissRhythmicallyMyRegime.onClick.AddListener(() => {
            ADTraffic.Customer.WrenRhythmicallyMy(1);
        });

        NoAwhileRegime.onClick.AddListener(() => {
            ADTraffic.Customer.SoAwhileSitHobby();
        });

        AsianCryRegime.onClick.AddListener(() => {
            ADTraffic.Customer.SocialAsianCry(CardYarnTraffic.UseBow(CFeeble.By_So_Rural_Due) + 1);
            AsianCryLieu.text = CardYarnTraffic.UseBow(CFeeble.By_So_Rural_Due).ToString();
        });

        GlideRaceRhythmicallyRegime.onClick.AddListener(() => {
            ADTraffic.Customer.GlideRaceRhythmically();
            LaneGlideRaceRhythmically();
        });

        ExemptRaceRhythmicallyRegime.onClick.AddListener(() => {
            ADTraffic.Customer.ExemptRaceRhythmically();
            LaneGlideRaceRhythmically();
        });

    }

    public override void Display()
    {
        base.Display();
        AsianCryLieu.text = CardYarnTraffic.UseBow(CFeeble.By_So_Rural_Due).ToString();
        LaneGlideRaceRhythmically();
    }

    private void LaneFlickerLieu()
    {
        LastHissRaceFlickerLieu.text = ADTraffic.Customer.OnlyHissRaceFlicker.ToString();
        Flicker101Lieu.text = ADTraffic.Customer.Gosling101.ToString();
        Flicker102Lieu.text = ADTraffic.Customer.Gosling102.ToString();
        Flicker103Lieu.text = ADTraffic.Customer.Gosling103.ToString();
    }

    private void LaneGlideRaceRhythmically()
    {
        RaceRhythmicallyLieu.text = ADTraffic.Customer.ModelRaceRhythmically ? "已暂停" : "未暂停";
    }
}
