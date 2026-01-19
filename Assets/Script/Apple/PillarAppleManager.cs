using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PillarAppleManager : MonoBehaviour
{
    public static PillarAppleManager Instance;

    public GameObject PillarPrefab;
    public PhysicsMaterial2D NormalMaterial;
    public PhysicsMaterial2D ScoreMaterail;
    public float space;

    private List<GameObject> allPillarObjList;
    public int TotalScore { get; private set; }  // 目标分数
    public int CurrentScore { get; private set; }  // 当前分数


    private void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        CreateRodGroup();
        RefreshPillars();
    }

    /// <summary>
    /// 开始时创建12*8个柱子
    /// </summary>
    public void CreateRodGroup()
    {
        allPillarObjList ??= new List<GameObject>();
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 12; j++)
            {
                GameObject pillarItem = Instantiate(PillarPrefab, transform);
                pillarItem.transform.localPosition = new Vector3(-450 + 37.5f + j * 75, -480 + 37.5f + i * 120 + UnityEngine.Random.Range(-30f, 30f), 0);
                pillarItem.SetActive(false);
                pillarItem.name = "Pillar_" + i + "_" + j;
                allPillarObjList.Add(pillarItem);
            }
        }
    }

    public void RefreshPillars()
    {
        TotalScore = 0;
        CurrentScore = 0;

        PillarObjType[] types = new PillarObjType[] { PillarObjType.Score, PillarObjType.Gold, PillarObjType.Division, PillarObjType.Bomb };
        int[] weights = new int[] { 80, 10, 5, 5 };

        System.Random random = new System.Random();
        int[] randomIndexes = Enumerable.Range(0, allPillarObjList.Count).OrderBy(i => random.Next()).Take(UnityEngine.Random.Range(30, 36)).ToArray();

        for (int i = 0; i < allPillarObjList.Count; i++)
        {
            GameObject pillarItem = allPillarObjList[i];
            if (!randomIndexes.Contains(i))
            {
                pillarItem.SetActive(false);
                continue;
            }
            
            PillarObjType type = RandomUtil.GetWeightRandom(types, weights);
            pillarItem.GetComponent<PillarController>().RefreshObjByType(type);
            pillarItem.SetActive(true);
            if (type == PillarObjType.Score && pillarItem.activeSelf)
            {
                TotalScore++;
                //pillarItem.GetComponent<CircleCollider2D>().sharedMaterial = ScoreMaterail;
                pillarItem.GetComponent<CircleCollider2D>().enabled = false;
            }
            else
            {
                pillarItem.GetComponent<CircleCollider2D>().sharedMaterial = NormalMaterial;
                pillarItem.GetComponent<CircleCollider2D>().enabled = true;
            }
        }

        GamePanel.Instance.RefreshScore();
        MovingStoneController.Instance.RefreshStone();
        PlinkoManager.Instance.ReStartGame();
    }

    public void ClosePillar()
    {
        int leftScore = allPillarObjList.Where(obj => obj.activeSelf && obj.GetComponent<PillarController>().pillarObjType == PillarObjType.Score).Count();
        if (leftScore == 0)
        {
            PlinkoManager.Instance.StopGame();

            SteelBallManager.Instance.HideAllBall();

            // 过关
            GameDataManager.GetInstance().AddLevel();
            // 升级奖励弹窗
            UIManager.GetInstance().ShowUIForms(nameof(ScoreLevelUpPanel));
        }
    }

    public void AddScore(int score = 1)
    {
        CurrentScore += score;
        GamePanel.Instance.RefreshScore();
    }

    public void BombExp(Transform bombTransform)
    {
        float x = bombTransform.position.x;
        float y = bombTransform.position.y;

        foreach (GameObject obj in allPillarObjList)
        {
            if (obj.gameObject.activeInHierarchy)
            {
                float thisX = obj.GetComponent<RectTransform>().position.x;
                float thisY = obj.GetComponent<RectTransform>().position.y;

                double road = Math.Sqrt(Math.Pow((thisX - x), 2) + Math.Pow((thisY - y), 2));
                if (road <= space * 2 && road > 0.1f)
                {
                    obj.GetComponent<PillarController>().BeBombing();
                }
            }
        }
    }

    public void ResetLevel()
    {
        SteelBallManager.Instance.HideAllBall();
        allPillarObjList.ForEach(obj => obj.SetActive(false));
        SteelBallManager.Instance.AddOneSteelBall(50);
    }
}


