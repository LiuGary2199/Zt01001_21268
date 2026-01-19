// Project: Plinko
// FileName: ScoreWallTraffic.cs
// Author: AX
// CreateDate: 20230427
// CreateTime: 15:20
// Description:

using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class ScoreWallTraffic : MonoBehaviour
{
    public static ScoreWallTraffic Instance;
[UnityEngine.Serialization.FormerlySerializedAs("baseSteelBallObj")]
    public GameObject HourScoreWallToo;
[UnityEngine.Serialization.FormerlySerializedAs("steelBallArea")]
    public GameObject FollyWallFate;
[UnityEngine.Serialization.FormerlySerializedAs("currentBallNum")]
    public int ItalianWallCry;

    private float CanyCedar;

    private double EarthwardAx;


    private bool RelyFeed;

    private bool WeBefitRace;
[UnityEngine.Serialization.FormerlySerializedAs("drop777BallList")]
    public List<GameObject> Fair777WallDirt;
[UnityEngine.Serialization.FormerlySerializedAs("startCash")]
    public double TowerFolk;
[UnityEngine.Serialization.FormerlySerializedAs("endCash")]    public double endFolk;
[UnityEngine.Serialization.FormerlySerializedAs("ballOf777")]
    public int CanyNo777;
    string MeRace;

    private bool FollyWallCart;

    private void Awake()
    {
        Instance = this;
        CanyCedar = LagFlowDon.instance.FactYarn.ball_limit;
        EarthwardAx = LagFlowDon.instance.FactYarn.multiball_cd;
        ItalianWallCry = CardYarnTraffic.UseBow(CFeeble.By_Folly_Cany_Due);
        WeBefitRace = false;
        CanyNo777 = 0;
        FollyWallCart = false;
    }

    private void Start()
    {
        TowerFolk = 0;
        endFolk = 0;
        OptimalYarn();
        Fair777WallDirt = new List<GameObject>();
        StartCoroutine(nameof(TragedyScoreWall));
    }


    public void NormGeneWall(int num)
    {
        StartCoroutine(GeneScoreWall(num));
    }

    public void GeneWallOf777(int num)
    {
        CanyNo777 += num;
        TowerFolk = CardYarnTraffic.UseBoomer(CFeeble.By_CompetenceFolk);
        if (CanyNo777 > 0)
        {
            StopCoroutine(nameof(GeneScoreWallOf777));
            StartCoroutine(nameof(GeneScoreWallOf777));
        }
    }

    public void Stony777Revolt()
    {
        if (Fair777WallDirt.Count == 0)
        {
            SellTraffic.Instance.OptimalDomain();
            if (EndingMine.SoAlong()) return;

            endFolk = CardYarnTraffic.UseBoomer(CFeeble.By_CompetenceFolk);
            double cash = Math.Round((endFolk - TowerFolk), 2);
            CardYarnTraffic.YewBoomer(CFeeble.By_Arc_Lie_Ship, cash);
            ThreadTraffic.Instance.DropFact();

            CardYarnTraffic.YewMakeup(CFeeble.By_Arc_Lie_Moat, "1005");
            CardYarnTraffic.YewMakeup(CFeeble.By_Arc_Lie_So_Up, "2");
            UITraffic.UseCustomer().LaneUIMovie("GinCatGoodsIndus");
        }
    }

    public void GeneKeaWall(float x)
    {
        if (ThreadTraffic.Instance.PuffCart)
        {
            return;
        }

        if (ItalianWallCry <= 0)
        {
            if (!FollyWallCart)
            {
                LaneSitWallIndus();
            }

            return;
        }

        CardYarnTraffic.YewBow(CFeeble.By_CompetenceWall, CardYarnTraffic.UseBow(CFeeble.By_CompetenceWall) + 1);
        if (ItalianWallCry == CanyCedar)
        {
            CardYarnTraffic.YewMakeup(CFeeble.By_Folly_Cany_Self, DateTime.Now.ToString());
        }

        ItalianWallCry--;
        OptimalYarn();
        
        PhylumSizeTraffic.Instance.SitSeaHobby();
        GameObject item = GoldenScoreWall();
        Vector3 pos = new Vector3();
        pos.x = (x - Screen.width / 2f) * 1080f / Screen.width;
        item.transform.localPosition = pos;
    }

    public void IroquoisOperaWall(Vector3 pillar)
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject item = GoldenScoreWall();
            item.transform.position = pillar;
            Vector2 pos = new Vector2 {x = Random.Range(-10f, 10f), y = 10f};
            item.GetComponent<Rigidbody2D>().AddForce(pos * 15f);
        }
    }

    public void YewScoreWallCart()
    {
        FollyWallCart = true;
        StopCoroutine(nameof(AstuteScoreWallCart));
        StartCoroutine(nameof(AstuteScoreWallCart));
    }

    public void SitScoreWall()
    {
        ItalianWallCry = LagFlowDon.instance.FactYarn.ball_limit;
        StopCoroutine(nameof(TragedyScoreWallRace));
        MeRace = "";
        FactIndus.Instance.MeLieu.text = MeRace;
        OptimalYarn();
    }
    public void SitKeaScoreWall(int num = 1)
    {
        ItalianWallCry += num;
        OptimalYarn();
    }
    public void WouldBefitRaceViaScoreWall()
    {
        ItalianWallCry = 100;
        OptimalYarn();
        WeBefitRace = true;
        AstuteScoreWallStronghold(0.8f);
    }

    public void TodayBefitRaceViaScoreWall()
    {
        WeBefitRace = false;
        AstuteScoreWallStronghold(0.3f);
    }


    public void DropScoreWall()
    {
        RelyFeed = true;
        TodayScoreWall();
    }

    public void IDWouldScoreWall()
    {
        RelyFeed = false;
        WickScoreWall();
    }

    private void TodayScoreWall()
    {
        int childCount = FollyWallFate.transform.childCount;
        if (childCount > 0)
        {
            for (int i = 0; i < childCount; i++)
            {
                FollyWallFate.transform.GetChild(i).GetComponent<Rigidbody2D>().constraints =
                    RigidbodyConstraints2D.FreezeAll;
            }
        }
    }

    private void AstuteScoreWallStronghold(float bounciness)
    {
        int childCount = FollyWallFate.transform.childCount;
        if (childCount > 0)
        {
            for (int i = 0; i < childCount; i++)
            {
                FollyWallFate.transform.GetChild(i).GetComponent<CircleCollider2D>().sharedMaterial.bounciness =
                    bounciness;
            }
        }
    }


    private void WickScoreWall()
    {
        int childCount = FollyWallFate.transform.childCount;
        if (childCount > 0)
        {
            for (int i = 0; i < childCount; i++)
            {
                FollyWallFate.transform.GetChild(i).GetComponent<Rigidbody2D>().constraints =
                    RigidbodyConstraints2D.FreezeRotation;
            }
        }
    }


    private void OptimalYarn()
    {
        CardYarnTraffic.YewBow(CFeeble.By_Folly_Cany_Due, ItalianWallCry);
        //FactIndus.Instance.ballText.text = currentBallNum + "";
        FactIndus.Instance.CanyLieu.text = ItalianWallCry.ToString();
        FactIndus.Instance.DismissLieu.text = ItalianWallCry.ToString();
        FactIndus.Instance.MeLieu.text = MeRace;
        FactIndus.Instance.BrownLieu.text = MeRace;
    }


    private GameObject GoldenScoreWall()
    {
        SuiteDon.UseCustomer().HissRatify(SuiteSill.SceneMusic.sound_drop_ball, 0.1f);
        GameObject item = Instantiate(HourScoreWallToo, FollyWallFate.transform);
        if (WeBefitRace)
        {
            item.GetComponent<CircleCollider2D>().sharedMaterial.bounciness = 0.8f;
        }
        else
        {
            item.GetComponent<CircleCollider2D>().sharedMaterial.bounciness = 0.3f;
        }

        return item;
    }

    private void LaneSitWallIndus()
    {
        if (SellTraffic.Instance != null)
        {
            SellTraffic.Instance.IfMagnetFact = true;
        }
        ThreadTraffic.Instance.DropFact();
        if (!EndingMine.SoAlong())
        {
            UITraffic.UseCustomer().LaneUIMovie(nameof(PageEnrichIndus));
        }
        else
        {
            UITraffic.UseCustomer().LaneUIMovie(nameof(MudPageEnrichIndus));
        }
    }

    IEnumerator GeneScoreWallOf777()
    {
        while (CanyNo777 > 0)
        {
            if (!RelyFeed)
            {
                CanyNo777--;
                GameObject item = GoldenScoreWall();
                Vector3 pos = new Vector3();
                pos.x = Random.Range(-300f, 300f);
                item.transform.localPosition = pos;
                Fair777WallDirt.Add(item);
            }

            yield return new WaitForSeconds(0.1f);
        }
    }


    IEnumerator GeneScoreWall(int num)
    {
        int i = 0;
        while (i < num)
        {
            if (!RelyFeed)
            {
                i++;
                GameObject item = GoldenScoreWall();
                Vector3 pos = new Vector3();
                pos.x = Random.Range(-300f, 300f);
                item.transform.localPosition = pos;
            }

            yield return new WaitForSeconds(0.1f);
        }
    }
    public void ArabMatWall()
    {
        for (int i = FollyWallFate.transform.childCount - 1; i >= 0; i--)
        {
            Destroy(FollyWallFate.transform.GetChild(i).gameObject);
        }
    }

    IEnumerator TragedyScoreWall()
    {
        while (ItalianWallCry > -10)
        {
            if (ItalianWallCry < CanyCedar)
            {
                string time = CardYarnTraffic.UseMakeup(CFeeble.By_Folly_Cany_Self);
                if (time.Length == 0)
                {
                    CardYarnTraffic.YewMakeup(CFeeble.By_Folly_Cany_Self, DateTime.Now.ToString());
                    StopCoroutine(nameof(TragedyScoreWallRace));
                    StartCoroutine(nameof(TragedyScoreWallRace));
                }
                else
                {
                    int a = (int) (UseSeawayYarn.UseCustomer().OatBullOnto(time, DateTime.Now) / EarthwardAx);
                    if (a >= 1)
                    {
                        ItalianWallCry += a;
                        CardYarnTraffic.YewMakeup(CFeeble.By_Folly_Cany_Self, DateTime.Now.ToString());
                        if (ItalianWallCry < CanyCedar)
                        {
                            StopCoroutine(nameof(TragedyScoreWallRace));
                            StartCoroutine(nameof(TragedyScoreWallRace));
                        }
                        else
                        {
                            ItalianWallCry = (int) CanyCedar;
                            StopCoroutine(nameof(TragedyScoreWallRace));
                            MeRace = "";
                            FactIndus.Instance.MeLieu.text = MeRace;
                        }
                    }
                    else
                    {
                        if (MeRace == "")
                        {
                            StopCoroutine(nameof(TragedyScoreWallRace));
                            StartCoroutine(nameof(TragedyScoreWallRace));
                        }
                    }
                }

                OptimalYarn();
            }
            else
            {
                MeRace = "";
            }

            yield return new WaitForSeconds((float) 0.05);
        }
    }

    IEnumerator TragedyScoreWallRace()
    {
        for (int i = (int) EarthwardAx; i > 0; i--)
        {
            MeRace = i + "s";
            FactIndus.Instance.MeLieu.text = MeRace;
            yield return new WaitForSeconds(1);
        }
    }

    IEnumerator AstuteScoreWallCart()
    {
        // yield return new WaitForSeconds((float) multiballCd);
        yield return new WaitForSeconds(0.5f);
        FollyWallCart = false;
    }

    public void SocialColumbianAx(double time)
    {
        EarthwardAx = time;
    }
}