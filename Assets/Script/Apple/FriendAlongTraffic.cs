using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FriendAlongTraffic : MonoBehaviour
{
    public static FriendAlongTraffic Instance;
[UnityEngine.Serialization.FormerlySerializedAs("PillarPrefab")]
    public GameObject FriendPursue;
[UnityEngine.Serialization.FormerlySerializedAs("NormalMaterial")]    public PhysicsMaterial2D DirectRaindrop;
[UnityEngine.Serialization.FormerlySerializedAs("ScoreMaterail")]    public PhysicsMaterial2D GreetDispense;
[UnityEngine.Serialization.FormerlySerializedAs("space")]    public float Zebra;

    private List<GameObject> LeoFriendTooDirt;
    public int CanoeGreet{ get; private set; }  // 目标分数
    public int AthleteGreet{ get; private set; }  // 当前分数


    private void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        GoldenGetReply();
        OptimalPortion();
    }

    /// <summary>
    /// 开始时创建12*8个柱子
    /// </summary>
    public void GoldenGetReply()
    {
        LeoFriendTooDirt ??= new List<GameObject>();
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 12; j++)
            {
                GameObject pillarItem = Instantiate(FriendPursue, transform);
                pillarItem.transform.localPosition = new Vector3(-450 + 37.5f + j * 75, -480 + 37.5f + i * 120 + UnityEngine.Random.Range(-30f, 30f), 0);
                pillarItem.SetActive(false);
                pillarItem.name = "Pillar_" + i + "_" + j;
                LeoFriendTooDirt.Add(pillarItem);
            }
        }
    }

    public void OptimalPortion()
    {
        CanoeGreet = 0;
        AthleteGreet = 0;

        PillarObjType[] types = new PillarObjType[] { PillarObjType.Score, PillarObjType.Gold, PillarObjType.Division, PillarObjType.Bomb };
        int[] weights = new int[] { 80, 10, 5, 5 };

        System.Random random = new System.Random();
        int[] randomIndexes = Enumerable.Range(0, LeoFriendTooDirt.Count).OrderBy(i => random.Next()).Take(UnityEngine.Random.Range(30, 36)).ToArray();

        for (int i = 0; i < LeoFriendTooDirt.Count; i++)
        {
            GameObject pillarItem = LeoFriendTooDirt[i];
            if (!randomIndexes.Contains(i))
            {
                pillarItem.SetActive(false);
                continue;
            }
            
            PillarObjType type = JoinerMine.UseResistJoiner(types, weights);
            pillarItem.GetComponent<FriendTyrannical>().OptimalTooOfSill(type);
            pillarItem.SetActive(true);
            if (type == PillarObjType.Score && pillarItem.activeSelf)
            {
                CanoeGreet++;
                //pillarItem.GetComponent<CircleCollider2D>().sharedMaterial = ScoreMaterail;
                pillarItem.GetComponent<CircleCollider2D>().enabled = false;
            }
            else
            {
                pillarItem.GetComponent<CircleCollider2D>().sharedMaterial = DirectRaindrop;
                pillarItem.GetComponent<CircleCollider2D>().enabled = true;
            }
        }

        FactIndus.Instance.OptimalGreet();
        PromptPlantTyrannical.Instance.OptimalPlant();
        ThreadTraffic.Instance.IDWouldFact();
    }

    public void TodayFriend()
    {
        int leftScore = LeoFriendTooDirt.Where(obj => obj.activeSelf && obj.GetComponent<FriendTyrannical>().TundraTooSill == PillarObjType.Score).Count();
        if (leftScore == 0)
        {
            ThreadTraffic.Instance.DropFact();

            ScoreWallTraffic.Instance.ArabMatWall();

            // 过关
            FactYarnTraffic.UseCustomer().SitWheel();
            // 升级奖励弹窗
            UITraffic.UseCustomer().LaneUIMovie(nameof(GreetWheelOxIndus));
        }
    }

    public void SitGreet(int score = 1)
    {
        AthleteGreet += score;
        FactIndus.Instance.OptimalGreet();
    }

    public void TileTie(Transform bombTransform)
    {
        float x = bombTransform.position.x;
        float y = bombTransform.position.y;

        foreach (GameObject obj in LeoFriendTooDirt)
        {
            if (obj.gameObject.activeInHierarchy)
            {
                float thisX = obj.GetComponent<RectTransform>().position.x;
                float thisY = obj.GetComponent<RectTransform>().position.y;

                double road = Math.Sqrt(Math.Pow((thisX - x), 2) + Math.Pow((thisY - y), 2));
                if (road <= Zebra * 2 && road > 0.1f)
                {
                    obj.GetComponent<FriendTyrannical>().BeCurtain();
                }
            }
        }
    }

    public void UncleWheel()
    {
        ScoreWallTraffic.Instance.ArabMatWall();
        LeoFriendTooDirt.ForEach(obj => obj.SetActive(false));
        ScoreWallTraffic.Instance.SitKeaScoreWall(50);
    }
}


