// Project: Plinko
// FileName: MakerFateTyrannical.cs
// Author: AX
// CreateDate: 20230427
// CreateTime: 15:38
// Description:

using System;
using UnityEngine;

public class MakerFateTyrannical : MonoBehaviour
{
    //public int Index = 0;
    private void OnMouseOver()
    {

        //if (Input.GetMouseButtonDown(0))
        if (AdSceneManager.Instance.GetMouseButtonDown(0))
        {
           // float x = Input.mousePosition.x;
            float x = AdSceneManager.Instance.GetMousePos().x;
            //ScoreWallTraffic.Instance.GeneKeaWall(x);

            //打点 关闭商店后行为
            CashOutManager.UseCustomer().SendEvent1304();
           // Index += 1;
        }
        //if (Index >= 10)
        //{
        //    Index = 0;
        //    UITraffic.UseCustomer().LaneUIMovie(nameof(CalciumGarbIndus));
        //}
    }



}