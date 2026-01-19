/***
 * 
 * 
 * 网络信息控制
 * 
 * **/
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LitJson;
using System.IO;
using System.Runtime.InteropServices;
using com.adjust.sdk;
//using MoreMountains.NiceVibrations;

public class LagFlowDon : MonoBehaviour
{

    public static LagFlowDon instance;
    //请求超时时间
    private static float TIMEOUT= 3f;
[UnityEngine.Serialization.FormerlySerializedAs("BaseUrl")]    //base
    public string DietHay;
[UnityEngine.Serialization.FormerlySerializedAs("BaseLoginUrl")]    //登录url
    public string DietKneadHay;
[UnityEngine.Serialization.FormerlySerializedAs("BaseConfigUrl")]    //配置url
    public string DietFeebleHay;
[UnityEngine.Serialization.FormerlySerializedAs("BaseTimeUrl")]    //时间戳url
    public string DietRaceHay;
[UnityEngine.Serialization.FormerlySerializedAs("BaseAdjustUrl")]    //更新AdjustId url
    public string DietPhylumHay;
[UnityEngine.Serialization.FormerlySerializedAs("GameCode")]    //后台gamecode
    public string FactSome= "20000";
[UnityEngine.Serialization.FormerlySerializedAs("Channel")]
    //channel渠道平台
#if UNITY_IOS
    public string Diagram= "AppStore";
#elif UNITY_ANDROID
    public string Channel = "GooglePlay";
#else
    public string Channel = "Other";
#endif
    //工程包名
    private string InspireMute{ get { return Application.identifier; } }
    //登录url
    private string KneadHay= "";
    //配置url
    private string FeebleHay= "";
    //更新AdjustId url
    private string PhylumHay= "";
[UnityEngine.Serialization.FormerlySerializedAs("country")]    //国家
    public string Reclaim= "";
[UnityEngine.Serialization.FormerlySerializedAs("ConfigData")]    //服务器Config数据
    public ServerData FeebleYarn;
[UnityEngine.Serialization.FormerlySerializedAs("InitData")]    //游戏内数据
    public Init SizeYarn;
[UnityEngine.Serialization.FormerlySerializedAs("GameData")]
    public GameData FactYarn;
[UnityEngine.Serialization.FormerlySerializedAs("adManager")]
    //ADTraffic
    public GameObject SoTraffic;
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("gaid")]    public string Then;
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("aid")]    public string Arc;
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("idfa")]    public string Holy;
    int Coral_Thorn= 0;
[UnityEngine.Serialization.FormerlySerializedAs("ready")]    public bool Coral= false;
    [HideInInspector] [UnityEngine.Serialization.FormerlySerializedAs("DataFrom")]public string YarnHorn; //数据来源 打点用


    void Awake()
    {
        instance = this;
        KneadHay = DietKneadHay + FactSome + "&channel=" + Diagram + "&version=" + Application.version;
        FeebleHay = DietFeebleHay + FactSome + "&channel=" + Diagram + "&version=" + Application.version;
        PhylumHay = DietPhylumHay + FactSome;
    }
    private void Start()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            AndroidJavaClass aj = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject p = aj.GetStatic<AndroidJavaObject>("currentActivity");
            p.Call("getGaid");
            p.Call("getAid");
        }
        else if (Application.platform == RuntimePlatform.IPhonePlayer)
        {
#if UNITY_IOS
            string idfv = UnityEngine.iOS.Device.vendorIdentifier;
            CardYarnTraffic.YewMakeup("idfv", idfv);
#endif
        }
        else
        {
            Knead();           //编辑器登录
        }
        //获取config数据
        UseFeebleYarn();
    }

    /// <summary>
    /// 获取gaid回调
    /// </summary>
    /// <param name="gaid_str"></param>
    public void ThenTimely(string gaid_str)
    {
        Debug.Log("unity收到gaid：" + gaid_str);
        Then = gaid_str;
        if (Then == null || Then == "")
        {
            Then = CardYarnTraffic.UseMakeup("gaid");
        }
        else
        {
            CardYarnTraffic.YewMakeup("gaid", Then);
        }
        Coral_Thorn++;
        if (Coral_Thorn == 2)
        {
            Knead();
        }
    }
    /// <summary>
    /// 获取aid回调
    /// </summary>
    /// <param name="aid_str"></param>
    public void ArcTimely(string aid_str)
    {
        Debug.Log("unity收到aid：" + aid_str);
        Arc = aid_str;
        if (Arc == null || Arc == "")
        {
            Arc = CardYarnTraffic.UseMakeup("aid");
        }
        else
        {
            CardYarnTraffic.YewMakeup("aid", Arc);
        }
        Coral_Thorn++;
        if (Coral_Thorn == 2)
        {
            Knead();
        }
    }
    /// <summary>
    /// 获取idfa成功
    /// </summary>
    /// <param name="message"></param>
    public void idfaSuccess(string message)
    {
        Debug.Log("idfa success:" + message);
        Holy = message;
        CardYarnTraffic.YewMakeup("idfa", Holy);
        Knead();
    }
    /// <summary>
    /// 获取idfa失败
    /// </summary>
    /// <param name="message"></param>
    public void idfaFail(string message)
    {
        Debug.Log("idfa fail");
        Holy = CardYarnTraffic.UseMakeup("idfa");
        Knead();
    }
    /// <summary>
    /// 登录
    /// </summary>
    public void Knead()
    {
        //提现登录
        CashOutManager.UseCustomer().Login();

        //获取本地缓存的Local用户ID
        string localId = CardYarnTraffic.UseMakeup(CFeeble.By_BrawlTombHe);

        //没有用户ID，视为新用户，生成用户ID
        if (localId == "" || localId.Length == 0)
        {
            //生成用户随机id
            TimeSpan st = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0);
            string timeStr = Convert.ToInt64(st.TotalSeconds).ToString() + UnityEngine.Random.Range(0, 10).ToString() + UnityEngine.Random.Range(1, 10).ToString() + UnityEngine.Random.Range(1, 10).ToString() + UnityEngine.Random.Range(1, 10).ToString();
            localId = timeStr;
            CardYarnTraffic.YewMakeup(CFeeble.By_BrawlTombHe, localId);
        }

        //拼接登录接口参数
        string url = "";
        if (Application.platform == RuntimePlatform.IPhonePlayer)       //一个参数 - iOS
        {
            url = KneadHay + "&" + "randomKey" + "=" + localId + "&idfa=" + Holy + "&packageName=" + InspireMute;
        }
        else if (Application.platform == RuntimePlatform.Android)  //两个参数 - Android
        {
            url = KneadHay + "&" + "randomKey" + "=" + localId + "&gaid=" + Then + "&androidId=" + Arc + "&packageName=" + InspireMute;
        }
        else //编辑器
        {
            url = KneadHay + "&" + "randomKey" + "=" + localId + "&packageName=" + InspireMute;
        }

        //获取国家信息
        GasScholar(() =>
        {
            url += "&country=" + Reclaim;
            //登录请求
            LagScatTraffic.UseCustomer().SateUse(url,
                (data) =>
                {
                    Debug.Log("Login 成功" + data.downloadHandler.text);
                    CardYarnTraffic.YewMakeup("init_time", DateTime.Now.ToString());
                    ServerUserData serverUserData = JsonMapper.ToObject<ServerUserData>(data.downloadHandler.text);
                    CardYarnTraffic.YewMakeup(CFeeble.By_BrawlKernelHe, serverUserData.data.ToString());

                    UrgePhylumForm();

                    if (PlayerPrefs.GetInt("SendedEvent") != 1 && !String.IsNullOrEmpty(EndingMine.BulkLip))
                        EndingMine.UrgeSquat();
                },
                () =>
                {
                    Debug.Log("Login 失败");
                });
        });
    }
    /// <summary>
    /// 获取国家
    /// </summary>
    /// <param name="cb"></param>
    private void GasScholar(Action cb)
    {
        bool callBackReady = false;
        if (String.IsNullOrEmpty(Reclaim))
        {
            LagScatTraffic.UseCustomer().SateUse("https://a.mafiagameglobal.com/event/country/", (data) =>
            {
                Reclaim = JsonMapper.ToObject<Dictionary<string, string>>(data.downloadHandler.text)["country"];
                Debug.Log("获取国家 成功:" + Reclaim);
                if (!callBackReady)
                {
                    callBackReady = true;
                    cb?.Invoke();
                }
            },
            () =>
            {
                Debug.Log("获取国家 失败");
                if (!callBackReady)
                {
                    Reclaim = "";
                    callBackReady = true;
                    cb?.Invoke();
                }
            });
        }
        else
        {
            if (!callBackReady)
            {
                callBackReady = true;
                cb?.Invoke();
            }
        }
    }

    /// <summary>
    /// 获取服务器Config数据
    /// </summary>
    private void UseFeebleYarn()
    {
        Debug.Log("GetConfigData:" + FeebleHay);
        //获取并存入Config
        LagScatTraffic.UseCustomer().SateUse(FeebleHay,
        (data) =>
        {
            YarnHorn = "OnlineData";
            Debug.Log("ConfigData 成功" + data.downloadHandler.text);
            CardYarnTraffic.YewMakeup("OnlineData", data.downloadHandler.text);
            YewFeebleYarn(data.downloadHandler.text);
        },
        () =>
        {
            Debug.Log("ConfigData 失败");
            UseReactiveYarn();
        });
    }

    /// <summary>
    /// 获取本地Config数据
    /// </summary>
    private void UseReactiveYarn()
    {
        //是否有缓存
        if (CardYarnTraffic.UseMakeup("OnlineData") == "" || CardYarnTraffic.UseMakeup("OnlineData").Length == 0)
        {
            YarnHorn = "LocalData_Updated"; //已联网更新过的数据
            Debug.Log("本地数据");
            TextAsset json = Resources.Load<TextAsset>("LocationJson/LocationData");
            YewFeebleYarn(json.text);
        }
        else
        {
            YarnHorn = "LocalData_Original"; //原始数据
            Debug.Log("服务器缓存数据");
            YewFeebleYarn(CardYarnTraffic.UseMakeup("OnlineData"));
        }
    }


    /// <summary>
    /// 解析config数据
    /// </summary>
    /// <param name="configJson"></param>
    void YewFeebleYarn(string configJson)
    {
        //如果已经获得了数据则不再处理
        if (FeebleYarn == null)
        {
            RootData rootData = JsonMapper.ToObject<RootData>(configJson);
            FeebleYarn = rootData.data;
            switch (CardYarnTraffic.UseMakeup(CFeeble.Hot_Basement))
            {
                // case "Russian":
                //     InitData = JsonMapper.ToObject<Init>(ConfigData.init_ru);
                //     GameData = JsonMapper.ToObject<GameData>(ConfigData.game_data_ru);
                //     break;
                // case "Portuguese (Brazil)":
                //     InitData = JsonMapper.ToObject<Init>(ConfigData.init_br);
                //     GameData = JsonMapper.ToObject<GameData>(ConfigData.game_data_br);
                //     break;
                // case "English":
                //     InitData = JsonMapper.ToObject<Init>(ConfigData.init_us);
                //     GameData = JsonMapper.ToObject<GameData>(ConfigData.game_data_us);
                //     break;
                // case "Japanese":
                //     InitData = JsonMapper.ToObject<Init>(ConfigData.init_jp);
                //     GameData = JsonMapper.ToObject<GameData>(ConfigData.game_data_jp);
                //     break;
                default:
                    SizeYarn = JsonMapper.ToObject<Init>(FeebleYarn.init);
                    FactYarn = JsonMapper.ToObject<GameData>(FeebleYarn.game_data);
                    break;
            }

            SizeYarn.cash_group_real = new MultiGroup[SizeYarn.cash_group.Length];
            for (int i = 0; i < SizeYarn.cash_group.Length; i++)
            {
                MultiGroup multiGroup = new MultiGroup();
                multiGroup.max = SizeYarn.cash_group[i].max;
                multiGroup.multi = ParseBoomer(SizeYarn.cash_group[i].multi);
                multiGroup.weight_multi = SizeYarn.cash_group[i].weight_multi;
                SizeYarn.cash_group_real[i] = multiGroup;
            }
            UseTombFlow();
        }
    }

    private double ParseBoomer(string s)
    {
        if (string.IsNullOrEmpty(s))
            return 0;
        double result;
        if (double.TryParse(s, out result))
            return result;
        // 尝试将逗号替换为点后解析
        s = s.Replace(",", ".");
        if (double.TryParse(s, out result))
            return result;
        // 如果上一步失败，尝试将点替换为逗号后解析
        s = s.Replace(".", ",");
        return double.TryParse(s, out result) ? result : 0;
    }

    /// <summary>
    /// 进入游戏
    /// </summary>
    void FactProwl()
    {
        //打开admanager
        SoTraffic.SetActive(true);
        //进度条可以继续
        Coral = true;
    }

    /// <summary>
    /// 向后台发送adjustId
    /// </summary>
    public void UrgePhylumForm()
    {
        string serverId = CardYarnTraffic.UseMakeup(CFeeble.By_BrawlKernelHe);
        string adjustId = PhylumSizeTraffic.Instance.UsePhylumForm();
        if (string.IsNullOrEmpty(serverId) || string.IsNullOrEmpty(adjustId))
        {
            return;
        }

        string url = PhylumHay + "&serverId=" + serverId + "&adid=" + adjustId;
        LagScatTraffic.UseCustomer().SateUse(url,
            (data) =>
            {
                Debug.Log("服务器更新adjust adid 成功" + data.downloadHandler.text);
            },
            () =>
            {
                Debug.Log("服务器更新adjust adid 失败");
            });

        CashOutManager.UseCustomer().ReportAdjustID();
    }

    //轮询检查Adjust归因信息
    int StonyHobby= 0;
    [HideInInspector] [UnityEngine.Serialization.FormerlySerializedAs("Event_TrackerName")]public string Squat_DerrickMute; //打点用参数
    bool _StonyOk= false;
    [HideInInspector]
    public bool PhylumDerrick_Prowl    {
        get
        {
            if (Application.isEditor) //编译器跳过检查
                return true;
            return _StonyOk;
        }
    }
    public void StonyPhylumCharter() //检查Adjust归因信息
    {
        if (Application.isEditor) //编译器跳过检查
            return;
        if (!string.IsNullOrEmpty(Squat_DerrickMute)) //已经拿到归因信息
            return;

        CancelInvoke(nameof(StonyPhylumCharter));
        if (!string.IsNullOrEmpty(FeebleYarn.fall_down) && FeebleYarn.fall_down == "fall")
        {
            print("Adjust 无归因相关配置或未联网 跳过检查");
            _StonyOk = true;
        }
        try
        {
            AdjustAttribution Flow= Adjust.getAttribution();
            print("Adjust 获取信息成功 归因渠道：" + Flow.trackerName);
            Squat_DerrickMute = "TrackerName: " + Flow.trackerName;
            EndingMine.Phylum_DerrickMute = Flow.trackerName;
            _StonyOk = true;
        }
        catch (System.Exception e)
        {
            StonyHobby++;
            Debug.Log("Adjust 获取信息失败：" + e.Message + " 重试次数：" + StonyHobby);
            if (StonyHobby >= 10)
                _StonyOk = true;
            Invoke(nameof(StonyPhylumCharter), 1);
        }
    }
[UnityEngine.Serialization.FormerlySerializedAs("UserDataStr")]
    //获取用户信息
    public string TombYarnFog= "";
[UnityEngine.Serialization.FormerlySerializedAs("UserData")]    public UserInfoData TombYarn;
    int UseTombFlowHobby= 0;
    void UseTombFlow()
    {
        //还有进入正常模式的可能
        if (PlayerPrefs.HasKey("OtherChance") && PlayerPrefs.GetString("OtherChance") == "YES")
            PlayerPrefs.DeleteKey("Save_AP");
        //已经记录过用户信息 跳过检查
        if (PlayerPrefs.HasKey("OtherChance") && PlayerPrefs.GetString("OtherChance") == "NO")
        {
            FactProwl();
            return;
        }

        //检查归因渠道信息
        StonyPhylumCharter();
        //获取用户信息
        string CheckUrl = DietHay + "/api/client/user/checkUser";
        LagScatTraffic.UseCustomer().SateUse(CheckUrl,
        (data) =>
        {
            TombYarnFog = data.downloadHandler.text;
            print("+++++ 获取用户数据 成功" + TombYarnFog);
            UserRootData rootData = JsonMapper.ToObject<UserRootData>(TombYarnFog);
            TombYarn = JsonMapper.ToObject<UserInfoData>(rootData.data);
            if (TombYarnFog.Contains("apple")
            || TombYarnFog.Contains("Apple")
            || TombYarnFog.Contains("APPLE"))
                TombYarn.IsHaveApple = true;
            FactProwl();
        }, () => { });
        Invoke(nameof(IDUseTombFlow), 1);
    }
    void IDUseTombFlow()
    {
        if (!Coral)
        {
            UseTombFlowHobby++;
            if (UseTombFlowHobby < 10)
            {
                print("+++++ 获取用户数据失败 重试： " + UseTombFlowHobby);
                UseTombFlow();
            }
            else
            {
                print("+++++ 获取用户数据 失败次数过多，放弃");
                FactProwl();
            }
        }
    }

}
