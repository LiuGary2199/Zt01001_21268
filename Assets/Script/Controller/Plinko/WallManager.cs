// Project: Plinko
// FileName: WallManager.cs
// Author: AX
// CreateDate: 20230504
// CreateTime: 17:19
// Description:

using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;

public class WallManager : MonoBehaviour
{

    public int num;
    public float posY;
    public float space;
    
    public GameObject triangleL;
    public GameObject triangleR;
    public GameObject wallL;
    public GameObject wallR;

    private List<GameObject> leftWallObjs;
    private List<GameObject> rightWallObjs;

    private void Awake()
    {
    }

    private void Start()
    {
        InitObj();
    }


    private void InitObj()
    {
        leftWallObjs = new List<GameObject>();
        rightWallObjs = new List<GameObject>();
        for (int i = 0; i < num; i++)
        {
            GameObject angleObj = Instantiate(triangleL, wallL.transform);
            Vector3 pos = angleObj.transform.localPosition;
            if (CommonUtil.IsApple())
            {
                pos.x = -100;
            }
            pos.y = (i - (num - 1) / 2) * space + posY;
            angleObj.transform.localPosition = pos;
            angleObj.gameObject.SetActive(true);
            leftWallObjs.Add(angleObj);
        }

        for (int i = 0; i < num; i++)
        {
            GameObject angleObj = Instantiate(triangleR, wallR.transform);
            Vector3 pos = angleObj.transform.localPosition;
            if (CommonUtil.IsApple())
            {
                pos.x = 100;
            }
            pos.y = (i - (num - 1) / 2) * space + posY;
            angleObj.transform.localPosition = pos;
            angleObj.gameObject.SetActive(true);
            rightWallObjs.Add(angleObj);
        }
        RefreshWalls();
    }
    public void RefreshWalls()
    {
        if (!CommonUtil.IsApple())
        {
            return;
        }
        int[] leftX = new int[3] { -30, 20, 40 };
        int[] rightX = new int[3] { 30, -20, -40 };
        int[] weights = new int[3] { 50, 100, 150 };
        foreach (var obj in leftWallObjs)
        {
            int randomX = RandomUtil.GetWeightRandom(leftX, weights);
            obj.transform.DOLocalMoveX(randomX, 0.5f);
        }
        foreach (var obj in rightWallObjs)
        {
            int randomX = RandomUtil.GetWeightRandom(rightX, weights);
            obj.transform.DOLocalMoveX(randomX, 0.5f);
        }
    }

}