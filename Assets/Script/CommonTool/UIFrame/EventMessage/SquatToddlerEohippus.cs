/*
 *     主题： 事件触发监听      
 *    Description: 
 *           功能： 实现对于任何对象的监听处理。
 * 
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SquatToddlerEohippus : UnityEngine.EventSystems.EventTrigger
{
    public delegate void VoidDelegate(GameObject go);
    public VoidDelegate onMaker;
    public VoidDelegate UpThem;
    public VoidDelegate UpSaint;
    public VoidDelegate UpTour;
    public VoidDelegate UpOx;
    public VoidDelegate UpHeight;
    public VoidDelegate UpSocialHeight;

    /// <summary>
    /// 得到监听器组件
    /// </summary>
    /// <param name="go">监听的游戏对象</param>
    /// <returns></returns>
    public static SquatToddlerEohippus Use(GameObject go)
    {
        SquatToddlerEohippus listener = go.GetComponent<SquatToddlerEohippus>();
        if (listener == null)
        {
            listener = go.AddComponent<SquatToddlerEohippus>();
        }
        return listener;
    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        if (onMaker != null)
        {
            onMaker(gameObject);
        }
    }
    public override void OnPointerDown(PointerEventData eventData)
    {
        if (UpThem != null)
        {
            UpThem(gameObject);
        }
    }
    public override void OnPointerEnter(PointerEventData eventData)
    {
        if (UpSaint != null)
        {
            UpSaint(gameObject);
        }
    }
    public override void OnPointerExit(PointerEventData eventData)
    {
        if (UpTour != null)
        {
            UpTour(gameObject);
        }
    }
    public override void OnPointerUp(PointerEventData eventData)
    {
        if (UpOx != null)
        {
            UpOx(gameObject);
        }
    }
    public override void OnSelect(BaseEventData eventData)
    {
        if (UpHeight != null)
        {
            UpHeight(gameObject);
        }
    }
    public override void OnUpdateSelected(BaseEventData eventData)
    {
        if (UpSocialHeight != null)
        {
            UpSocialHeight(gameObject);
        }
    }
}
