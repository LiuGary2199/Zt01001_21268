/*
 * 
 * 多语言
 * 
 */
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OverlandDon 
{
    public static OverlandDon _Courtship;
    //语言翻译的缓存集合
    private Dictionary<string, string> _LetOverlandSword;

    private OverlandDon()
    {
        _LetOverlandSword = new Dictionary<string, string>();
        //初始化语言缓存集合
        SizeOverlandSword();
    }

    /// <summary>
    /// 获取实例
    /// </summary>
    /// <returns></returns>
    public static OverlandDon UseCustomer()
    {
        if (_Courtship == null)
        {
            _Courtship = new OverlandDon();
        }
        return _Courtship;
    }

    /// <summary>
    /// 得到显示文本信息
    /// </summary>
    /// <param name="lauguageId">语言id</param>
    /// <returns></returns>
    public string LaneLieu(string lauguageId)
    {
        string strQueryResult = string.Empty;
        if (string.IsNullOrEmpty(lauguageId)) return null;
        //查询处理
        if(_LetOverlandSword!=null && _LetOverlandSword.Count >= 1)
        {
            _LetOverlandSword.TryGetValue(lauguageId, out strQueryResult);
            if (!string.IsNullOrEmpty(strQueryResult))
            {
                return strQueryResult;
            }
        }
        Debug.Log(GetType() + "/ShowText()/ Query is Null!  Parameter lauguageID: " + lauguageId);
        return null;
    }

    /// <summary>
    /// 初始化语言缓存集合
    /// </summary>
    private void SizeOverlandSword()
    {
        //LauguageJSONConfig_En
        //LauguageJSONConfig
        IFeebleTraffic config = new FeebleTrafficOfDuck("LauguageJSONConfig");
        if (config != null)
        {
            _LetOverlandSword = config.LugOversee;
        }
    }
}
