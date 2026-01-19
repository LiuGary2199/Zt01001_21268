// Project: Plinko
// FileName: BucketManager.cs
// Author: AX
// CreateDate: 20230512
// CreateTime: 13:59
// Description:

using System;
using System.Collections.Generic;
using UnityEngine;

public class BucketManager : MonoBehaviour
{
    public static BucketManager Instance;

    public List<GameObject> bucketGroup;
    
    private void Awake()
    {
        Instance = this;
    }


    public void RefreshBucketLight()
    {
        foreach (GameObject obj in bucketGroup)
        {
            obj.GetComponent<BucketController>().CloseLight();
        }

    }

    public void RefreshSaveType()
    {
        foreach (GameObject obj in bucketGroup)
        {
            obj.GetComponent<BucketController>().CloseSaveType();
        }
    }


    public void RefreshBucketType()
    {
        foreach (GameObject obj in bucketGroup)
        {
            obj.GetComponent<BucketController>().InitCashBucket();
        }
        
    }




}