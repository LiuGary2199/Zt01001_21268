// Project: Plinko
// FileName: PromptPlantTyrannical.cs
// Author: AX
// CreateDate: 20230508
// CreateTime: 14:31
// Description:

using System;
using DG.Tweening;
using UnityEngine;

public class PromptPlantTyrannical : MonoBehaviour
{
    public static PromptPlantTyrannical Instance;
[UnityEngine.Serialization.FormerlySerializedAs("posY")]    public float OreY;
[UnityEngine.Serialization.FormerlySerializedAs("stoneRadius")]    public float ShaleRumble;
[UnityEngine.Serialization.FormerlySerializedAs("delayTime")]    public float GammaRace;    
[UnityEngine.Serialization.FormerlySerializedAs("moveTime")]    public float GermRace;
[UnityEngine.Serialization.FormerlySerializedAs("showChange")]    public float WearAstute;
[UnityEngine.Serialization.FormerlySerializedAs("movingFlog")]

    public bool GrainyBuck;

    private Sequence GrainyFen;

    private void Awake()
    {
        Instance = this;
        //delayTime = 2f;
    }

    private void Start()
    {
        Instance = this;
        transform.localPosition = new Vector3(-ShaleRumble, OreY, 0);
        PromptSea();
        OptimalPlant();
    }

    private void OnMouseOver()
    {
        
        if (Input.GetMouseButtonDown(0))
        {
            float x = Input.mousePosition.x;
           // ScoreWallTraffic.Instance.GeneKeaWall(x);
        }
    }
    
    public void DropPrompt()
    {
        GrainyBuck = false;
        GrainyFen.Pause();
    }

    public void ReWouldPrompt()
    {
        GrainyBuck = true;
        GrainyFen.Play();
    }

    private void PromptSea()
    {
        GrainyFen = DOTween.Sequence();
        GrainyFen.Append(transform.DOLocalMoveX(ShaleRumble, GermRace).SetEase(Ease.InOutCubic));
        GrainyFen.AppendInterval(GammaRace);
        GrainyFen.Append(transform.DOLocalMoveX(-ShaleRumble, GermRace).SetEase(Ease.InOutCubic));
        GrainyFen.AppendInterval(GammaRace);
        GrainyFen.SetLoops(-1);
        GrainyFen.Play();
    }



    public void OptimalPlant()
    {
        if (!EndingMine.SoAlong())
        {
            return;
        }
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(false);
        }

        if (JoinerMine.InFlavin(WearAstute))
        {
            // 有概率显示一个隔板
            int randomIndex = UnityEngine.Random.Range(0, transform.childCount);
            transform.GetChild(randomIndex).gameObject.SetActive(true);
        }
    }
}