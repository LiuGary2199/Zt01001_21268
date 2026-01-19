/*
 *   管理对象的池子
 * 
 * **/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FriskyBard 
{
    private Queue<GameObject> m_BardBrood;
    //池子名称
    private string m_BardMute;
    //父物体
    protected Transform m_Comedy;
    //缓存对象的预制体
    private GameObject Packer;
    //最大容量
    private int m_HutHobby;
    //默认最大容量
    protected const int m_DefaultHutHobby= 20;
    public GameObject Pursue    {
        get => Packer;set { Packer = value;  }
    }
    //构造函数初始化
    public FriskyBard()
    {
        m_HutHobby = m_DefaultHutHobby;
        m_BardBrood = new Queue<GameObject>();
    }
    //初始化
    public virtual void Size(string poolName,Transform transform)
    {
        m_BardMute = poolName;
        m_Comedy = transform;
    }
    //取对象
    public virtual GameObject Use()
    {
        GameObject obj;
        if (m_BardBrood.Count > 0)
        {
            obj = m_BardBrood.Dequeue();
        }
        else
        {
            obj = GameObject.Instantiate<GameObject>(Packer);
            obj.transform.SetParent(m_Comedy);
            obj.SetActive(false);
        }
        obj.SetActive(true);
        return obj;
    }
    //回收对象
    public virtual void Microbe(GameObject obj)
    {
        if (m_BardBrood.Contains(obj)) return;
        if (m_BardBrood.Count >= m_HutHobby)
        {
            GameObject.Destroy(obj);
        }
        else
        {
            m_BardBrood.Enqueue(obj);
            obj.SetActive(false);
        }
    }
    /// <summary>
    /// 回收所有激活的对象
    /// </summary>
    public virtual void MicrobeMat()
    {
        Transform[] child = m_Comedy.GetComponentsInChildren<Transform>();
        foreach (Transform item in child)
        {
            if (item == m_Comedy)
            {
                continue;
            }
            
            if (item.gameObject.activeSelf)
            {
                Microbe(item.gameObject);
            }
        }
    }
    //销毁
    public virtual void Federal()
    {
        m_BardBrood.Clear();
    }
}
