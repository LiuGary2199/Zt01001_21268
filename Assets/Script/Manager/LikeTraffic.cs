using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using UnityEngine;

public class LikeTraffic : MonoBehaviour
{
    
    public static LikeTraffic instance;
[UnityEngine.Serialization.FormerlySerializedAs("gameCanvas")]    public GameObject  PuffEaster;
[UnityEngine.Serialization.FormerlySerializedAs("Plinko")]    public GameObject Thread;
[UnityEngine.Serialization.FormerlySerializedAs("PlinkoApple")]    public GameObject ThreadAlong;
[UnityEngine.Serialization.FormerlySerializedAs("isTest")]
    public bool WePain;

    [Space(20)]
    [Header("用定义变量的方式来加载资源 代替Resources.Load")]
[UnityEngine.Serialization.FormerlySerializedAs("backlight_coin_drop")]    public GameObject Workforce_Holy_Fair;
[UnityEngine.Serialization.FormerlySerializedAs("Unlit_BottomLight")]    public Material Learn_MatureRoyal;
[UnityEngine.Serialization.FormerlySerializedAs("UI_Z_Choujiang")]    public Sprite UI_Z_Signature;
[UnityEngine.Serialization.FormerlySerializedAs("UI_Z_POP")]    public Sprite UI_Z_POP;
[UnityEngine.Serialization.FormerlySerializedAs("RewardImage")]    public GameObject EnrichLocal;

    private void Awake()
    {
        instance = this;

         // 模拟俄语环境
        // CultureInfo russianCulture = new CultureInfo("ru-RU");
        // Thread.CurrentThread.CurrentCulture = russianCulture;
    }

    // Start is called before the first frame update
    void Start()
    {
        Application.targetFrameRate = 60;
        SuiteDon.UseCustomer().SizeSuiteDon();
    }

    public void PuffSize()
    {
        ComeSquatHunger.UseCustomer().UrgeSquat("1001");
        
        bool isNewPlayer = !PlayerPrefs.HasKey(CFeeble.By_IsMudLocust + "Bool") || CardYarnTraffic.UseTame(CFeeble.By_IsMudLocust);
        PhylumSizeTraffic.Instance.SizePhylumYarn(isNewPlayer);
        if (isNewPlayer)
        {
            // 新用户
            CardYarnTraffic.YewTame(CFeeble.By_IsMudLocust, false);
        }

        SuiteDon.UseCustomer().HissOx(SuiteSill.UIMusic.sound_bgm);
        FactYarnTraffic.UseCustomer().SizeFactYarn();
        
        UITraffic.UseCustomer().LaneUIMovie(nameof(FactIndus));

        Thread.SetActive(!EndingMine.SoAlong());
        ThreadAlong.SetActive(EndingMine.SoAlong());
        // Plinko.SetActive(true);
        PuffEaster.gameObject.SetActive(true);

        ThreadTraffic.Instance.LieuReply.GetComponent<BardTraffic>().SizeBardTraffic(ThreadTraffic.Instance.LieuReply.GetComponent<BardTraffic>().Packer, ThreadTraffic.Instance.LieuReply.transform, 20, "Rewardtext");
        ThreadTraffic.Instance.FX_WhomReply.GetComponent<BardTraffic>().SizeBardTraffic(ThreadTraffic.Instance.FX_WhomReply.GetComponent<BardTraffic>().Packer, ThreadTraffic.Instance.FX_WhomReply.transform, 20, "FX_Stun");
        ThreadTraffic.Instance.FX_VFX_Buff_Tint.GetComponent<BardTraffic>().SizeBardTraffic(ThreadTraffic.Instance.FX_VFX_Buff_Tint.GetComponent<BardTraffic>().Packer, ThreadTraffic.Instance.FX_VFX_Buff_Tint.transform, 20, "FX_VFX_Buff_Cast");
        ThreadTraffic.Instance.FX_CongenialSmearBarb.GetComponent<BardTraffic>().SizeBardTraffic(ThreadTraffic.Instance.FX_CongenialSmearBarb.GetComponent<BardTraffic>().Packer, ThreadTraffic.Instance.FX_CongenialSmearBarb.transform, 20, "FX_ExplosionRoundFire");
        ThreadTraffic.Instance.FX_Sty_Relic.GetComponent<BardTraffic>().SizeBardTraffic(ThreadTraffic.Instance.FX_Sty_Relic.GetComponent<BardTraffic>().Packer, ThreadTraffic.Instance.FX_Sty_Relic.transform, 20, "FX_Hit_light");
        ThreadTraffic.Instance.FX_SellReply.GetComponent<BardTraffic>().SizeBardTraffic(ThreadTraffic.Instance.FX_SellReply.GetComponent<BardTraffic>().Packer, ThreadTraffic.Instance.FX_SellReply.transform, 20, "FX_SlotGroup");

    }

}
