using Lofelt.NiceVibrations;
using UnityEngine;
using UnityEngine.UI;

public class MudOverseeIndus : DietUIMovie
{
[UnityEngine.Serialization.FormerlySerializedAs("musicBtn")]    public Button DairyPen;
[UnityEngine.Serialization.FormerlySerializedAs("soundBtn")]    public Button ExtolPen;
[UnityEngine.Serialization.FormerlySerializedAs("vibrationBtn")]    public Button DeformityPen;
[UnityEngine.Serialization.FormerlySerializedAs("closeBtn")]
    public Button AdoptPen;
[UnityEngine.Serialization.FormerlySerializedAs("musicOn")]
    public GameObject DairySo;
[UnityEngine.Serialization.FormerlySerializedAs("musicOff")]    public GameObject DairyTar;
[UnityEngine.Serialization.FormerlySerializedAs("soundOn")]    public GameObject ExtolSo;
[UnityEngine.Serialization.FormerlySerializedAs("soundOff")]    public GameObject ExtolTar;
[UnityEngine.Serialization.FormerlySerializedAs("vibrationOn")]    public GameObject DeformitySo;
[UnityEngine.Serialization.FormerlySerializedAs("vibrationOff")]    public GameObject DeformityTar;

    private string DeformityTan;

    protected override void Awake()
    {
        base.Awake();
        DeformityTan = "sv_vibrationType";
        if (!PlayerPrefs.HasKey(DeformityTan))
        {
            CardYarnTraffic.YewBow(DeformityTan, 1);
        }
    }

    public override void Display()
    {
        base.Display();
        DairySo.gameObject.SetActive(SuiteDon.UseCustomer().OxSuiteForbid);
        DairyTar.gameObject.SetActive(!SuiteDon.UseCustomer().OxSuiteForbid);

        ExtolSo.gameObject.SetActive(SuiteDon.UseCustomer().RatifySuiteForbid);
        ExtolTar.gameObject.SetActive(!SuiteDon.UseCustomer().RatifySuiteForbid);

        DeformitySo.gameObject.SetActive(CardYarnTraffic.UseBow(DeformityTan) == 1);
        DeformityTar.gameObject.SetActive(CardYarnTraffic.UseBow(DeformityTan) != 1);
    }

    // Start is called before the first frame update
    void Start()
    {
        AdoptPen.onClick.AddListener(() =>
        {
            TodayUIArch(GetType().Name);
            ThreadTraffic.Instance.IDWouldFact();
        });

        DairyPen.onClick.AddListener(() =>
        {
            SuiteDon.UseCustomer().OxSuiteForbid = !SuiteDon.UseCustomer().OxSuiteForbid;
            DairySo.gameObject.SetActive(SuiteDon.UseCustomer().OxSuiteForbid);
            DairyTar.gameObject.SetActive(!SuiteDon.UseCustomer().OxSuiteForbid);
        });
        ExtolPen.onClick.AddListener(() =>
        {
            SuiteDon.UseCustomer().RatifySuiteForbid = !SuiteDon.UseCustomer().RatifySuiteForbid;
            ExtolSo.gameObject.SetActive(SuiteDon.UseCustomer().RatifySuiteForbid);
            ExtolTar.gameObject.SetActive(!SuiteDon.UseCustomer().RatifySuiteForbid);
        });

        DeformityPen.onClick.AddListener(() =>
        {
            int vibrationType = CardYarnTraffic.UseBow(DeformityTan) * -1;
            DeformitySo.gameObject.SetActive((vibrationType == 1));
            DeformityTar.gameObject.SetActive((vibrationType != 1));
            CardYarnTraffic.YewBow(DeformityTan, vibrationType);
            HapticController.hapticsEnabled = (vibrationType == 1);
        });
    }
}