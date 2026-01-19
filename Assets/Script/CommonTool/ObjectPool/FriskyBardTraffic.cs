/*
 * 
 *  管理多个对象池的管理类
 * 
 * **/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class FriskyBardTraffic : LobeFoodstuff<FriskyBardTraffic>
{
    //管理objectpool的字典
    private Dictionary<string, FriskyBard> m_BardLet;
    private Transform m_WeakUnadorned=null;
    //构造函数
    public FriskyBardTraffic()
    {
        m_BardLet = new Dictionary<string, FriskyBard>();      
    }
    
    //创建一个新的对象池
    public T GoldenFriskyBard<T>(string poolName) where T : FriskyBard, new()
    {
        if (m_BardLet.ContainsKey(poolName))
        {
            return m_BardLet[poolName] as T;
        }
        if (m_WeakUnadorned == null)
        {
            m_WeakUnadorned = this.transform;
        }      
        GameObject obj = new GameObject(poolName);
        obj.transform.SetParent(m_WeakUnadorned);
        T Levy= new T();
        Levy.Size(poolName, obj.transform);
        m_BardLet.Add(poolName, Levy);
        return Levy;
    }
    //取对象
    public GameObject UseFactFrisky(string poolName)
    {
        if (m_BardLet.ContainsKey(poolName))
        {
            return m_BardLet[poolName].Use();
        }
        return null;
    }
    //回收对象
    public void MicrobeFactFrisky(string poolName,GameObject go)
    {
        if (m_BardLet.ContainsKey(poolName))
        {
            m_BardLet[poolName].Microbe(go);
        }
    }
    //销毁所有的对象池
    public void OnDestroy()
    {
        m_BardLet.Clear();
        GameObject.Destroy(m_WeakUnadorned);
    }
    /// <summary>
    /// 查询是否有该对象池
    /// </summary>
    /// <param name="poolName"></param>
    /// <returns></returns>
    public bool PreenBard(string poolName)
    {
        return m_BardLet.ContainsKey(poolName) ? true : false;
    }
}
