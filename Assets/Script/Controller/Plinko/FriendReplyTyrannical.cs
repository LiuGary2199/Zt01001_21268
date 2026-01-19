// Project: Plinko
// FileName: FriendReplyTyrannical.cs
// Author: AX
// CreateDate: 20230427
// CreateTime: 11:03
// Description:

using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class FriendReplyTyrannical : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("basePillarObj")]    public GameObject HourFriendToo;
[UnityEngine.Serialization.FormerlySerializedAs("pillarObjList")]
    public List<GameObject> TundraTooDirt;
[UnityEngine.Serialization.FormerlySerializedAs("space")]
    public float Zebra;
[UnityEngine.Serialization.FormerlySerializedAs("objNum")]
    public float ActCry;
[UnityEngine.Serialization.FormerlySerializedAs("objScale")]
    public float ActCheap;
[UnityEngine.Serialization.FormerlySerializedAs("groupId")]
    public int groupHe;

    public void SizeReplyYarn()
    {
        ArgonToo();
        GoldenGetReply();
    }


    private void ArgonToo()
    {
        if (transform.childCount <= 0) return;
        for (int i = 0; i < transform.childCount; i++)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }

    // 创建立柱
    private void GoldenGetReply()
    {
        for (int i = 0; i < ActCry; i++)
        {
            GameObject pillarObj = Instantiate(HourFriendToo, transform);
            Vector3 pos = new Vector3();
            pos.x = (i - (ActCry - 1) / 2) * Zebra;
            Vector3 thisScale = pillarObj.transform.localScale;
            pillarObj.transform.localScale = thisScale * ActCheap;
            pillarObj.transform.localPosition = pos;
            TundraTooDirt.Add(pillarObj);
            FriendTraffic.Instance.LeoFriendTooDirt.Add(pillarObj);
            if (groupHe <= 3)
            {
                FriendTraffic.Instance.MinerFriendTooDirt.Add(pillarObj);
            }
        }
    }


    public void HeRuinSea(int direct)
    {
        GoldenSea(direct);
    }

    private void GoldenSea(int direct)
    {
        if (BefitRaceTraffic.Instance.WeBefitRace)
        {
            if (direct > 0)
            {
                Vector3 firstPos = TundraTooDirt[0].transform.localPosition;
                for (int i = 0; i < TundraTooDirt.Count - 1; i++)
                {
                    GameObject obj = TundraTooDirt[i];
                    float x = obj.transform.localPosition.x;
                    obj.transform.DOLocalMoveX(x + direct * Zebra, 2f).SetEase(Ease.Linear);
                }


                GameObject lastObj = TundraTooDirt[TundraTooDirt.Count - 1].gameObject;

                TundraTooDirt.Remove(lastObj);
                TundraTooDirt.Insert(0, lastObj);

                lastObj.transform.DOLocalMoveX(lastObj.transform.localPosition.x + direct * Zebra, 2f)
                    .SetEase(Ease.Linear).OnComplete(() =>
                    {
                        FriendTraffic.Instance.TodayKeaFriendToo(lastObj.GetComponent<FriendTyrannical>()
                            .TundraTooSill);
                        lastObj.gameObject.SetActive(false);
                        lastObj.transform.localPosition = firstPos;
                        lastObj.GetComponent<FriendTyrannical>().OptimalToo();
                        GoldenSea(direct);
                    });
            }
            else
            {
                Vector3 lastPos = TundraTooDirt[TundraTooDirt.Count - 1].transform.localPosition;
                for (int i = 1; i < TundraTooDirt.Count; i++)
                {
                    GameObject obj = TundraTooDirt[i];
                    float x = obj.transform.localPosition.x;
                    obj.transform.DOLocalMoveX(x + direct * Zebra, 2f).SetEase(Ease.Linear);
                }


                GameObject firstObj = TundraTooDirt[0].gameObject;

                TundraTooDirt.Remove(firstObj);
                TundraTooDirt.Add(firstObj);

                firstObj.transform.DOLocalMoveX(firstObj.transform.localPosition.x + direct * Zebra, 2f)
                    .SetEase(Ease.Linear).OnComplete(() =>
                    {
                        FriendTraffic.Instance.TodayKeaFriendToo(
                            firstObj.GetComponent<FriendTyrannical>().TundraTooSill);
                        firstObj.gameObject.SetActive(false);
                        firstObj.transform.localPosition = lastPos;
                        firstObj.GetComponent<FriendTyrannical>().OptimalToo();
                        GoldenSea(direct);
                    });
            }
        }
    }
}