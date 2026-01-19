using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using UnityEngine;

public class MainManager : MonoBehaviour
{
    
    public static MainManager instance;
    public GameObject  gameCanvas;
    public GameObject Plinko;
    public GameObject PlinkoApple;

    public bool isTest;

    [Space(20)]
    [Header("用定义变量的方式来加载资源 代替Resources.Load")]
    public GameObject backlight_coin_drop;
    public Material Unlit_BottomLight;
    public Sprite UI_Z_Choujiang;
    public Sprite UI_Z_POP;
    public GameObject RewardImage;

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
        MusicMgr.GetInstance().InitMusicMgr();
    }

    public void gameInit()
    {
        PostEventScript.GetInstance().SendEvent("1001");
        
        bool isNewPlayer = !PlayerPrefs.HasKey(CConfig.sv_IsNewPlayer + "Bool") || SaveDataManager.GetBool(CConfig.sv_IsNewPlayer);
        AdjustInitManager.Instance.InitAdjustData(isNewPlayer);
        if (isNewPlayer)
        {
            // 新用户
            SaveDataManager.SetBool(CConfig.sv_IsNewPlayer, false);
        }

        MusicMgr.GetInstance().PlayBg(MusicType.UIMusic.sound_bgm);
        GameDataManager.GetInstance().InitGameData();
        
        UIManager.GetInstance().ShowUIForms(nameof(GamePanel));

        Plinko.SetActive(!CommonUtil.IsApple());
        PlinkoApple.SetActive(CommonUtil.IsApple());
        // Plinko.SetActive(true);
        gameCanvas.gameObject.SetActive(true);

        PlinkoManager.Instance.TextGroup.GetComponent<PoolManager>().InitPoolManager(PlinkoManager.Instance.TextGroup.GetComponent<PoolManager>().prefab, PlinkoManager.Instance.TextGroup.transform, 20, "Rewardtext");
        PlinkoManager.Instance.FX_StunGroup.GetComponent<PoolManager>().InitPoolManager(PlinkoManager.Instance.FX_StunGroup.GetComponent<PoolManager>().prefab, PlinkoManager.Instance.FX_StunGroup.transform, 20, "FX_Stun");
        PlinkoManager.Instance.FX_VFX_Buff_Cast.GetComponent<PoolManager>().InitPoolManager(PlinkoManager.Instance.FX_VFX_Buff_Cast.GetComponent<PoolManager>().prefab, PlinkoManager.Instance.FX_VFX_Buff_Cast.transform, 20, "FX_VFX_Buff_Cast");
        PlinkoManager.Instance.FX_ExplosionRoundFire.GetComponent<PoolManager>().InitPoolManager(PlinkoManager.Instance.FX_ExplosionRoundFire.GetComponent<PoolManager>().prefab, PlinkoManager.Instance.FX_ExplosionRoundFire.transform, 20, "FX_ExplosionRoundFire");
        PlinkoManager.Instance.FX_Hit_light.GetComponent<PoolManager>().InitPoolManager(PlinkoManager.Instance.FX_Hit_light.GetComponent<PoolManager>().prefab, PlinkoManager.Instance.FX_Hit_light.transform, 20, "FX_Hit_light");
        PlinkoManager.Instance.FX_SlotGroup.GetComponent<PoolManager>().InitPoolManager(PlinkoManager.Instance.FX_SlotGroup.GetComponent<PoolManager>().prefab, PlinkoManager.Instance.FX_SlotGroup.transform, 20, "FX_SlotGroup");

    }

}
