/**
 * 
 * 网络请求的post对象
 * 
 * ***/
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
public class LagScatComeFrisky 
{
    //post请求地址
    public string URL;
    //post的数据表单
    public WWWForm Arch;
    //post成功回调
    public Action<UnityWebRequest> ComeAbility;
    //post失败回调
    public Action ComeTube;
    public LagScatComeFrisky(string url,WWWForm  form,Action<UnityWebRequest> success,Action fail)
    {
        URL = url;
        Arch = form;
        ComeAbility = success;
        ComeTube = fail;
    }
}
