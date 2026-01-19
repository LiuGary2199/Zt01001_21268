using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickBall : MonoBehaviour, IPointerClickHandler
{
    // int Index = 0;
    // UGUI 点击到达时调用
    public void OnPointerClick(PointerEventData eventData)
    {

        float x = AdSceneManager.Instance.GetMousePos().x;
        ScoreWallTraffic.Instance.GeneKeaWall(x);
        //打点 关闭商店后行为
        CashOutManager.UseCustomer().SendEvent1304();
        //Index += 1;
        //if (Index >= 10)
        //{
        //    Index = 0;
        //    UITraffic.UseCustomer().LaneUIMovie(nameof(CalciumGarbIndus));
        //}
    }
    

   
}
