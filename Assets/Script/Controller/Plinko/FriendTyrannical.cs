// Project: Plinko
// FileName: FriendTyrannical.cs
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

public class FriendTyrannical : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("energy")]    public float Clench;
[UnityEngine.Serialization.FormerlySerializedAs("rewardNum")]
    public double MandanCry;
[UnityEngine.Serialization.FormerlySerializedAs("pillarObjType")]
    public PillarObjType TundraTooSill;
[UnityEngine.Serialization.FormerlySerializedAs("goldObj")]
    public GameObject ToneToo;
[UnityEngine.Serialization.FormerlySerializedAs("cashObj")]    public GameObject ShipToo;
[UnityEngine.Serialization.FormerlySerializedAs("stoneObj")]    public GameObject ShaleToo;
[UnityEngine.Serialization.FormerlySerializedAs("bombObj")]    public GameObject BengToo;
[UnityEngine.Serialization.FormerlySerializedAs("divisionObj")]    public GameObject TemporalToo;
[UnityEngine.Serialization.FormerlySerializedAs("lotteryObj")]    public GameObject ThermalToo;
[UnityEngine.Serialization.FormerlySerializedAs("scratchObj")]    public GameObject StorageToo;
[UnityEngine.Serialization.FormerlySerializedAs("scoreObjs")]    public List<GameObject> BouleBust;
    private GameObject BouleToo;
[UnityEngine.Serialization.FormerlySerializedAs("FX_big")]
    public GameObject FX_Arc;

    private PillarDataItem TundraYarnHale;

    private bool CyanFeed;

    private int VacuumRace;


    private void Start()
    {
        OptimalToo();
        StartCoroutine(FameRaceTimely(0.3f, () => { }));
        VacuumRace = 20;
    }


    private void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(0))
        {
            float x = Input.mousePosition.x;
          //  ScoreWallTraffic.Instance.GeneKeaWall(x);
        }
    }

    public void OptimalToo()
    {
        CyanFeed = false;
        if (!EndingMine.SoAlong())
        {
            TundraTooSill = FriendTraffic.Instance.UseFriendJoinerToo();
            OptimalTooOfSill(TundraTooSill);
        }
    }

    public void OptimalTooOfSill(PillarObjType type)
    {
        //if (EndingMine.IsApple())
        //{
        //    type = PillarObjType.Gold;
        //}

        TundraYarnHale = new PillarDataItem();

        if (!EndingMine.SoAlong())
        {
            if (FriendTraffic.Instance.holdFriendTooDirt.Contains(gameObject))
            {
                FriendTraffic.Instance.holdFriendTooDirt.Remove(gameObject);
            }
        }

        BengToo.transform.Find("Boom2").GetComponent<Image>().color = new Color(0.2f, 0.9f, 1);
        BengToo.GetComponent<Except>().Variance = false;
        BengToo.transform.Find("Red").GetComponent<Image>().color = new Color(1, 0.08f, 0, 0);
        gameObject.transform.localScale = new Vector3(0, 0, 0);
        gameObject.SetActive(true);
        FX_Arc.SetActive(false);
        if (EndingMine.SoAlong())
        {
            gameObject.transform.DOScale(0.85f, 0.3f);
        }
        else
        {
            gameObject.transform.DOScale(1, 0.3f);
        }

        TundraTooSill = type;
        TundraYarnHale = LagFlowDon.instance.FactYarn.pillar_data_dict[TundraTooSill.ToString()];

        Clench = TundraYarnHale.hp;
        TodayBeef();
        LaneBeef();
    }

    public void GoldenMagnetFactToo(PillarObjType type)
    {
        if (EndingMine.SoAlong())
        {
            type = PillarObjType.Gold;
        }

        if (FriendTraffic.Instance.holdFriendTooDirt.Contains(gameObject))
        {
            FriendTraffic.Instance.holdFriendTooDirt.Remove(gameObject);
        }

        gameObject.transform.localScale = new Vector3(0, 0, 0);
        gameObject.SetActive(true);
        FX_Arc.SetActive(false);
        gameObject.transform.DOScale(1.5f, 0.3f);

        TundraTooSill = type;
        Clench = 1;
        TodayBeef();
        LaneBeef();
        FriendTraffic.Instance.FinishFactTooDirt.Add(gameObject);
    }


    private void TodayBeef()
    {
        ToneToo.gameObject.SetActive(false);
        ShipToo.gameObject.SetActive(false);
        ShaleToo.gameObject.SetActive(false);
        BengToo.gameObject.SetActive(false);
        TemporalToo.gameObject.SetActive(false);
        ThermalToo.gameObject.SetActive(false);
        StorageToo.gameObject.SetActive(false);
        foreach (GameObject scoreObj in BouleBust)
        {
            scoreObj.gameObject.SetActive(false);
        }
    }

    private void LaneBeef()
    {
        gameObject.GetComponent<CanvasGroup>().DOKill();
        gameObject.GetComponent<CanvasGroup>().alpha = 1f;
        switch (TundraTooSill)
        {
            case PillarObjType.Gold:
                ToneToo.gameObject.SetActive(true);
                break;
            case PillarObjType.Cash:
                ShipToo.gameObject.SetActive(true);
                break;
            case PillarObjType.BigGold:
                ToneToo.gameObject.SetActive(true);
                FX_Arc.SetActive(true);
                break;
            case PillarObjType.BigCash:
                ShipToo.gameObject.SetActive(true);
                FX_Arc.SetActive(true);
                break;
            case PillarObjType.Stone:
                ShaleToo.gameObject.SetActive(true);
                break;
            case PillarObjType.Bomb:
                BengToo.gameObject.SetActive(true);
                break;
            case PillarObjType.Division:
                TemporalToo.gameObject.SetActive(true);
                break;
            case PillarObjType.Lottery:
                ThermalToo.gameObject.SetActive(true);
                break;
            case PillarObjType.Scratch:
                StorageToo.gameObject.SetActive(true);
                break;
            case PillarObjType.Score:
                {
                    int randomIndex = UnityEngine.Random.Range(0, BouleBust.Count);
                    BouleToo = BouleBust[randomIndex];
                    BouleToo.SetActive(true);
                    Clench = randomIndex + 1;
                    BouleToo.transform.Find("Text").GetComponent<Text>().text = Clench.ToString();
                    break;
                }
            default:
                ToneToo.gameObject.SetActive(true);
                break;
        }
    }

    private void OnCollisionEnter2D(Collision2D obj)
    {
        FriendTooLivestock(obj);
    }

    private void OnCollisionStay2D(Collision2D obj)
    {
        LivestockStar(obj);
    }

    public void LivestockStar(Collision2D obj)
    {
        if (TundraTooSill == PillarObjType.Stone) return;
        if (obj.gameObject.name.Contains("DietScoreWall"))
        {
            VacuumRace--;
            if (VacuumRace == 0)
            {
                FriendTooLivestock(obj);
                VacuumRace = 20;
            }
        }
    }

    public void FriendTooLivestock(Collision2D obj)
    {
        if (obj.gameObject.name.Contains("Triangle"))
        {
            gameObject.SetActive(false);
        }

        if (!obj.gameObject.name.Contains("DietScoreWall")) return;

        SuiteDon.UseCustomer().HissRatify(SuiteSill.SceneMusic.sound_column_normal, 0.1f,
            () => { HapticPatterns.PlayPreset(HapticPatterns.PresetType.Selection); });

        switch (TundraTooSill)
        {
            case PillarObjType.Stone:
                return;
            case PillarObjType.Gold:
                {
                    Clench--;
                    MandanCry = TundraYarnHale.reward_num * GameUtil.GetGoldMulti();
                    FactIndus.Instance.SitPrey(MandanCry);
                    GoldsmithTyrannical.EnrichCryLane(gameObject, MandanCry);

                    //透明度降低
                    gameObject.GetComponent<CanvasGroup>().DOFade(0.5f + 0.1f * Clench, 0.2f);
                    //抖动动画
                    GoldsmithTyrannical.BeefCoat(gameObject);
                    //粒子特效
                    GameObject FX_Ring = ThreadTraffic.Instance.FX_WhomReply.GetComponent<BardTraffic>().UseFrisky();
                    FX_Ring.transform.localScale = new Vector3(100, 100, 100);
                    FX_Ring.transform.position = gameObject.transform.position;
                    break;
                }
            case PillarObjType.BigGold:
                {
                    Clench--;
                    //透明度降低
                    gameObject.GetComponent<CanvasGroup>()
                        .DOFade(0.4f + (float)Clench / (float)TundraYarnHale.hp * 0.6f, 0.2f);
                    MandanCry = TundraYarnHale.reward_num * GameUtil.GetGoldMulti();
                    FactIndus.Instance.SitPrey(MandanCry);
                    GoldsmithTyrannical.EnrichCryLane(gameObject, MandanCry);

                    //抖动动画
                    GoldsmithTyrannical.BeefCoat(gameObject);
                    //粒子特效
                    GameObject FX_Ring = ThreadTraffic.Instance.FX_WhomReply.GetComponent<BardTraffic>().UseFrisky();
                    FX_Ring.transform.localScale = new Vector3(100, 100, 100);
                    FX_Ring.transform.position = gameObject.transform.position;
                    break;
                }
            case PillarObjType.Cash:
                {
                    Clench--;
                    double cashReward = TundraYarnHale.reward_num * GameUtil.GetCashMulti();
                    MandanCry = Math.Round(cashReward, 2);
                    FactIndus.Instance.SitFolk(MandanCry);
                    GoldsmithTyrannical.EnrichCryLane(gameObject, MandanCry, 1);

                    //透明度降低
                    gameObject.GetComponent<CanvasGroup>()
                        .DOFade(0.4f + (float)Clench / (float)TundraYarnHale.hp * 0.6f, 0.2f);
                    //抖动动画
                    GoldsmithTyrannical.BeefCoat(gameObject);
                    //粒子特效
                    GameObject FX_Ring = ThreadTraffic.Instance.FX_WhomReply.GetComponent<BardTraffic>().UseFrisky();
                    FX_Ring.transform.localScale = new Vector3(100, 100, 100);
                    FX_Ring.transform.position = gameObject.transform.position;
                    break;
                }
            case PillarObjType.BigCash:
                {
                    Clench--;
                    double cashReward = TundraYarnHale.reward_num * GameUtil.GetCashMulti();
                    MandanCry = Math.Round(cashReward, 2);
                    FactIndus.Instance.SitFolk(MandanCry);
                    GoldsmithTyrannical.EnrichCryLane(gameObject, MandanCry, 1);


                    //透明度降低
                    gameObject.GetComponent<CanvasGroup>()
                        .DOFade(0.4f + (float)Clench / (float)TundraYarnHale.hp * 0.6f, 0.2f);
                    //抖动动画
                    GoldsmithTyrannical.BeefCoat(gameObject);
                    //粒子特效
                    GameObject FX_Ring = ThreadTraffic.Instance.FX_WhomReply.GetComponent<BardTraffic>().UseFrisky();
                    FX_Ring.transform.localScale = new Vector3(100, 100, 100);
                    FX_Ring.transform.position = gameObject.transform.position;
                    break;
                }
            case PillarObjType.Division:
                gameObject.GetComponent<CanvasGroup>().alpha = 1f;
                Clench--;
                break;
            case PillarObjType.Bomb:
                Clench--;
                gameObject.transform.DOScale(1 + (Clench * -0.04f) + 0.4f, 0.3f).SetEase(Ease.OutBack);
                if (EndingMine.SoAlong())
                {
                    if (Clench == 3)
                    {
                        BengToo.GetComponent<Except>().Bow2.SetActive(true);
                    }
                    else if (Clench == 2)
                    {
                        BengToo.GetComponent<Except>().Bow2.SetActive(true);
                    }
                    else if (Clench == 1)
                    {
                        BengToo.GetComponent<Except>().Bow2.SetActive(true);
                    }
                }
                else
                {
                    // if (energy == 3)
                    // {
                    //     bombObj.GetComponent<Except>().Boom2.GetComponent<Image>().color = new Color(0.75f, 0.5f, 0.53f);
                    // }
                    // else if (energy == 2)
                    // {
                    //     bombObj.GetComponent<Except>().Boom2.GetComponent<Image>().color = new Color(0.80f, 0.37f, 0.33f);
                    // }
                    // else if (energy == 1)
                    // {
                    //     bombObj.GetComponent<Except>().Boom2.GetComponent<Image>().color = new Color(1f, 0.2f, 0.23f);
                    // }
                }
                //bombObj.GetComponent<Except>().Red.GetComponent<Image>().color = new Color(1, 0.08f, 0, 1 / energy);
                BengToo.GetComponent<Except>().Variance = true;
                BengToo.GetComponent<Except>().BelongStout = 400 / Clench;
                gameObject.GetComponent<CanvasGroup>().alpha = 1f;
                break;
            case PillarObjType.Lottery:
                Clench--;
                break;
            case PillarObjType.Scratch:
                Clench--;
                break;
            case PillarObjType.Score:
                {
                    Clench--;
                    BouleToo.transform.Find("Text").GetComponent<Text>().text = Clench.ToString();
                    //透明度降低
                    gameObject.GetComponent<CanvasGroup>().DOFade(0.5f + 0.1f * Clench, 0.2f);
                    //抖动动画
                    GoldsmithTyrannical.BeefCoat(gameObject);
                    //粒子特效
                    GameObject FX_Ring = ThreadTraffic.Instance.FX_WhomReply.GetComponent<BardTraffic>().UseFrisky();
                    FX_Ring.transform.localScale = new Vector3(100, 100, 100);
                    FX_Ring.transform.position = gameObject.transform.position;
                    break;
                }
        }


        if (Clench != 0) return;
        switch (TundraTooSill)
        {
            case PillarObjType.BigGold:
            case PillarObjType.BigCash:
                {
                    //FX_GoldFinish = ThreadTraffic.Instance.FX_VFX_Buff_Cast.GetComponent<BardTraffic>().GetObject();
                    //FX_GoldFinish.transform.localScale = new Vector3(80, 80, 80);
                    //FX_GoldFinish.transform.position = gameObject.transform.position;
                    break;
                }
            case PillarObjType.Bomb:
                {
                    SuiteDon.UseCustomer().HissRatify(SuiteSill.SceneMusic.sound_column_bomb);
                    GameObject FX_Bomb = ThreadTraffic.Instance.FX_CongenialSmearBarb.GetComponent<BardTraffic>()
                        .UseFrisky();
                    FX_Bomb.transform.localScale = new Vector3(80, 80, 80);
                    FX_Bomb.transform.position = gameObject.transform.position;
                    if (EndingMine.SoAlong())
                    {
                        FriendAlongTraffic.Instance.TileTie(transform);
                    }
                    else
                    {
                        FriendTraffic.Instance.TileTie(transform);
                    }
                    break;
                }
            case PillarObjType.Division:
                SuiteDon.UseCustomer().HissRatify(SuiteSill.SceneMusic.sound_column_division);
                BeIroquois();
                break;
            case PillarObjType.Gold:
                break;
            case PillarObjType.Cash:
                break;
            case PillarObjType.Stone:
                break;
            case PillarObjType.Lottery:
                {
                    SellTraffic.Instance.IfMagnetFact = true;
                    GameObject FX_GoldFinish =
                        ThreadTraffic.Instance.FX_VFX_Buff_Tint.GetComponent<BardTraffic>().UseFrisky();
                    FX_GoldFinish.transform.localScale = new Vector3(80, 80, 80);
                    FX_GoldFinish.transform.position = gameObject.transform.position;
                    GoldsmithTyrannical.LanePercentWall(LikeTraffic.instance.UI_Z_Signature,
                    transform.position, () => { Invoke(nameof(ReverseTimely), 0.2f); });
                    break;
                }
            case PillarObjType.Scratch:
                {
                    SellTraffic.Instance.IfMagnetFact = true;
                    GameObject FX_GoldFinish =
                        ThreadTraffic.Instance.FX_VFX_Buff_Tint.GetComponent<BardTraffic>().UseFrisky();
                    FX_GoldFinish.transform.localScale = new Vector3(80, 80, 80);
                    FX_GoldFinish.transform.position = gameObject.transform.position;
                    GoldsmithTyrannical.LanePercentWall(LikeTraffic.instance.UI_Z_POP, transform.position,
                        () => { Invoke(nameof(CalciumTimely), 0.2f); });
                    break;
                }
            case PillarObjType.Score:
                FriendAlongTraffic.Instance.SitGreet();
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        CLoseFriendToo();
    }

    void ReverseTimely()
    {
        if (BefitRaceTraffic.Instance.WeBefitRace ||
            ScoreWallTraffic.Instance.Fair777WallDirt.Count > 0)
        {
            FriendTraffic.Instance.WouldMagnetFactRaceUse();
            return;
        }

        ThreadTraffic.Instance.DropFact();
        SuiteDon.UseCustomer().HissRatify(SuiteSill.UIMusic.sound_smallgame_enter);
        UITraffic.UseCustomer().LaneUIMovie(nameof(StintIndus));
    }

    void CalciumTimely()
    {
        if (BefitRaceTraffic.Instance.WeBefitRace ||
            ScoreWallTraffic.Instance.Fair777WallDirt.Count > 0)
        {
            FriendTraffic.Instance.WouldMagnetFactRaceUse();
            return;
        }

        ThreadTraffic.Instance.DropFact();
        SuiteDon.UseCustomer().HissRatify(SuiteSill.UIMusic.sound_smallgame_enter);
        UITraffic.UseCustomer().LaneUIMovie(nameof(CalciumGarbIndus));
    }


    IEnumerator FameRaceTimely(float delay, Action action)
    {
        yield return new WaitForSeconds(delay);
        //Debug.Log("waitTimeAction");
        action();
    }

    public void CLoseFriendToo()
    {
        FX_Arc.SetActive(false);
        gameObject.SetActive(false);
        if (EndingMine.SoAlong())
        {
            FriendAlongTraffic.Instance.TodayFriend();
        }
        else
        {
            FriendTraffic.Instance.SitHintDirt(gameObject);
        }
    }

    public void BeCurtain()
    {
        //GameObject FX_GoldFinish;
        switch (TundraTooSill)
        {
            case PillarObjType.Division:
                SuiteDon.UseCustomer().HissRatify(SuiteSill.SceneMusic.sound_column_division);
                BeIroquois();
                break;
            case PillarObjType.Gold:
            case PillarObjType.BigGold:
                {
                    double allGold = 0;
                    while (Clench > 0)
                    {
                        Clench--;
                        MandanCry = TundraYarnHale.reward_num * GameUtil.GetGoldMulti();
                        FactIndus.Instance.SitPrey(MandanCry);
                        allGold += MandanCry;
                    }

                    GoldsmithTyrannical.EnrichCryLane(gameObject, allGold);
                    break;
                }
            case PillarObjType.Cash:
            case PillarObjType.BigCash:
                {
                    double allCash = 0;
                    while (Clench > 0)
                    {
                        Clench--;
                        double cashReward = TundraYarnHale.reward_num * GameUtil.GetCashMulti();
                        MandanCry = Math.Round(cashReward, 2);
                        FactIndus.Instance.SitFolk(MandanCry);
                        allCash += MandanCry;
                    }

                    GoldsmithTyrannical.EnrichCryLane(gameObject, allCash, 1);
                    break;
                }
            case PillarObjType.Lottery:
                {
                    SellTraffic.Instance.IfMagnetFact = true;
                    GameObject FX_GoldFinish =
                        ThreadTraffic.Instance.FX_VFX_Buff_Tint.GetComponent<BardTraffic>().UseFrisky();
                    FX_GoldFinish.transform.localScale = new Vector3(80, 80, 80);
                    FX_GoldFinish.transform.position = gameObject.transform.position;
                    Invoke(nameof(ReverseTimely), 0.5f);
                    break;
                }
            case PillarObjType.Scratch:
                {
                    SellTraffic.Instance.IfMagnetFact = true;
                    GameObject FX_GoldFinish =
                        ThreadTraffic.Instance.FX_VFX_Buff_Tint.GetComponent<BardTraffic>().UseFrisky();
                    FX_GoldFinish.transform.localScale = new Vector3(80, 80, 80);
                    FX_GoldFinish.transform.position = gameObject.transform.position;
                    Invoke(nameof(CalciumTimely), 0.5f);
                    break;
                }
            case PillarObjType.Bomb:
                SuiteDon.UseCustomer().HissRatify(SuiteSill.SceneMusic.sound_column_bomb);
                // FriendTraffic.Instance.BombExp(transform);
                Clench = 1;
                BengToo.GetComponent<Except>().Leaf2.GetComponent<Image>().color = new Color(1f, 0.2f, 0.23f);

                BengToo.GetComponent<Except>().Fly.GetComponent<Image>().color = new Color(1, 0.08f, 0, 1 / Clench);
                BengToo.GetComponent<Except>().Variance = true;
                BengToo.GetComponent<Except>().BelongStout = 400 / Clench;
                break;
            case PillarObjType.Score:
                {
                    FriendAlongTraffic.Instance.SitGreet();
                    break;
                }

        }

        if (TundraTooSill != PillarObjType.Bomb)
        {
            CLoseFriendToo();
        }
    }


    private void BeIroquois()
    {
        GameObject FX_GoldFinish = ThreadTraffic.Instance.FX_Sty_Relic.GetComponent<BardTraffic>().UseFrisky();
        FX_GoldFinish.transform.localScale = new Vector3(40, 40, 40);
        FX_GoldFinish.transform.position = gameObject.transform.position;
        ScoreWallTraffic.Instance.IroquoisOperaWall(transform.position);
    }
}