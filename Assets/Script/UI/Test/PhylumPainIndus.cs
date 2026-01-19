using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PhylumPainIndus : DietUIMovie
{
[UnityEngine.Serialization.FormerlySerializedAs("CloseButton")]    public Button TodayRegime;
[UnityEngine.Serialization.FormerlySerializedAs("AdjustAdidText")]    public Text PhylumFormLieu;
[UnityEngine.Serialization.FormerlySerializedAs("ServerIdText")]    public Text KernelHeLieu;
[UnityEngine.Serialization.FormerlySerializedAs("ActCounterText")]    public Text SeaFlickerLieu;
[UnityEngine.Serialization.FormerlySerializedAs("AdjustTypeText")]    public Text PhylumSillLieu;
[UnityEngine.Serialization.FormerlySerializedAs("ResetActCountButton")]    public Button UncleSeaHobbyRegime;
[UnityEngine.Serialization.FormerlySerializedAs("AddActCountButton")]    public Button SitSeaHobbyRegime;

    // Start is called before the first frame update
    void Start()
    {
        TodayRegime.onClick.AddListener(() => {
            TodayUIArch(GetType().Name);
        });

        UncleSeaHobbyRegime.onClick.AddListener(() => {
            PhylumSizeTraffic.Instance.UncleSeaHobby();
        });

        SitSeaHobbyRegime.onClick.AddListener(() => {
            PhylumSizeTraffic.Instance.SitSeaHobby("test");
        });
    }

    private void LaneFlickerLieu()
    {
        PhylumFormLieu.text = PhylumSizeTraffic.Instance.UsePhylumForm();
        KernelHeLieu.text = CardYarnTraffic.UseMakeup(CFeeble.By_BrawlKernelHe);
        SeaFlickerLieu.text = PhylumSizeTraffic.Instance._ItalianHobby.ToString();
        PhylumSillLieu.text = CardYarnTraffic.UseMakeup("sv_ADJustInitType");
    }

    public override void Display()
    {
        base.Display();
        InvokeRepeating(nameof(LaneFlickerLieu), 0, 0.5f);
    }

    public override void Hidding()
    {
        base.Hidding();
        CancelInvoke(nameof(LaneFlickerLieu));
    }
}
