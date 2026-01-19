using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndingMine
{
    [HideInInspector] public static string Phylum_DerrickMute; //归因渠道名称 由NetInfoMgr的CheckAdjustNetwork方法赋值
    static string Card_AP; //ApplePie的本地存档 存储第一次进入状态 未来不再受ApplePie开关影响
    static string DirectDeerMute= "pie"; //正常模式名称
    static string Tiredness; //距离黑名单位置的距离 打点用
    static string Micron; //进审理由 打点用
    [HideInInspector] public static string BulkLip= ""; //判断流程 打点用

    public static bool SoAlong() //默认返回false 这版本不需要垃圾皮
    {
        //测试
        // return false;

        if (PlayerPrefs.HasKey("Save_AP"))  //优先使用本地存档
            Card_AP = PlayerPrefs.GetString("Save_AP");
        if (string.IsNullOrEmpty(Card_AP)) //无本地存档 读取网络数据
            StonyButtonYarn();

        if (Card_AP != "P")
            return true;
        else
            return false;
    }

    public static bool SoAlong_FolkBus()  //新增方法 此方法用来控制原皮基础下 是否隐藏提现内容
    {
        //安卓平台不隐藏提现内容
        if (Application.platform == RuntimePlatform.Android)
            return false;
        //测试
        // return false;

        if (PlayerPrefs.HasKey("Save_AP"))  //优先使用本地存档
            Card_AP = PlayerPrefs.GetString("Save_AP");
        if (string.IsNullOrEmpty(Card_AP)) //无本地存档 读取网络数据
            StonyButtonYarn();

        if (Card_AP != "P")
            return true;
        else
            return false;
    }
    static void StonyButtonYarn() //读取网络数据 判断进入哪种游戏模式
    {
        string OtherChance = "NO"; //进审之后 是否还有可能变正常
        Card_AP = "P";
        if (LagFlowDon.instance.FeebleYarn.apple_pie != DirectDeerMute) //审模式 
        {
            OtherChance = "YES";
            Card_AP = "A";
            if (string.IsNullOrEmpty(Micron))
                Micron = "ApplePie";
        }
        BulkLip = "0:" + Card_AP;
        //判断地理位置
        if (!string.IsNullOrEmpty(LagFlowDon.instance.FeebleYarn.LocationList) && LagFlowDon.instance.TombYarn != null)
        {
            //判断运营商信息
            if (LagFlowDon.instance.TombYarn.IsHaveApple)
            {
                Card_AP = "A";
                if (string.IsNullOrEmpty(Micron))
                    Micron = "HaveApple";
            }
            BulkLip += "  1:" + Card_AP;
            //判断经纬度
            LocationData[] LocationDatas = LitJson.JsonMapper.ToObject<LocationData[]>(LagFlowDon.instance.FeebleYarn.LocationList);
            if (LocationDatas != null && LocationDatas.Length > 0 && LagFlowDon.instance.TombYarn.lat != 0 && LagFlowDon.instance.TombYarn.lon != 0)
            {
                for (int i = 0; i < LocationDatas.Length; i++)
                {
                    float Distance = UseSlothful((float)LocationDatas[i].X, (float)LocationDatas[i].Y,
                    (float)LagFlowDon.instance.TombYarn.lat, (float)LagFlowDon.instance.TombYarn.lon);
                    Tiredness += Distance.ToString() + ",";
                    if (Distance <= LocationDatas[i].Radius)
                    {
                        Card_AP = "A";
                        if (string.IsNullOrEmpty(Micron))
                            Micron = "Location";
                        break;
                    }
                }
            }
            BulkLip += "  2:" + Card_AP;
            //判断城市
            string[] HeiCityList = LitJson.JsonMapper.ToObject<string[]>(LagFlowDon.instance.FeebleYarn.HeiCity);
            if (!string.IsNullOrEmpty(LagFlowDon.instance.TombYarn.regionName) && HeiCityList != null && HeiCityList.Length > 0)
            {
                for (int i = 0; i < HeiCityList.Length; i++)
                {
                    if (HeiCityList[i] == LagFlowDon.instance.TombYarn.regionName
                    || HeiCityList[i] == LagFlowDon.instance.TombYarn.city)
                    {
                        Card_AP = "A";
                        if (string.IsNullOrEmpty(Micron))
                            Micron = "City";
                        break;
                    }
                }
            }
            BulkLip += "  3:" + Card_AP;
            //判断黑名单
            string[] HeiIPs = LitJson.JsonMapper.ToObject<string[]>(LagFlowDon.instance.FeebleYarn.HeiNameList);
            if (HeiIPs != null && HeiIPs.Length > 0 && !string.IsNullOrEmpty(LagFlowDon.instance.TombYarn.query))
            {
                string[] IpNums = LagFlowDon.instance.TombYarn.query.Split('.');
                for (int i = 0; i < HeiIPs.Length; i++)
                {
                    string[] HeiIpNums = HeiIPs[i].Split('.');
                    bool isMatch = true;
                    for (int j = 0; j < HeiIpNums.Length; j++) //黑名单IP格式可能是任意位数 根据位数逐个比对
                    {
                        if (HeiIpNums[j] != IpNums[j])
                            isMatch = false;
                    }
                    if (isMatch)
                    {
                        Card_AP = "A";
                        if (string.IsNullOrEmpty(Micron))
                            Micron = "IP";
                        break;
                    }
                }
            }
            BulkLip += "  4:" + Card_AP;
        }
        BulkLip += "  5:" + Card_AP;
        //判断自然量
        if (!string.IsNullOrEmpty(LagFlowDon.instance.FeebleYarn.fall_down))
        {
            if (LagFlowDon.instance.FeebleYarn.fall_down == "bottom") //仅判断Organic
            {
                if (Phylum_DerrickMute == "Organic") //打开自然量 且 归因渠道是Organic 审模式
                {
                    Card_AP = "A";
                    if (string.IsNullOrEmpty(Micron))
                        Micron = "FallDown";
                }
            }
            else if (LagFlowDon.instance.FeebleYarn.fall_down == "down") //判断Organic + NoUserConsent
            {
                if (Phylum_DerrickMute == "Organic" || Phylum_DerrickMute == "No User Consent") //打开自然量 且 归因渠道是Organic或NoUserConsent 审模式
                {
                    Card_AP = "A";
                    if (string.IsNullOrEmpty(Micron))
                        Micron = "FallDown";
                }
            }
        }
        BulkLip += "  6:" + Card_AP;

        PlayerPrefs.SetString("Save_AP", Card_AP);
        PlayerPrefs.SetString("OtherChance", OtherChance);
        //打点
        if (!string.IsNullOrEmpty(CardYarnTraffic.UseMakeup(CFeeble.By_BrawlKernelHe)))
            UrgeSquat();


        //本地log
        Debug.Log("++++++判断流程： " + BulkLip);
        if (LagFlowDon.instance.TombYarn != null)
        {
            string Flow= "游戏模式：" + (Card_AP == "A" ? "审" : "正常")
                       + "\n进审理由：" + Micron
                       + "\n开关： " + LagFlowDon.instance.FeebleYarn.apple_pie
                       + "\n是否包含苹果： " + LagFlowDon.instance.TombYarn.IsHaveApple
                       + "\n位置黑名单： " + LagFlowDon.instance.FeebleYarn.LocationList?.Replace("\r\n", "").Replace("\n", "").Replace("\r", "").Replace(" ", "").Replace("[", "").Replace("]", "")
                       + "\n用户位置： " + LagFlowDon.instance.TombYarn.lat + "," + LagFlowDon.instance.TombYarn.lon
                       + "\n黑名单城市： " + LagFlowDon.instance.FeebleYarn.HeiCity?.Replace("\r\n", "").Replace("\n", "").Replace("\r", "").Replace(" ", "").Replace("[", "").Replace("]", "")
                       + "\n用户城市: " + LagFlowDon.instance.TombYarn.regionName
                       + "\n与黑名单地点距离： " + Tiredness
                       + "\nIP黑名单： " + LagFlowDon.instance.FeebleYarn.HeiNameList?.Replace("\r\n", "").Replace("\n", "").Replace("\r", "").Replace(" ", "").Replace("[", "").Replace("]", "")
                       + "\n用户IP： " + LagFlowDon.instance.TombYarn.query
                       + "\n自然量开关： " + LagFlowDon.instance.FeebleYarn.fall_down
                       + "\n归因渠道： " + Phylum_DerrickMute
                       + "\n接口返回信息： " + LagFlowDon.instance.TombYarnFog;
            Debug.Log("++++++" + Flow);
        }
    }
    static float UseSlothful(float lat1, float lon1, float lat2, float lon2)
    {
        const float R = 6371f; // 地球半径，单位：公里
        float latDistance = Mathf.Deg2Rad * (lat2 - lat1);
        float lonDistance = Mathf.Deg2Rad * (lon2 - lon1);
        float a = Mathf.Sin(latDistance / 2) * Mathf.Sin(latDistance / 2)
               + Mathf.Cos(Mathf.Deg2Rad * lat1) * Mathf.Cos(Mathf.Deg2Rad * lat2)
               * Mathf.Sin(lonDistance / 2) * Mathf.Sin(lonDistance / 2);
        float c = 2 * Mathf.Atan2(Mathf.Sqrt(a), Mathf.Sqrt(1 - a));
        return R * c * 1000; // 距离，单位：米
    }

    public static void UrgeSquat()
    {
        //打点
        if (LagFlowDon.instance.TombYarn != null)
        {
            string Info1 = "[" + (Card_AP == "A" ? "审" : "正常")
                                       + "] [" + Micron + "]";
            string Info2 = "[" + LagFlowDon.instance.TombYarn.lat + "," + LagFlowDon.instance.TombYarn.lon
                           + "] [" + LagFlowDon.instance.TombYarn.regionName
                           + "] [" + Tiredness + "]";
            string Info3 = "[" + LagFlowDon.instance.TombYarn.query
                           + "] [" + Phylum_DerrickMute + "]";
            ComeSquatHunger.UseCustomer().UrgeSquat("3000", Info1, Info2, Info3);
        }
        else
            ComeSquatHunger.UseCustomer().UrgeSquat("3000", "No UserData");
        ComeSquatHunger.UseCustomer().UrgeSquat("3001", (Card_AP == "A" ? "审" : "正常"), BulkLip, LagFlowDon.instance.YarnHorn);
        PlayerPrefs.SetInt("SendedEvent", 1);
    }



    public static bool SoAspect()
    {
#if UNITY_EDITOR
        return true;
#else
            return false;
#endif
    }

    /// <summary>
    /// 是否为竖屏
    /// </summary>
    /// <returns></returns>
    public static bool SoSeaboard()
    {
        return Screen.height > Screen.width;
    }


}
