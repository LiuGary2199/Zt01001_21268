// Project: Plinko
// FileName: HandAnmiController.cs
// Author: AX
// CreateDate: 20230526
// CreateTime: 15:19
// Description:

using System;
using DG.Tweening;
using UnityEngine;

    public class HandAnmiController : MonoBehaviour
    {
        public GameObject handImg;

        private void Start()
        {
            StartAnim();
        }

        private void StartAnim()
        {
           Sequence  handSeq = DOTween.Sequence();
           handSeq.Append(handImg.transform.DOLocalMoveY(25f, 0.3f)).SetEase(Ease.InSine);;
           handSeq.Append(handImg.transform.DOLocalMoveY(0f, 0.3f)).SetEase(Ease.InSine);;
           handSeq.SetLoops(-1);
           handSeq.Play();
        }

    }
