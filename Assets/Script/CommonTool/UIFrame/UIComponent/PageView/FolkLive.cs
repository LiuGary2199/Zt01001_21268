/**
 * 
 * 左右滑动的页面视图
 * 
 * ***/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

public class FolkLive : MonoBehaviour,IBeginDragHandler,IEndDragHandler
{
[UnityEngine.Serialization.FormerlySerializedAs("rect")]    //scrollview
    public ScrollRect Than;
    //求出每页的临界角，页索引从0开始
    List<float> OreDirt= new List<float>();
[UnityEngine.Serialization.FormerlySerializedAs("isDrag")]    //是否拖拽结束
    public bool WeJust= false;
    bool stopRuin= true;
    //滑动的起始坐标  
    float AbsorbComplexity= 0;
    float TowerJustComplexity;
    float startTime = 0f;
[UnityEngine.Serialization.FormerlySerializedAs("smooting")]    //滑动速度  
    public float Inscribe= 1f;
[UnityEngine.Serialization.FormerlySerializedAs("sensitivity")]    public float Subtraction= 0.3f;
[UnityEngine.Serialization.FormerlySerializedAs("OnPageChange")]    //页面改变
    public Action<int> SoPageAstute;
    //当前页面下标
    int ItalianFolkLipid= -1;
    void Start()
    {
        Than = this.GetComponent<ScrollRect>();
        float horizontalLength = Than.content.rect.width - this.GetComponent<RectTransform>().rect.width;
        OreDirt.Add(0);
        for(int i = 1; i < Than.content.childCount - 1; i++)
        {
            OreDirt.Add(GetComponent<RectTransform>().rect.width * i / horizontalLength);
        }
        OreDirt.Add(1);
    }

    
    void Update()
    {
        if(!WeJust && !stopRuin)
        {
            startTime += Time.deltaTime;
            float t = startTime * Inscribe;
            Than.horizontalNormalizedPosition = Mathf.Lerp(Than.horizontalNormalizedPosition, AbsorbComplexity, t);
            if (t >= 1)
            {
                stopRuin = true;
            }
        }
        
    }
    /// <summary>
    /// 设置页面的index下标
    /// </summary>
    /// <param name="index"></param>
    void YewFolkLipid(int index)
    {
        if (ItalianFolkLipid != index)
        {
            ItalianFolkLipid = index;
            if (SoPageAstute != null)
            {
                SoPageAstute(index);
            }
        }
    }
    /// <summary>
    /// 开始拖拽
    /// </summary>
    /// <param name="eventData"></param>
    public void OnBeginDrag(PointerEventData eventData)
    {
        WeJust = true;
        TowerJustComplexity = Than.horizontalNormalizedPosition;
    }
    /// <summary>
    /// 拖拽结束
    /// </summary>
    /// <param name="eventData"></param>
    public void OnEndDrag(PointerEventData eventData)
    {
        float posX = Than.horizontalNormalizedPosition;
        posX += ((posX - TowerJustComplexity) * Subtraction);
        posX = posX < 1 ? posX : 1;
        posX = posX > 0 ? posX : 0;
        int index = 0;
        float offset = Mathf.Abs(OreDirt[index] - posX);
        for(int i = 0; i < OreDirt.Count; i++)
        {
            float temp = Mathf.Abs(OreDirt[i] - posX);
            if (temp < offset)
            {
                index = i;
                offset = temp;
            }
        }
        YewFolkLipid(index);
        AbsorbComplexity = OreDirt[index];
        WeJust = false;
        startTime = 0f;
        stopRuin = false;
    }
}
