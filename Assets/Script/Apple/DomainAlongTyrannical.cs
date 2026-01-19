using DG.Tweening;
using Lofelt.NiceVibrations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DomainAlongTyrannical : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("delayTime")]    public float GammaRace;
[UnityEngine.Serialization.FormerlySerializedAs("moveTime")]    public float GermRace;
[UnityEngine.Serialization.FormerlySerializedAs("stoneRadius")]    public float ShaleRumble;
    private Sequence GrainyFen;

    // Start is called before the first frame update
    void Start()
    {
        PromptSea();
    }

    public void DropPrompt()
    {
        GrainyFen.Pause();
    }

    public void ReWouldPrompt()
    {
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


    private void OnTriggerEnter2D(Collider2D ballObj)
    {
        GameObject FX_inBox = Instantiate(LikeTraffic.instance.Workforce_Holy_Fair, gameObject.transform);

        SuiteDon.UseCustomer().HissRatify(SuiteSill.SceneMusic.sound_enter_box);
        HapticPatterns.PlayPreset(HapticPatterns.PresetType.Selection);
        BefitRaceTraffic.Instance.SitBefitWall();
        FactIndus.Instance.SitAnimalGinCry();
        Destroy(ballObj.gameObject);
        ScoreWallTraffic.Instance.SitKeaScoreWall();
    }
}
