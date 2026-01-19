// Project: Plinko
// FileName: ScoreWallTyrannical.cs
// Author: AX
// CreateDate: 20230427
// CreateTime: 10:02
// Description:

using System;
using UnityEngine;

public class ScoreWallTyrannical : MonoBehaviour
{
    private void OnDestroy()
    {
        if (ScoreWallTraffic.Instance.Fair777WallDirt.Contains(gameObject))
        {
            ScoreWallTraffic.Instance.Fair777WallDirt.Remove(gameObject);
            ScoreWallTraffic.Instance.Stony777Revolt();
        }
        
    }
}