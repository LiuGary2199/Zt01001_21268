// Project: Plinko
// FileName: ClickAreaController.cs
// Author: AX
// CreateDate: 20230427
// CreateTime: 15:38
// Description:

using System;
using UnityEngine;

public class ClickAreaController : MonoBehaviour
{
    private void OnMouseOver()
    {

        if (Input.GetMouseButtonDown(0))
        {
            float x = Input.mousePosition.x;
            SteelBallManager.Instance.DropOneBall(x);

            //打点 关闭商店后行为
            CashOutManager.GetInstance().SendEvent1304();
        }
    }



}