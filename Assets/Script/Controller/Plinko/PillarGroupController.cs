// Project: Plinko
// FileName: PillarGroupController.cs
// Author: AX
// CreateDate: 20230427
// CreateTime: 11:03
// Description:

using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class PillarGroupController : MonoBehaviour
{
    public GameObject basePillarObj;

    public List<GameObject> pillarObjList;

    public float space;

    public float objNum;

    public float objScale;

    public int groupId;

    public void InitGroupData()
    {
        ClearObj();
        CreateRodGroup();
    }


    private void ClearObj()
    {
        if (transform.childCount <= 0) return;
        for (int i = 0; i < transform.childCount; i++)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }

    // 创建立柱
    private void CreateRodGroup()
    {
        for (int i = 0; i < objNum; i++)
        {
            GameObject pillarObj = Instantiate(basePillarObj, transform);
            Vector3 pos = new Vector3();
            pos.x = (i - (objNum - 1) / 2) * space;
            Vector3 thisScale = pillarObj.transform.localScale;
            pillarObj.transform.localScale = thisScale * objScale;
            pillarObj.transform.localPosition = pos;
            pillarObjList.Add(pillarObj);
            PillarManager.Instance.allPillarObjList.Add(pillarObj);
            if (groupId <= 3)
            {
                PillarManager.Instance.underPillarObjList.Add(pillarObj);
            }
        }
    }


    public void DoMoveAct(int direct)
    {
        CreateAct(direct);
    }

    private void CreateAct(int direct)
    {
        if (FeverTimeManager.Instance.isFeverTime)
        {
            if (direct > 0)
            {
                Vector3 firstPos = pillarObjList[0].transform.localPosition;
                for (int i = 0; i < pillarObjList.Count - 1; i++)
                {
                    GameObject obj = pillarObjList[i];
                    float x = obj.transform.localPosition.x;
                    obj.transform.DOLocalMoveX(x + direct * space, 2f).SetEase(Ease.Linear);
                }


                GameObject lastObj = pillarObjList[pillarObjList.Count - 1].gameObject;

                pillarObjList.Remove(lastObj);
                pillarObjList.Insert(0, lastObj);

                lastObj.transform.DOLocalMoveX(lastObj.transform.localPosition.x + direct * space, 2f)
                    .SetEase(Ease.Linear).OnComplete(() =>
                    {
                        PillarManager.Instance.CloseOnePillarObj(lastObj.GetComponent<PillarController>()
                            .pillarObjType);
                        lastObj.gameObject.SetActive(false);
                        lastObj.transform.localPosition = firstPos;
                        lastObj.GetComponent<PillarController>().RefreshObj();
                        CreateAct(direct);
                    });
            }
            else
            {
                Vector3 lastPos = pillarObjList[pillarObjList.Count - 1].transform.localPosition;
                for (int i = 1; i < pillarObjList.Count; i++)
                {
                    GameObject obj = pillarObjList[i];
                    float x = obj.transform.localPosition.x;
                    obj.transform.DOLocalMoveX(x + direct * space, 2f).SetEase(Ease.Linear);
                }


                GameObject firstObj = pillarObjList[0].gameObject;

                pillarObjList.Remove(firstObj);
                pillarObjList.Add(firstObj);

                firstObj.transform.DOLocalMoveX(firstObj.transform.localPosition.x + direct * space, 2f)
                    .SetEase(Ease.Linear).OnComplete(() =>
                    {
                        PillarManager.Instance.CloseOnePillarObj(
                            firstObj.GetComponent<PillarController>().pillarObjType);
                        firstObj.gameObject.SetActive(false);
                        firstObj.transform.localPosition = lastPos;
                        firstObj.GetComponent<PillarController>().RefreshObj();
                        CreateAct(direct);
                    });
            }
        }
    }
}