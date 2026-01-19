/**
 * 
 * 支持上下滑动的scroll view
 * 
 * **/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class AdjustLive : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("itemCell")]    //预支单体
    public Item SoloRage;
[UnityEngine.Serialization.FormerlySerializedAs("scrollRect")]    //scrollview
    public ScrollRect AttendCure;
[UnityEngine.Serialization.FormerlySerializedAs("content")]
    //content
    public RectTransform Publish;
[UnityEngine.Serialization.FormerlySerializedAs("spacing")]    //间隔
    public float Passage= 10;
[UnityEngine.Serialization.FormerlySerializedAs("totalWidth")]    //总的宽
    public float AlphaRecur;
[UnityEngine.Serialization.FormerlySerializedAs("totalHeight")]    //总的高
    public float AlphaTannin;
[UnityEngine.Serialization.FormerlySerializedAs("visibleCount")]    //可见的数量
    public int JournalHobby;
[UnityEngine.Serialization.FormerlySerializedAs("isClac")]    //初始数据完成是否检测计算
    public bool WeTram= false;
[UnityEngine.Serialization.FormerlySerializedAs("startIndex")]    //开始的索引
    public int TowerLipid;
[UnityEngine.Serialization.FormerlySerializedAs("lastIndex")]    //结尾的索引
    public int OnlyLipid;
[UnityEngine.Serialization.FormerlySerializedAs("itemHeight")]    //item的高
    public float SoloTannin= 50;
[UnityEngine.Serialization.FormerlySerializedAs("itemList")]
    //缓存的itemlist
    public List<Item> SoloDirt;
[UnityEngine.Serialization.FormerlySerializedAs("visibleList")]    //可见的itemList
    public List<Item> JournalDirt;
[UnityEngine.Serialization.FormerlySerializedAs("allList")]    //总共的dataList
    public List<int> LeoDirt;

    void Start()
    {
        AlphaTannin = this.GetComponent<RectTransform>().sizeDelta.y;
        AlphaRecur = this.GetComponent<RectTransform>().sizeDelta.x;
        Publish = AttendCure.content;
        SizeYarn();

    }
    //初始化
    public void SizeYarn()
    {
        JournalHobby = Mathf.CeilToInt(AlphaTannin / LineTannin) + 1;
        for (int i = 0; i < JournalHobby; i++)
        {
            this.SitHale();
        }
        TowerLipid = 0;
        OnlyLipid = 0;
        List<int> numberList = new List<int>();
        //数据长度
        int dataLength = 20;
        for (int i = 0; i < dataLength; i++)
        {
            numberList.Add(i);
        }
        YewYarn(numberList);
    }
    //设置数据
    void YewYarn(List<int> list)
    {
        LeoDirt = list;
        TowerLipid = 0;
        if (YarnHobby <= JournalHobby)
        {
            OnlyLipid = YarnHobby;
        }
        else
        {
            OnlyLipid = JournalHobby - 1;
        }
        //Debug.Log("ooooooooo"+lastIndex);
        for (int i = TowerLipid; i < OnlyLipid; i++)
        {
            Item obj = TowHale();
            if (obj == null)
            {
                Debug.Log("获取item为空");
            }
            else
            {
                obj.gameObject.name = i.ToString();

                obj.gameObject.SetActive(true);
                obj.transform.localPosition = new Vector3(0, -i * LineTannin, 0);
                JournalDirt.Add(obj);
                SocialHale(i, obj);
            }

        }
        Publish.sizeDelta = new Vector2(AlphaRecur, YarnHobby * LineTannin - Passage);
        WeTram = true;
    }
    //更新item
    public void SocialHale(int index, Item obj)
    {
        int d = LeoDirt[index];
        string str = d.ToString();
        obj.name = str;
        //更新数据 todo
    }
    //从itemlist中取出item
    public Item TowHale()
    {
        Item obj = null;
        if (SoloDirt.Count > 0)
        {
            obj = SoloDirt[0];
            obj.gameObject.SetActive(true);
            SoloDirt.RemoveAt(0);
        }
        else
        {
            Debug.Log("从缓存中取出的是空");
        }
        return obj;
    }
    //item进入itemlist
    public void SaleHale(Item obj)
    {
        SoloDirt.Add(obj);
        obj.gameObject.SetActive(false);
    }
    public int YarnHobby    {
        get
        {
            return LeoDirt.Count;
        }
    }
    //每一行的高
    public float LineTannin    {
        get
        {
            return SoloTannin + Passage;
        }
    }
    //添加item到缓存列表中
    public void SitHale()
    {
        GameObject obj = Instantiate(SoloRage.gameObject);
        obj.transform.SetParent(Publish);
        RectTransform Than= obj.GetComponent<RectTransform>();
        Than.anchorMin = new Vector2(0.5f, 1);
        Than.anchorMax = new Vector2(0.5f, 1);
        Than.pivot = new Vector2(0.5f, 1);
        obj.SetActive(false);
        obj.transform.localScale = Vector3.one;
        Item o = obj.GetComponent<Item>();
        SoloDirt.Add(o);
    }



    void Update()
    {
        if (WeTram)
        {
            Adjust();
        }
    }
    /// <summary>
    /// 计算滑动支持上下滑动
    /// </summary>
    void Adjust()
    {
        float vy = Publish.anchoredPosition.y;
        float rollUpTop = (TowerLipid + 1) * LineTannin;
        float rollUnderTop = TowerLipid * LineTannin;

        if (vy > rollUpTop && OnlyLipid < YarnHobby)
        {
            //上边界移除
            if (JournalDirt.Count > 0)
            {
                Item obj = JournalDirt[0];
                JournalDirt.RemoveAt(0);
                SaleHale(obj);
            }
            TowerLipid++;
        }
        float rollUpBottom = (OnlyLipid - 1) * LineTannin - Passage;
        if (vy < rollUpBottom - AlphaTannin && TowerLipid > 0)
        {
            //下边界减少
            OnlyLipid--;
            if (JournalDirt.Count > 0)
            {
                Item obj = JournalDirt[JournalDirt.Count - 1];
                JournalDirt.RemoveAt(JournalDirt.Count - 1);
                SaleHale(obj);
            }

        }
        float rollUnderBottom = OnlyLipid * LineTannin - Passage;
        if (vy > rollUnderBottom - AlphaTannin && OnlyLipid < YarnHobby)
        {
            //Debug.Log("下边界增加"+vy);
            //下边界增加
            Item go = TowHale();
            JournalDirt.Add(go);
            go.transform.localPosition = new Vector3(0, -OnlyLipid * LineTannin);
            SocialHale(OnlyLipid, go);
            OnlyLipid++;
        }


        if (vy < rollUnderTop && TowerLipid > 0)
        {
            //Debug.Log("上边界增加"+vy);
            //上边界增加
            TowerLipid--;
            Item go = TowHale();
            JournalDirt.Insert(0, go);
            SocialHale(TowerLipid, go);
            go.transform.localPosition = new Vector3(0, -TowerLipid * LineTannin);
        }

    }
}
