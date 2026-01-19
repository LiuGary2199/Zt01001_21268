// Project: Plinko
// FileName: FriendTraffic.cs
// Author: AX
// CreateDate: 20230427
// CreateTime: 10:06
// Description:

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using UnityEngine;
using Random = System.Random;

public class FriendTraffic : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("basePillarGroup")]    public GameObject HourFriendReply;
    public static FriendTraffic Instance;
[UnityEngine.Serialization.FormerlySerializedAs("pillarGroupArea")]
    public GameObject TundraReplyFate;
[UnityEngine.Serialization.FormerlySerializedAs("space")]    public float Zebra;
[UnityEngine.Serialization.FormerlySerializedAs("rowList")]    public List<float> TaxDirt;
[UnityEngine.Serialization.FormerlySerializedAs("slot")]    public GameObject Dirt;
[UnityEngine.Serialization.FormerlySerializedAs("offsetY")]
    public float StickyY;
[UnityEngine.Serialization.FormerlySerializedAs("pillarScale")]
    public float TundraCheap;
[UnityEngine.Serialization.FormerlySerializedAs("pillarGroupList")]
    public List<GameObject> TundraReplyDirt;
[UnityEngine.Serialization.FormerlySerializedAs("allPillarObjList")]
    public List<GameObject> LeoFriendTooDirt;
[UnityEngine.Serialization.FormerlySerializedAs("holdPillarObjList")]
    public List<GameObject> holdFriendTooDirt;
[UnityEngine.Serialization.FormerlySerializedAs("underPillarObjList")]
    public List<GameObject> MinerFriendTooDirt;

    private int FinishFactOptimal;
[UnityEngine.Serialization.FormerlySerializedAs("littleGameObjList")]
    public List<GameObject> FinishFactTooDirt;

    private int ItalianRace;

    private float BulbCry;

    private int BengCedar;
    private int ShaleCedar;
    private int TemporalCedar;
    private int ArcFolkCedar;
    private int ArcPreyCedar;
[UnityEngine.Serialization.FormerlySerializedAs("bombCurrent")]
    public int BengAthlete;
[UnityEngine.Serialization.FormerlySerializedAs("stoneCurrent")]    public int ShaleAthlete;
[UnityEngine.Serialization.FormerlySerializedAs("divisionCurrent")]    public int TemporalAthlete;
[UnityEngine.Serialization.FormerlySerializedAs("bigCashCurrent")]    public int ArcFolkAthlete;
[UnityEngine.Serialization.FormerlySerializedAs("bigGoldCurrent")]    public int ArcPreyAthlete;

    private PillarObjType OnlyMagnetFactSill;

    private Dictionary<string, int> TundraResistReply;


    private void Awake()
    {
        Instance = this;
        TundraReplyDirt = new List<GameObject>();
        holdFriendTooDirt = new List<GameObject>();
        LeoFriendTooDirt = new List<GameObject>();
        MinerFriendTooDirt = new List<GameObject>();
        BulbCry = 3;
        FinishFactOptimal = LagFlowDon.instance.FactYarn.little_game_refresh;
        TundraResistReply = LagFlowDon.instance.FactYarn.pillar_weight_group;
        OnlyMagnetFactSill = PillarObjType.Scratch;
        SizeFriendFlow();
    }

    public void Start()
    {
        GoldenGetReply();
        WouldMagnetFactRaceUse();
    }


    private void SizeFriendFlow()
    {
        BengCedar = LagFlowDon.instance.FactYarn.pillar_data_dict[PillarObjType.Bomb.ToString()].limit_max;
        ShaleCedar = LagFlowDon.instance.FactYarn.pillar_data_dict[PillarObjType.Stone.ToString()].limit_max;
        TemporalCedar = LagFlowDon.instance.FactYarn.pillar_data_dict[PillarObjType.Division.ToString()].limit_max;
        ArcFolkCedar = LagFlowDon.instance.FactYarn.pillar_data_dict[PillarObjType.BigCash.ToString()].limit_max;
        ArcPreyCedar = LagFlowDon.instance.FactYarn.pillar_data_dict[PillarObjType.BigGold.ToString()].limit_max;

        BengAthlete = 0;
        ShaleAthlete = 0;
        TemporalAthlete = 0;
        ArcFolkAthlete = 0;
        ArcPreyAthlete = 0;
    }


    //  安行配置生成 柱子
    private void GoldenGetReply()
    {
        TundraReplyDirt = new List<GameObject>();

        int row = TaxDirt.Count;
        float allPillarNum = 0;
        for (int i = 0; i < TaxDirt.Count; i++)
        {
            GameObject TundraReply= Instantiate(HourFriendReply, TundraReplyFate.transform);
            Vector3 pos = new Vector3();
            pos.y = (i - (row - 1) / 2) * Zebra + StickyY;
            TundraReply.transform.localPosition = pos;
            TundraReply.GetComponent<FriendReplyTyrannical>().groupHe = i + 1;
            TundraReply.GetComponent<FriendReplyTyrannical>().Zebra = Zebra;
            TundraReply.GetComponent<FriendReplyTyrannical>().ActCry = TaxDirt[i];
            TundraReply.GetComponent<FriendReplyTyrannical>().ActCheap = TundraCheap;
            TundraReply.GetComponent<FriendReplyTyrannical>().SizeReplyYarn();
            TundraReplyDirt.Add(TundraReply);

            allPillarNum += TaxDirt[i];
        }

        BulbCry = allPillarNum / 4;
    }


    public void TodayKeaFriendToo(PillarObjType type)
    {
        switch (type)
        {
            case PillarObjType.Bomb:
                BengAthlete--;
                break;
            case PillarObjType.Division:
                TemporalAthlete--;
                break;
            case PillarObjType.Stone:
                ShaleAthlete--;
                break;
            case PillarObjType.BigGold:
                ArcPreyAthlete--;
                break;
            case PillarObjType.BigCash:
                ArcFolkAthlete--;
                break;
            case PillarObjType.Lottery:
            case PillarObjType.Scratch:
                FinishFactTooDirt = new List<GameObject>();
                break;
                
        }

    }

    // 隐藏的柱子 List
    public void SitHintDirt(GameObject obj)
    {
        TodayKeaFriendToo(obj.GetComponent<FriendTyrannical>().TundraTooSill);

        // 达到隐藏上线  随机刷新一个柱子
        if (holdFriendTooDirt.Count + 1 > BulbCry)
        {
            int index = UnityEngine.Random.Range(0, holdFriendTooDirt.Count);
            GameObject holdObj = holdFriendTooDirt[index];
            holdFriendTooDirt.Remove(holdObj);
            holdObj.GetComponent<FriendTyrannical>().OptimalToo();
        }

        if (!holdFriendTooDirt.Contains(obj))
        {
            holdFriendTooDirt.Add(obj);
        }
    }


    public void TileTie(Transform bombTransform)
    {
        float x = bombTransform.localPosition.x;
        float y = bombTransform.parent.localPosition.y;

        foreach (GameObject obj in LeoFriendTooDirt)
        {
            if (obj.gameObject.activeInHierarchy)
            {
                float thisX = obj.transform.localPosition.x;
                float thisY = obj.transform.parent.localPosition.y;

                double road = Math.Sqrt(Math.Pow((thisX - x), 2) + Math.Pow((thisY - y), 2));

                if (road <= Zebra * 2 && road > 0.5f)
                {
                    obj.GetComponent<FriendTyrannical>().BeCurtain();
                }
            }
        }
    }


    public void FriendReplyRuin()
    {
        int temp = 1;
        foreach (GameObject obj in TundraReplyDirt)
        {
            obj.GetComponent<FriendReplyTyrannical>().HeRuinSea(temp);
            temp *= -1;
        }
    }


    public void GoldenSellEnrichOfSill(int num, PillarObjType pillarType)
    {
        if (pillarType == PillarObjType.Division)
        {
            TemporalAthlete += num;
        }

        if (pillarType == PillarObjType.Bomb)
        {
            BengAthlete += num;
        }

        if (pillarType == PillarObjType.BigCash)
        {
            ArcFolkAthlete += num;
        }

        if (pillarType == PillarObjType.BigGold)
        {
            ArcPreyAthlete += num;
        }


        if (holdFriendTooDirt.Count >= num)
        {
            OptimalHintFriend(num, pillarType);
        }
        else
        {
            int activeNum = num - holdFriendTooDirt.Count;
            OptimalCraterFriend(activeNum, pillarType);
            OptimalHintFriend(holdFriendTooDirt.Count, pillarType);
        }
    }

    public void GoldenGinCatFriendSill()
    {
        holdFriendTooDirt = new List<GameObject>();
        foreach (GameObject obj in LeoFriendTooDirt)
        {
            obj.GetComponent<FriendTyrannical>().OptimalTooOfSill(PillarObjType.Cash);
        }

        BengAthlete = 0;
        ShaleAthlete = 0;
        TemporalAthlete = 0;
        ArcPreyAthlete = 0;
        ArcFolkAthlete = 0;
        FinishFactTooDirt = new List<GameObject>();
    }


    public PillarObjType UseFriendJoinerToo()
    {
        Dictionary<string, int> weightGroup = new Dictionary<string, int>(TundraResistReply);

        weightGroup["Cash"] = (int) (GameUtil.GetCashWeightMulti() * weightGroup["Cash"]);
        int steelBallCount = ScoreWallTraffic.Instance.FollyWallFate.transform.childCount;

        if (BengAthlete >= BengCedar || steelBallCount > 30)
        {
            weightGroup.Remove(PillarObjType.Bomb.ToString());
        }

        if (ShaleAthlete >= ShaleCedar)
        {
            weightGroup.Remove(PillarObjType.Stone.ToString());
        }

        if (TemporalAthlete >= TemporalCedar || steelBallCount > 30)
        {
            weightGroup.Remove(PillarObjType.Division.ToString());
        }

        if (ArcPreyAthlete >= ArcPreyCedar)
        {
            weightGroup.Remove(PillarObjType.BigGold.ToString());
        }

        if (ArcFolkAthlete >= ArcFolkCedar)
        {
            weightGroup.Remove(PillarObjType.BigCash.ToString());
        }

        string strType = JoinerMine.UseResistJoiner(weightGroup);

        PillarObjType targetType = EndingMine.SoAlong()
            ? PillarObjType.Gold
            : (PillarObjType) Enum.Parse(typeof(PillarObjType), strType);
        switch (targetType)
        {
            case PillarObjType.Bomb:
                BengAthlete++;
                break;
            case PillarObjType.Division:
                TemporalAthlete++;
                break;
            case PillarObjType.Stone:
                ShaleAthlete++;
                break;
            case PillarObjType.BigGold:
                ArcPreyAthlete++;
                break;
            case PillarObjType.BigCash:
                ArcFolkAthlete++;
                break;
        }

        return targetType;
    }

    public void WouldMagnetFactRaceUse()
    {
        ItalianRace = 0;
        FinishFactTooDirt = new List<GameObject>();
        StopCoroutine(nameof(FinishFactRaceUse));
        StartCoroutine(nameof(FinishFactRaceUse));
    }


    public void TodayGinCatFriend()
    {
        if (FinishFactTooDirt.Count > 0)
        {
            FinishFactTooDirt[0].gameObject.GetComponent<FriendTyrannical>().OptimalTooOfSill(PillarObjType.Gold);
            FinishFactTooDirt.RemoveAt(0);
        }
    }


    private void OptimalHintFriend(int num, PillarObjType pillarType)
    {
        holdFriendTooDirt = JoinerMine.JoinerPart(holdFriendTooDirt);
        float time = 0;
        for (int i = num - 1; i >= 0; i--)
        {
            time += 0.2f;
            GameObject holdObj = holdFriendTooDirt[i];
            //加特效            
            GoldsmithTyrannical.SellEnrich(holdObj.transform, Dirt.transform,
                () =>
                {
                    SuiteDon.UseCustomer().HissRatify(SuiteSill.SceneMusic.sound_slot_setcolumn, 0.1f);
                    holdObj.GetComponent<FriendTyrannical>().OptimalTooOfSill(pillarType);
                }, time, pillarType);
        }
    }

    private void OptimalCraterFriend(int num, PillarObjType pillarType)
    {
        float time = 0;
        int needNum = 0;
        foreach (GameObject obj in LeoFriendTooDirt)
        {
            if (obj.GetComponent<FriendTyrannical>().ToneToo.activeInHierarchy)
            {
                time += 0.2f;
                //加特效
                GoldsmithTyrannical.SellEnrich(obj.transform, transform,
                    () =>
                    {
                        SuiteDon.UseCustomer().HissRatify(SuiteSill.SceneMusic.sound_slot_setcolumn, 0.1f);
                        obj.GetComponent<FriendTyrannical>().OptimalTooOfSill(pillarType);
                    }, time, pillarType);
                needNum++;
                if (needNum == num)
                {
                    break;
                }
            }
        }
    }


    private void DropMagnetFactRaceUse()
    {
        StopCoroutine(nameof(FinishFactRaceUse));
        ItalianRace = 0;
    }


    private void GoldenMagnetFact()
    {
        if (FinishFactTooDirt.Count > 0 || BefitRaceTraffic.Instance.WeBefitRace ||
            ScoreWallTraffic.Instance.Fair777WallDirt.Count > 0 ||
            CardYarnTraffic.UseMakeup(CFeeble.By_Tower_Finish_Puff) == "new")
        {
            return;
        }

        DropMagnetFactRaceUse();

        OnlyMagnetFactSill = (OnlyMagnetFactSill == PillarObjType.Scratch)
            ? PillarObjType.Lottery
            : PillarObjType.Scratch;
        MinerFriendTooDirt = JoinerMine.JoinerPart(MinerFriendTooDirt);

        foreach (GameObject obj in MinerFriendTooDirt)
        {
            if (!obj.activeInHierarchy)
            {
                obj.GetComponent<FriendTyrannical>().GoldenMagnetFactToo(OnlyMagnetFactSill);
                return;
            }
        }

        foreach (GameObject obj in MinerFriendTooDirt)
        {
            if (obj.GetComponent<FriendTyrannical>().ShaleToo.activeInHierarchy)
            {
                obj.GetComponent<FriendTyrannical>().GoldenMagnetFactToo(OnlyMagnetFactSill);
                ShaleAthlete--;
                return;
            }
        }

        foreach (GameObject obj in MinerFriendTooDirt)
        {
            if (obj.GetComponent<FriendTyrannical>().ToneToo.activeInHierarchy)
            {
                obj.GetComponent<FriendTyrannical>().GoldenMagnetFactToo(OnlyMagnetFactSill);
                return;
            }
        }

        foreach (GameObject obj in MinerFriendTooDirt)
        {
            if (obj.GetComponent<FriendTyrannical>().ShipToo.activeInHierarchy)
            {
                obj.GetComponent<FriendTyrannical>().GoldenMagnetFactToo(OnlyMagnetFactSill);
                return;
            }
        }
    }


    IEnumerator FinishFactRaceUse()
    {
        while (FinishFactTooDirt.Count == 0)
        {
            ItalianRace++;
            if (ItalianRace > FinishFactOptimal)
            {
                GoldenMagnetFact();
            }

            yield return new WaitForSeconds(1f);
        }
    }
}