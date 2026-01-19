using DG.Tweening;
using Lofelt.NiceVibrations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BucketAppleController : MonoBehaviour
{
    public float delayTime;
    public float moveTime;
    public float stoneRadius;
    private Sequence movingSeq;

    // Start is called before the first frame update
    void Start()
    {
        MovingAct();
    }

    public void StopMoving()
    {
        movingSeq.Pause();
    }

    public void ReStartMoving()
    {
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


    private void OnTriggerEnter2D(Collider2D ballObj)
    {
        GameObject FX_inBox = Instantiate(MainManager.instance.backlight_coin_drop, gameObject.transform);

        MusicMgr.GetInstance().PlayEffect(MusicType.SceneMusic.sound_enter_box);
        HapticPatterns.PlayPreset(HapticPatterns.PresetType.Selection);
        FeverTimeManager.Instance.AddFeverBall();
        GamePanel.Instance.AddGoldenPigNum();
        Destroy(ballObj.gameObject);
        SteelBallManager.Instance.AddOneSteelBall();
    }
}
