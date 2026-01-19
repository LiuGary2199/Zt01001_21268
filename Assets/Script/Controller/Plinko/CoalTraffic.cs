// Project: Plinko
// FileName: CoalTraffic.cs
// Author: AX
// CreateDate: 20230504
// CreateTime: 17:19
// Description:

using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;

public class CoalTraffic : MonoBehaviour
{

    public int num;
[UnityEngine.Serialization.FormerlySerializedAs("posY")]    public float OreY;
[UnityEngine.Serialization.FormerlySerializedAs("space")]    public float Zebra;
[UnityEngine.Serialization.FormerlySerializedAs("triangleL")]    
    public GameObject BachelorL;
[UnityEngine.Serialization.FormerlySerializedAs("triangleR")]    public GameObject BachelorR;
[UnityEngine.Serialization.FormerlySerializedAs("wallL")]    public GameObject HireL;
[UnityEngine.Serialization.FormerlySerializedAs("wallR")]    public GameObject HireR;

    private List<GameObject> MassCoalBust;
    private List<GameObject> RealmCoalBust;

    private void Awake()
    {
    }

    private void Start()
    {
        SizeToo();
    }


    private void SizeToo()
    {
        MassCoalBust = new List<GameObject>();
        RealmCoalBust = new List<GameObject>();
        for (int i = 0; i < num; i++)
        {
            GameObject angleObj = Instantiate(BachelorL, HireL.transform);
            Vector3 pos = angleObj.transform.localPosition;
            if (EndingMine.SoAlong())
            {
                pos.x = -100;
            }
            pos.y = (i - (num - 1) / 2) * Zebra + OreY;
            angleObj.transform.localPosition = pos;
            angleObj.gameObject.SetActive(true);
            MassCoalBust.Add(angleObj);
        }

        for (int i = 0; i < num; i++)
        {
            GameObject angleObj = Instantiate(BachelorR, HireR.transform);
            Vector3 pos = angleObj.transform.localPosition;
            if (EndingMine.SoAlong())
            {
                pos.x = 100;
            }
            pos.y = (i - (num - 1) / 2) * Zebra + OreY;
            angleObj.transform.localPosition = pos;
            angleObj.gameObject.SetActive(true);
            RealmCoalBust.Add(angleObj);
        }
        OptimalNaked();
    }
    public void OptimalNaked()
    {
        if (!EndingMine.SoAlong())
        {
            return;
        }
        int[] leftX = new int[3] { -30, 20, 40 };
        int[] rightX = new int[3] { 30, -20, -40 };
        int[] weights = new int[3] { 50, 100, 150 };
        foreach (var obj in MassCoalBust)
        {
            int randomX = JoinerMine.UseResistJoiner(leftX, weights);
            obj.transform.DOLocalMoveX(randomX, 0.5f);
        }
        foreach (var obj in RealmCoalBust)
        {
            int randomX = JoinerMine.UseResistJoiner(rightX, weights);
            obj.transform.DOLocalMoveX(randomX, 0.5f);
        }
    }

}