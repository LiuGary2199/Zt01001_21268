/***
 * 
 * 网络请求的get对象
 * 
 * **/
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
public class LagScatUseFrisky 
{
    //get的url
    public string Hay;
    //get成功的回调
    public Action<UnityWebRequest> UseAbility;
    //get失败的回调
    public Action UseTube;
    public LagScatUseFrisky(string url,Action<UnityWebRequest> success,Action fail)
    {
        Hay = url;
        UseAbility = success;
        UseTube = fail;
    }
   
}
