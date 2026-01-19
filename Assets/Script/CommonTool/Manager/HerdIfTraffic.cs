using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HerdIfTraffic : MonoBehaviour
{
    public static HerdIfTraffic instance;

    public string appid;

    private void Awake()
    {
        instance = this;
    }

    //获取IOS函数声明
#if UNITY_IOS
    [System.Runtime.InteropServices.DllImport("__Internal")]
    internal extern static void openRateUsUrl(string appId);
#endif

    public void WickAPBetCasual()
    {
#if UNITY_ANDROID || UNITY_EDITOR
        Application.OpenURL("market://details?id=" + appid);
#elif UNITY_IOS
        openRateUsUrl(appid);
#endif
    }
}
