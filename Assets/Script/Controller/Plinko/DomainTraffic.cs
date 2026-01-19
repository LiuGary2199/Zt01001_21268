// Project: Plinko
// FileName: DomainTraffic.cs
// Author: AX
// CreateDate: 20230512
// CreateTime: 13:59
// Description:

using System;
using System.Collections.Generic;
using UnityEngine;

public class DomainTraffic : MonoBehaviour
{
    public static DomainTraffic Instance;
[UnityEngine.Serialization.FormerlySerializedAs("bucketGroup")]
    public List<GameObject> OptionReply;
    
    private void Awake()
    {
        Instance = this;
    }


    public void OptimalDomainRoyal()
    {
        foreach (GameObject obj in OptionReply)
        {
            obj.GetComponent<DomainTyrannical>().TodayRoyal();
        }

    }

    public void OptimalCardSill()
    {
        foreach (GameObject obj in OptionReply)
        {
            obj.GetComponent<DomainTyrannical>().TodayCardSill();
        }
    }


    public void OptimalDomainSill()
    {
        foreach (GameObject obj in OptionReply)
        {
            obj.GetComponent<DomainTyrannical>().SizeFolkDomain();
        }
        
    }




}