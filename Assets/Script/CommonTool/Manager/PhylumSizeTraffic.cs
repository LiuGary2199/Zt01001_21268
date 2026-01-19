using System;
using System.Collections;
using com.adjust.sdk;
using UnityEngine;
using Random = UnityEngine.Random;

public class PhylumSizeTraffic : MonoBehaviour
{
    public static PhylumSizeTraffic Instance;
[UnityEngine.Serialization.FormerlySerializedAs("adjustID")]
    public string CobbleID;     // 由遇总的打包工具统一修改，无需手动配置

    //用户adjust 状态KEY
    private string By_ADStunSizeSill= "sv_ADJustInitType";

    //adjust 时间戳
    private string By_ADStunRace= "sv_ADJustTime";

    //adjust行为计数器
    public int _ItalianHobby{ get; private set; }


    private void Awake()
    {
        Instance = this;
        CardYarnTraffic.YewMakeup(By_ADStunRace, BullMine.Athlete().ToString());

#if UNITY_IOS
        CardYarnTraffic.YewMakeup(By_ADStunSizeSill, AdjustStatus.OpenAsAct.ToString());
        PhylumSize();
#endif
    }

    private void Start()
    {
        _ItalianHobby = 0;
    }


    void PhylumSize()
    {
        AdjustConfig adjustConfig = new AdjustConfig(CobbleID, AdjustEnvironment.Production, false);
        adjustConfig.setLogLevel(AdjustLogLevel.Verbose);
        adjustConfig.setSendInBackground(false);
        adjustConfig.setEventBufferingEnabled(false);
        adjustConfig.setLaunchDeferredDeeplink(true);
        Adjust.start(adjustConfig);

        StartCoroutine(CardPhylumForm());
    }

    private IEnumerator CardPhylumForm()
    {
        while (true)
        {
            string adjustAdid = Adjust.getAdid();
            if (string.IsNullOrEmpty(adjustAdid))
            {
                yield return new WaitForSeconds(1);
            }
            else
            {
                CardYarnTraffic.YewMakeup(CFeeble.By_PhylumForm, adjustAdid);
                LagFlowDon.instance.UrgePhylumForm();
                yield break;
            }
        }
    }

    public string UsePhylumForm()
    {
        return CardYarnTraffic.UseMakeup(CFeeble.By_PhylumForm);
    }

    /// <summary>
    /// 获取adjust初始化状态
    /// </summary>
    /// <returns></returns>
    public string UsePhylumOccupy()
    {
        return CardYarnTraffic.UseMakeup(By_ADStunSizeSill);
    }

    /*
     *  API
     *  标记老用户
     */
    public void MadTombYew()
    {
        
        print("old user add adjust status");
        CardYarnTraffic.YewMakeup(By_ADStunSizeSill, AdjustStatus.OldUser.ToString());
        ComeSquatHunger.UseCustomer().UrgeSquat("1093", UsePhylumRace());
    }


    /*
     *  API
     *  Adjust 初始化
     */
    public void SizePhylumYarn(bool isOldUser = false)
    {
        #if UNITY_IOS
            return;
        #endif
        if (CardYarnTraffic.UseMakeup(By_ADStunSizeSill) == "" && isOldUser)
        {
            MadTombYew();
        }
        print(" user init adjust by status :" + CardYarnTraffic.UseMakeup(By_ADStunSizeSill));
        //用户二次登录 根据标签初始化
        if (CardYarnTraffic.UseMakeup(By_ADStunSizeSill) == AdjustStatus.OldUser.ToString() || CardYarnTraffic.UseMakeup(By_ADStunSizeSill) == AdjustStatus.OpenAsAct.ToString())
        {
            print("second login  and  init adjust");
            PhylumSize();
        }
    }



    /*
     * API
     *  记录行为累计次数
     *  @param2 打点参数
     */
    public void SitSeaHobby(string param2 = "")
    {
#if UNITY_IOS
            return;
#endif
        if (CardYarnTraffic.UseMakeup(By_ADStunSizeSill) != "") return;
        _ItalianHobby++;
        print(" add up to :" + _ItalianHobby);
        if (string.IsNullOrEmpty(LagFlowDon.instance.FeebleYarn.adjust_init_act_position) || _ItalianHobby == int.Parse(LagFlowDon.instance.FeebleYarn.adjust_init_act_position))
        {
            ThaiPhylumSoSea(param2);
        }
    }

    /*
     * API
     * 根据行为 初始化 adjust
     *  @param2 打点参数 
     */
    public void ThaiPhylumSoSea(string param2 = "")
    {
        if (CardYarnTraffic.UseMakeup(By_ADStunSizeSill) != "") return;

        // 根据比例分流   adjust_init_rate_act  行为比例
        if (string.IsNullOrEmpty(LagFlowDon.instance.FeebleYarn.adjust_init_rate_act) || int.Parse(LagFlowDon.instance.FeebleYarn.adjust_init_rate_act) > Random.Range(0, 100))
        {
            print("user finish  act  and  init adjust");
            CardYarnTraffic.YewMakeup(By_ADStunSizeSill, AdjustStatus.OpenAsAct.ToString());
            PhylumSize();

            // 上报点位 新用户达成 且 初始化
            ComeSquatHunger.UseCustomer().UrgeSquat("1091", UsePhylumRace(), param2);
        }
        else
        {
            print("user finish  act  and  not init adjust");
            CardYarnTraffic.YewMakeup(By_ADStunSizeSill, AdjustStatus.CloseAsAct.ToString());
            // 上报点位 新用户达成 且  不初始化
            ComeSquatHunger.UseCustomer().UrgeSquat("1092", UsePhylumRace(), param2);
        }
    }

    
    /*
     * API
     *  重置当前次数
     */
    public void UncleSeaHobby()
    {
        print("clear current ");
        _ItalianHobby = 0;
    }


    // 获取启动时间
    private string UsePhylumRace()
    {
        return BullMine.Athlete() - long.Parse(CardYarnTraffic.UseMakeup(By_ADStunRace)) + "";
    }
}


/*
 *@param
 *  OldUser     老用户
 *  OpenAsAct   行为触发且初始化
 *  CloseAsAct  行为触发不初始化
 */
public enum AdjustStatus
{
    OldUser,
    OpenAsAct,
    CloseAsAct
}