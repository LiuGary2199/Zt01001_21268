// Project: Plinko
// FileName: SteelBallController.cs
// Author: AX
// CreateDate: 20230427
// CreateTime: 10:02
// Description:

using System;
using UnityEngine;

public class SteelBallController : MonoBehaviour
{
    private void OnDestroy()
    {
        if (SteelBallManager.Instance.drop777BallList.Contains(gameObject))
        {
            SteelBallManager.Instance.drop777BallList.Remove(gameObject);
            SteelBallManager.Instance.Check777Finish();
        }
        
    }
}