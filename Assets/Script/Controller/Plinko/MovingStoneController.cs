// Project: Plinko
// FileName: MovingStoneController.cs
// Author: AX
// CreateDate: 20230508
// CreateTime: 14:31
// Description:

using System;
using DG.Tweening;
using UnityEngine;

public class MovingStoneController : MonoBehaviour
{
    public static MovingStoneController Instance;
    public float posY;
    public float stoneRadius;
    public float delayTime;    
    public float moveTime;
    public float showChange;


    public bool movingFlog;

    private Sequence movingSeq;

    private void Awake()
    {
        Instance = this;
        //delayTime = 2f;
    }

    private void Start()
    {
        Instance = this;
        transform.localPosition = new Vector3(-stoneRadius, posY, 0);
        MovingAct();
        RefreshStone();
    }

    private void OnMouseOver()
    {
        
        if (Input.GetMouseButtonDown(0))
        {
            float x = Input.mousePosition.x;
            SteelBallManager.Instance.DropOneBall(x);
        }
    }
    
    public void StopMoving()
    {
        movingFlog = false;
        movingSeq.Pause();
    }

    public void ReStartMoving()
    {
        movingFlog = true;
        movingSeq.Play();
    }

    private void MovingAct()
    {
        movingSeq = DOTween.Sequence();
        movingSeq.Append(transform.DOLocalMoveX(stoneRadius, moveTime).SetEase(Ease.InOutCubic));
        movingSeq.AppendInterval(delayTime);
        movingSeq.Append(transform.DOLocalMoveX(-stoneRadius, moveTime).SetEase(Ease.InOutCubic));
        movingSeq.AppendInterval(delayTime);
        movingSeq.SetLoops(-1);
        movingSeq.Play();
    }



    public void RefreshStone()
    {
        if (!CommonUtil.IsApple())
        {
            return;
        }
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }

        if (RandomUtil.InChance(showChange))
        {
            // 有概率显示一个隔板
            int randomIndex = UnityEngine.Random.Range(0, transform.childCount);
            transform.GetChild(randomIndex).gameObject.SetActive(true);
        }
    }
}