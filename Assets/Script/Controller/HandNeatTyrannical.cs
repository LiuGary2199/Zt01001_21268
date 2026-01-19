// Project: Plinko
// FileName: HandNeatTyrannical.cs
// Author: AX
// CreateDate: 20230526
// CreateTime: 15:19
// Description:

using System;
using DG.Tweening;
using UnityEngine;

    public class HandNeatTyrannical : MonoBehaviour
    {
[UnityEngine.Serialization.FormerlySerializedAs("handImg")]        public GameObject CuteDew;

        private void Start()
        {
            WouldInch();
        }

        private void WouldInch()
        {
           Sequence  handSeq = DOTween.Sequence();
           handSeq.Append(CuteDew.transform.DOLocalMoveY(25f, 0.3f)).SetEase(Ease.InSine);;
           handSeq.Append(CuteDew.transform.DOLocalMoveY(0f, 0.3f)).SetEase(Ease.InSine);;
           handSeq.SetLoops(-1);
           handSeq.Play();
        }

    }
