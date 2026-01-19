// Project: Plinko
// FileName: PillarController.cs
// Author: AX
// CreateDate: 20230427
// CreateTime: 10:04
// Description:

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Lofelt.NiceVibrations;

public class PillarController : MonoBehaviour
{
    public float energy;

    public double rewardNum;

    public PillarObjType pillarObjType;

    public GameObject goldObj;
    public GameObject cashObj;
    public GameObject stoneObj;
    public GameObject bombObj;
    public GameObject divisionObj;
    public GameObject lotteryObj;
    public GameObject scratchObj;
    public List<GameObject> scoreObjs;
    private GameObject scoreObj;

    public GameObject FX_big;

    private PillarDataItem pillarDataItem;

    private bool stayFlag;

    private int healthTime;


    private void Start()
    {
        RefreshObj();
        StartCoroutine(waitTimeAction(0.3f, () => { }));
        healthTime = 20;
    }


    private void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(0))
        {
            float x = Input.mousePosition.x;
            SteelBallManager.Instance.DropOneBall(x);
        }
    }

    public void RefreshObj()
    {
        stayFlag = false;
        if (!CommonUtil.IsApple())
        {
            pillarObjType = PillarManager.Instance.GetPillarRandomObj();
            RefreshObjByType(pillarObjType);
        }
    }

    public void RefreshObjByType(PillarObjType type)
    {
        //if (CommonUtil.IsApple())
        //{
        //    type = PillarObjType.Gold;
        //}

        pillarDataItem = new PillarDataItem();

        if (!CommonUtil.IsApple())
        {
            if (PillarManager.Instance.holdPillarObjList.Contains(gameObject))
            {
                PillarManager.Instance.holdPillarObjList.Remove(gameObject);
            }
        }

        bombObj.transform.Find("Boom2").GetComponent<Image>().color = new Color(0.2f, 0.9f, 1);
        bombObj.GetComponent<Rotate>().dorotate = false;
        bombObj.transform.Find("Red").GetComponent<Image>().color = new Color(1, 0.08f, 0, 0);
        gameObject.transform.localScale = new Vector3(0, 0, 0);
        gameObject.SetActive(true);
        FX_big.SetActive(false);
        if (CommonUtil.IsApple())
        {
            gameObject.transform.DOScale(0.85f, 0.3f);
        }
        else
        {
            gameObject.transform.DOScale(1, 0.3f);
        }

        pillarObjType = type;
        pillarDataItem = NetInfoMgr.instance.GameData.pillar_data_dict[pillarObjType.ToString()];

        energy = pillarDataItem.hp;
        CloseIcon();
        ShowIcon();
    }

    public void CreateLittleGameObj(PillarObjType type)
    {
        if (CommonUtil.IsApple())
        {
            type = PillarObjType.Gold;
        }

        if (PillarManager.Instance.holdPillarObjList.Contains(gameObject))
        {
            PillarManager.Instance.holdPillarObjList.Remove(gameObject);
        }

        gameObject.transform.localScale = new Vector3(0, 0, 0);
        gameObject.SetActive(true);
        FX_big.SetActive(false);
        gameObject.transform.DOScale(1.5f, 0.3f);

        pillarObjType = type;
        energy = 1;
        CloseIcon();
        ShowIcon();
        PillarManager.Instance.littleGameObjList.Add(gameObject);
    }


    private void CloseIcon()
    {
        goldObj.gameObject.SetActive(false);
        cashObj.gameObject.SetActive(false);
        stoneObj.gameObject.SetActive(false);
        bombObj.gameObject.SetActive(false);
        divisionObj.gameObject.SetActive(false);
        lotteryObj.gameObject.SetActive(false);
        scratchObj.gameObject.SetActive(false);
        foreach (GameObject scoreObj in scoreObjs)
        {
            scoreObj.gameObject.SetActive(false);
        }
    }

    private void ShowIcon()
    {
        gameObject.GetComponent<CanvasGroup>().DOKill();
        gameObject.GetComponent<CanvasGroup>().alpha = 1f;
        switch (pillarObjType)
        {
            case PillarObjType.Gold:
                goldObj.gameObject.SetActive(true);
                break;
            case PillarObjType.Cash:
                cashObj.gameObject.SetActive(true);
                break;
            case PillarObjType.BigGold:
                goldObj.gameObject.SetActive(true);
                FX_big.SetActive(true);
                break;
            case PillarObjType.BigCash:
                cashObj.gameObject.SetActive(true);
                FX_big.SetActive(true);
                break;
            case PillarObjType.Stone:
                stoneObj.gameObject.SetActive(true);
                break;
            case PillarObjType.Bomb:
                bombObj.gameObject.SetActive(true);
                break;
            case PillarObjType.Division:
                divisionObj.gameObject.SetActive(true);
                break;
            case PillarObjType.Lottery:
                lotteryObj.gameObject.SetActive(true);
                break;
            case PillarObjType.Scratch:
                scratchObj.gameObject.SetActive(true);
                break;
            case PillarObjType.Score:
                {
                    int randomIndex = UnityEngine.Random.Range(0, scoreObjs.Count);
                    scoreObj = scoreObjs[randomIndex];
                    scoreObj.SetActive(true);
                    energy = randomIndex + 1;
                    scoreObj.transform.Find("Text").GetComponent<Text>().text = energy.ToString();
                    break;
                }
            default:
                goldObj.gameObject.SetActive(true);
                break;
        }
    }

    private void OnCollisionEnter2D(Collision2D obj)
    {
        PillarObjCollision(obj);
    }

    private void OnCollisionStay2D(Collision2D obj)
    {
        CollisionStay(obj);
    }

    public void CollisionStay(Collision2D obj)
    {
        if (pillarObjType == PillarObjType.Stone) return;
        if (obj.gameObject.name.Contains("BaseSteelBall"))
        {
            healthTime--;
            if (healthTime == 0)
            {
                PillarObjCollision(obj);
                healthTime = 20;
            }
        }
    }

    public void PillarObjCollision(Collision2D obj)
    {
        if (obj.gameObject.name.Contains("Triangle"))
        {
            gameObject.SetActive(false);
        }

        if (!obj.gameObject.name.Contains("BaseSteelBall")) return;

        MusicMgr.GetInstance().PlayEffect(MusicType.SceneMusic.sound_column_normal, 0.1f,
            () => { HapticPatterns.PlayPreset(HapticPatterns.PresetType.Selection); });

        switch (pillarObjType)
        {
            case PillarObjType.Stone:
                return;
            case PillarObjType.Gold:
                {
                    energy--;
                    rewardNum = pillarDataItem.reward_num * GameUtil.GetGoldMulti();
                    GamePanel.Instance.AddGold(rewardNum);
                    AnimationController.RewardNumShow(gameObject, rewardNum);

                    //透明度降低
                    gameObject.GetComponent<CanvasGroup>().DOFade(0.5f + 0.1f * energy, 0.2f);
                    //抖动动画
                    AnimationController.IconIdle(gameObject);
                    //粒子特效
                    GameObject FX_Ring = PlinkoManager.Instance.FX_StunGroup.GetComponent<PoolManager>().GetObject();
                    FX_Ring.transform.localScale = new Vector3(100, 100, 100);
                    FX_Ring.transform.position = gameObject.transform.position;
                    break;
                }
            case PillarObjType.BigGold:
                {
                    energy--;
                    //透明度降低
                    gameObject.GetComponent<CanvasGroup>()
                        .DOFade(0.4f + (float)energy / (float)pillarDataItem.hp * 0.6f, 0.2f);
                    rewardNum = pillarDataItem.reward_num * GameUtil.GetGoldMulti();
                    GamePanel.Instance.AddGold(rewardNum);
                    AnimationController.RewardNumShow(gameObject, rewardNum);

                    //抖动动画
                    AnimationController.IconIdle(gameObject);
                    //粒子特效
                    GameObject FX_Ring = PlinkoManager.Instance.FX_StunGroup.GetComponent<PoolManager>().GetObject();
                    FX_Ring.transform.localScale = new Vector3(100, 100, 100);
                    FX_Ring.transform.position = gameObject.transform.position;
                    break;
                }
            case PillarObjType.Cash:
                {
                    energy--;
                    double cashReward = pillarDataItem.reward_num * GameUtil.GetCashMulti();
                    rewardNum = Math.Round(cashReward, 2);
                    GamePanel.Instance.AddCash(rewardNum);
                    AnimationController.RewardNumShow(gameObject, rewardNum, 1);

                    //透明度降低
                    gameObject.GetComponent<CanvasGroup>()
                        .DOFade(0.4f + (float)energy / (float)pillarDataItem.hp * 0.6f, 0.2f);
                    //抖动动画
                    AnimationController.IconIdle(gameObject);
                    //粒子特效
                    GameObject FX_Ring = PlinkoManager.Instance.FX_StunGroup.GetComponent<PoolManager>().GetObject();
                    FX_Ring.transform.localScale = new Vector3(100, 100, 100);
                    FX_Ring.transform.position = gameObject.transform.position;
                    break;
                }
            case PillarObjType.BigCash:
                {
                    energy--;
                    double cashReward = pillarDataItem.reward_num * GameUtil.GetCashMulti();
                    rewardNum = Math.Round(cashReward, 2);
                    GamePanel.Instance.AddCash(rewardNum);
                    AnimationController.RewardNumShow(gameObject, rewardNum, 1);


                    //透明度降低
                    gameObject.GetComponent<CanvasGroup>()
                        .DOFade(0.4f + (float)energy / (float)pillarDataItem.hp * 0.6f, 0.2f);
                    //抖动动画
                    AnimationController.IconIdle(gameObject);
                    //粒子特效
                    GameObject FX_Ring = PlinkoManager.Instance.FX_StunGroup.GetComponent<PoolManager>().GetObject();
                    FX_Ring.transform.localScale = new Vector3(100, 100, 100);
                    FX_Ring.transform.position = gameObject.transform.position;
                    break;
                }
            case PillarObjType.Division:
                gameObject.GetComponent<CanvasGroup>().alpha = 1f;
                energy--;
                break;
            case PillarObjType.Bomb:
                energy--;
                gameObject.transform.DOScale(1 + (energy * -0.04f) + 0.4f, 0.3f).SetEase(Ease.OutBack);
                if (CommonUtil.IsApple())
                {
                    if (energy == 3)
                    {
                        bombObj.GetComponent<Rotate>().zha2.SetActive(true);
                    }
                    else if (energy == 2)
                    {
                        bombObj.GetComponent<Rotate>().zha2.SetActive(true);
                    }
                    else if (energy == 1)
                    {
                        bombObj.GetComponent<Rotate>().zha2.SetActive(true);
                    }
                }
                else
                {
                    // if (energy == 3)
                    // {
                    //     bombObj.GetComponent<Rotate>().Boom2.GetComponent<Image>().color = new Color(0.75f, 0.5f, 0.53f);
                    // }
                    // else if (energy == 2)
                    // {
                    //     bombObj.GetComponent<Rotate>().Boom2.GetComponent<Image>().color = new Color(0.80f, 0.37f, 0.33f);
                    // }
                    // else if (energy == 1)
                    // {
                    //     bombObj.GetComponent<Rotate>().Boom2.GetComponent<Image>().color = new Color(1f, 0.2f, 0.23f);
                    // }
                }
                //bombObj.GetComponent<Rotate>().Red.GetComponent<Image>().color = new Color(1, 0.08f, 0, 1 / energy);
                bombObj.GetComponent<Rotate>().dorotate = true;
                bombObj.GetComponent<Rotate>().rotateSpeed = 400 / energy;
                gameObject.GetComponent<CanvasGroup>().alpha = 1f;
                break;
            case PillarObjType.Lottery:
                energy--;
                break;
            case PillarObjType.Scratch:
                energy--;
                break;
            case PillarObjType.Score:
                {
                    energy--;
                    scoreObj.transform.Find("Text").GetComponent<Text>().text = energy.ToString();
                    //透明度降低
                    gameObject.GetComponent<CanvasGroup>().DOFade(0.5f + 0.1f * energy, 0.2f);
                    //抖动动画
                    AnimationController.IconIdle(gameObject);
                    //粒子特效
                    GameObject FX_Ring = PlinkoManager.Instance.FX_StunGroup.GetComponent<PoolManager>().GetObject();
                    FX_Ring.transform.localScale = new Vector3(100, 100, 100);
                    FX_Ring.transform.position = gameObject.transform.position;
                    break;
                }
        }


        if (energy != 0) return;
        switch (pillarObjType)
        {
            case PillarObjType.BigGold:
            case PillarObjType.BigCash:
                {
                    //FX_GoldFinish = PlinkoManager.Instance.FX_VFX_Buff_Cast.GetComponent<PoolManager>().GetObject();
                    //FX_GoldFinish.transform.localScale = new Vector3(80, 80, 80);
                    //FX_GoldFinish.transform.position = gameObject.transform.position;
                    break;
                }
            case PillarObjType.Bomb:
                {
                    MusicMgr.GetInstance().PlayEffect(MusicType.SceneMusic.sound_column_bomb);
                    GameObject FX_Bomb = PlinkoManager.Instance.FX_ExplosionRoundFire.GetComponent<PoolManager>()
                        .GetObject();
                    FX_Bomb.transform.localScale = new Vector3(80, 80, 80);
                    FX_Bomb.transform.position = gameObject.transform.position;
                    if (CommonUtil.IsApple())
                    {
                        PillarAppleManager.Instance.BombExp(transform);
                    }
                    else
                    {
                        PillarManager.Instance.BombExp(transform);
                    }
                    break;
                }
            case PillarObjType.Division:
                MusicMgr.GetInstance().PlayEffect(MusicType.SceneMusic.sound_column_division);
                BeDivision();
                break;
            case PillarObjType.Gold:
                break;
            case PillarObjType.Cash:
                break;
            case PillarObjType.Stone:
                break;
            case PillarObjType.Lottery:
                {
                    SlotManager.Instance.inLittleGame = true;
                    GameObject FX_GoldFinish =
                        PlinkoManager.Instance.FX_VFX_Buff_Cast.GetComponent<PoolManager>().GetObject();
                    FX_GoldFinish.transform.localScale = new Vector3(80, 80, 80);
                    FX_GoldFinish.transform.position = gameObject.transform.position;
                    AnimationController.ShowSpecialBall(MainManager.instance.UI_Z_Choujiang,
                    transform.position, () => { Invoke(nameof(LotteryAction), 0.2f); });
                    break;
                }
            case PillarObjType.Scratch:
                {
                    SlotManager.Instance.inLittleGame = true;
                    GameObject FX_GoldFinish =
                        PlinkoManager.Instance.FX_VFX_Buff_Cast.GetComponent<PoolManager>().GetObject();
                    FX_GoldFinish.transform.localScale = new Vector3(80, 80, 80);
                    FX_GoldFinish.transform.position = gameObject.transform.position;
                    AnimationController.ShowSpecialBall(MainManager.instance.UI_Z_POP, transform.position,
                        () => { Invoke(nameof(ScratchAction), 0.2f); });
                    break;
                }
            case PillarObjType.Score:
                PillarAppleManager.Instance.AddScore();
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        CLosePillarObj();
    }

    void LotteryAction()
    {
        if (FeverTimeManager.Instance.isFeverTime ||
            SteelBallManager.Instance.drop777BallList.Count > 0)
        {
            PillarManager.Instance.StartLittleGameTimeBar();
            return;
        }

        PlinkoManager.Instance.StopGame();
        MusicMgr.GetInstance().PlayEffect(MusicType.UIMusic.sound_smallgame_enter);
        UIManager.GetInstance().ShowUIForms(nameof(LottoPanel));
    }

    void ScratchAction()
    {
        if (FeverTimeManager.Instance.isFeverTime ||
            SteelBallManager.Instance.drop777BallList.Count > 0)
        {
            PillarManager.Instance.StartLittleGameTimeBar();
            return;
        }

        PlinkoManager.Instance.StopGame();
        MusicMgr.GetInstance().PlayEffect(MusicType.UIMusic.sound_smallgame_enter);
        UIManager.GetInstance().ShowUIForms(nameof(ScratchCardPanel));
    }


    IEnumerator waitTimeAction(float delay, Action action)
    {
        yield return new WaitForSeconds(delay);
        //Debug.Log("waitTimeAction");
        action();
    }

    public void CLosePillarObj()
    {
        FX_big.SetActive(false);
        gameObject.SetActive(false);
        if (CommonUtil.IsApple())
        {
            PillarAppleManager.Instance.ClosePillar();
        }
        else
        {
            PillarManager.Instance.AddHoldList(gameObject);
        }
    }

    public void BeBombing()
    {
        //GameObject FX_GoldFinish;
        switch (pillarObjType)
        {
            case PillarObjType.Division:
                MusicMgr.GetInstance().PlayEffect(MusicType.SceneMusic.sound_column_division);
                BeDivision();
                break;
            case PillarObjType.Gold:
            case PillarObjType.BigGold:
                {
                    double allGold = 0;
                    while (energy > 0)
                    {
                        energy--;
                        rewardNum = pillarDataItem.reward_num * GameUtil.GetGoldMulti();
                        GamePanel.Instance.AddGold(rewardNum);
                        allGold += rewardNum;
                    }

                    AnimationController.RewardNumShow(gameObject, allGold);
                    break;
                }
            case PillarObjType.Cash:
            case PillarObjType.BigCash:
                {
                    double allCash = 0;
                    while (energy > 0)
                    {
                        energy--;
                        double cashReward = pillarDataItem.reward_num * GameUtil.GetCashMulti();
                        rewardNum = Math.Round(cashReward, 2);
                        GamePanel.Instance.AddCash(rewardNum);
                        allCash += rewardNum;
                    }

                    AnimationController.RewardNumShow(gameObject, allCash, 1);
                    break;
                }
            case PillarObjType.Lottery:
                {
                    SlotManager.Instance.inLittleGame = true;
                    GameObject FX_GoldFinish =
                        PlinkoManager.Instance.FX_VFX_Buff_Cast.GetComponent<PoolManager>().GetObject();
                    FX_GoldFinish.transform.localScale = new Vector3(80, 80, 80);
                    FX_GoldFinish.transform.position = gameObject.transform.position;
                    Invoke(nameof(LotteryAction), 0.5f);
                    break;
                }
            case PillarObjType.Scratch:
                {
                    SlotManager.Instance.inLittleGame = true;
                    GameObject FX_GoldFinish =
                        PlinkoManager.Instance.FX_VFX_Buff_Cast.GetComponent<PoolManager>().GetObject();
                    FX_GoldFinish.transform.localScale = new Vector3(80, 80, 80);
                    FX_GoldFinish.transform.position = gameObject.transform.position;
                    Invoke(nameof(ScratchAction), 0.5f);
                    break;
                }
            case PillarObjType.Bomb:
                MusicMgr.GetInstance().PlayEffect(MusicType.SceneMusic.sound_column_bomb);
                // PillarManager.Instance.BombExp(transform);
                energy = 1;
                bombObj.GetComponent<Rotate>().Boom2.GetComponent<Image>().color = new Color(1f, 0.2f, 0.23f);

                bombObj.GetComponent<Rotate>().Red.GetComponent<Image>().color = new Color(1, 0.08f, 0, 1 / energy);
                bombObj.GetComponent<Rotate>().dorotate = true;
                bombObj.GetComponent<Rotate>().rotateSpeed = 400 / energy;
                break;
            case PillarObjType.Score:
                {
                    PillarAppleManager.Instance.AddScore();
                    break;
                }

        }

        if (pillarObjType != PillarObjType.Bomb)
        {
            CLosePillarObj();
        }
    }


    private void BeDivision()
    {
        GameObject FX_GoldFinish = PlinkoManager.Instance.FX_Hit_light.GetComponent<PoolManager>().GetObject();
        FX_GoldFinish.transform.localScale = new Vector3(40, 40, 40);
        FX_GoldFinish.transform.position = gameObject.transform.position;
        SteelBallManager.Instance.DivisionThreeBall(transform.position);
    }
}