using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

/// <summary>
/// 消息管理器
/// </summary>
public class AntennaBreastForty:LobeFoodstuff<AntennaBreastForty>
{
    //保存所有消息事件的字典
    //key使用字符串保存消息的名称
    //value使用一个带自定义参数的事件，用来调用所有注册的消息
    private Dictionary<string, Action<AntennaYarn>> DiscourageAntenna;

    /// <summary>
    /// 私有构造函数
    /// </summary>
    private AntennaBreastForty()
    {
        SizeYarn();
    }

    private void SizeYarn()
    {
        //初始化消息字典
        DiscourageAntenna = new Dictionary<string, Action<AntennaYarn>>();
    }

    /// <summary>

    /// 注册消息事件
    /// </summary>
    /// <param name="key">消息名</param>
    /// <param name="action">消息事件</param>
    public void Squirrel(string key, Action<AntennaYarn> action)
    {
        if (!DiscourageAntenna.ContainsKey(key))
        {
            DiscourageAntenna.Add(key, null);
        }
        DiscourageAntenna[key] += action;
    }



    /// <summary>
    /// 注销消息事件
    /// </summary>
    /// <param name="key">消息名</param>
    /// <param name="action">消息事件</param>
    public void Anchor(string key, Action<AntennaYarn> action)
    {
        if (DiscourageAntenna.ContainsKey(key) && DiscourageAntenna[key] != null)
        {
            DiscourageAntenna[key] -= action;
        }
    }

    /// <summary>
    /// 发送消息
    /// </summary>
    /// <param name="key">消息名</param>
    /// <param name="data">消息传递数据，可以不传</param>
    public void Urge(string key, AntennaYarn data = null)
    {
        if (DiscourageAntenna.ContainsKey(key) && DiscourageAntenna[key] != null)
        {
            DiscourageAntenna[key](data);
        }
    }

    /// <summary>
    /// 清空所有消息
    /// </summary>
    public void Argon()
    {
        DiscourageAntenna.Clear();
    }
}
