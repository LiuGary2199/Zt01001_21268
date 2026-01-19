// Project: Plinko
// FileName: PillarManager.cs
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

public class PillarManager : MonoBehaviour
{
    public GameObject basePillarGroup;
    public static PillarManager Instance;

    public GameObject pillarGroupArea;
    public float space;
    public List<float> rowList;
    public GameObject slot;

    public float offsetY;

    public float pillarScale;

    public List<GameObject> pillarGroupList;

    public List<GameObject> allPillarObjList;

    public List<GameObject> holdPillarObjList;

    public List<GameObject> underPillarObjList;

    private int littleGameRefresh;

    public List<GameObject> littleGameObjList;

    private int currentTime;

    private float holdNum;

    private int bombLimit;
    private int stoneLimit;
    private int divisionLimit;
    private int bigCashLimit;
    private int bigGoldLimit;

    public int bombCurrent;
    public int stoneCurrent;
    public int divisionCurrent;
    public int bigCashCurrent;
    public int bigGoldCurrent;

    private PillarObjType lastLittleGameType;

    private Dictionary<string, int> pillarWeightGroup;


    private void Awake()
    {
        Instance = this;
        pillarGroupList = new List<GameObject>();
        holdPillarObjList = new List<GameObject>();
        allPillarObjList = new List<GameObject>();
        underPillarObjList = new List<GameObject>();
        holdNum = 3;
        littleGameRefresh = NetInfoMgr.instance.GameData.little_game_refresh;
        pillarWeightGroup = NetInfoMgr.instance.GameData.pillar_weight_group;
        lastLittleGameType = PillarObjType.Scratch;
        InitPillarInfo();
    }

    public void Start()
    {
        CreateRodGroup();
        StartLittleGameTimeBar();
    }


    private void InitPillarInfo()
    {
        bombLimit = NetInfoMgr.instance.GameData.pillar_data_dict[PillarObjType.Bomb.ToString()].limit_max;
        stoneLimit = NetInfoMgr.instance.GameData.pillar_data_dict[PillarObjType.Stone.ToString()].limit_max;
        divisionLimit = NetInfoMgr.instance.GameData.pillar_data_dict[PillarObjType.Division.ToString()].limit_max;
        bigCashLimit = NetInfoMgr.instance.GameData.pillar_data_dict[PillarObjType.BigCash.ToString()].limit_max;
        bigGoldLimit = NetInfoMgr.instance.GameData.pillar_data_dict[PillarObjType.BigGold.ToString()].limit_max;

        bombCurrent = 0;
        stoneCurrent = 0;
        divisionCurrent = 0;
        bigCashCurrent = 0;
        bigGoldCurrent = 0;
    }


    //  安行配置生成 柱子
    private void CreateRodGroup()
    {
        pillarGroupList = new List<GameObject>();

        int row = rowList.Count;
        float allPillarNum = 0;
        for (int i = 0; i < rowList.Count; i++)
        {
            GameObject pillarGroup = Instantiate(basePillarGroup, pillarGroupArea.transform);
            Vector3 pos = new Vector3();
            pos.y = (i - (row - 1) / 2) * space + offsetY;
            pillarGroup.transform.localPosition = pos;
            pillarGroup.GetComponent<PillarGroupController>().groupId = i + 1;
            pillarGroup.GetComponent<PillarGroupController>().space = space;
            pillarGroup.GetComponent<PillarGroupController>().objNum = rowList[i];
            pillarGroup.GetComponent<PillarGroupController>().objScale = pillarScale;
            pillarGroup.GetComponent<PillarGroupController>().InitGroupData();
            pillarGroupList.Add(pillarGroup);

            allPillarNum += rowList[i];
        }

        holdNum = allPillarNum / 4;
    }


    public void CloseOnePillarObj(PillarObjType type)
    {
        switch (type)
        {
            case PillarObjType.Bomb:
                bombCurrent--;
                break;
            case PillarObjType.Division:
                divisionCurrent--;
                break;
            case PillarObjType.Stone:
                stoneCurrent--;
                break;
            case PillarObjType.BigGold:
                bigGoldCurrent--;
                break;
            case PillarObjType.BigCash:
                bigCashCurrent--;
                break;
            case PillarObjType.Lottery:
            case PillarObjType.Scratch:
                littleGameObjList = new List<GameObject>();
                break;
                
        }

    }

    // 隐藏的柱子 List
    public void AddHoldList(GameObject obj)
    {
        CloseOnePillarObj(obj.GetComponent<PillarController>().pillarObjType);

        // 达到隐藏上线  随机刷新一个柱子
        if (holdPillarObjList.Count + 1 > holdNum)
        {
            int index = UnityEngine.Random.Range(0, holdPillarObjList.Count);
            GameObject holdObj = holdPillarObjList[index];
            holdPillarObjList.Remove(holdObj);
            holdObj.GetComponent<PillarController>().RefreshObj();
        }

        if (!holdPillarObjList.Contains(obj))
        {
            holdPillarObjList.Add(obj);
        }
    }


    public void BombExp(Transform bombTransform)
    {
        float x = bombTransform.localPosition.x;
        float y = bombTransform.parent.localPosition.y;

        foreach (GameObject obj in allPillarObjList)
        {
            if (obj.gameObject.activeInHierarchy)
            {
                float thisX = obj.transform.localPosition.x;
                float thisY = obj.transform.parent.localPosition.y;

                double road = Math.Sqrt(Math.Pow((thisX - x), 2) + Math.Pow((thisY - y), 2));

                if (road <= space * 2 && road > 0.5f)
                {
                    obj.GetComponent<PillarController>().BeBombing();
                }
            }
        }
    }


    public void PillarGroupMove()
    {
        int temp = 1;
        foreach (GameObject obj in pillarGroupList)
        {
            obj.GetComponent<PillarGroupController>().DoMoveAct(temp);
            temp *= -1;
        }
    }


    public void CreateSlotRewardByType(int num, PillarObjType pillarType)
    {
        if (pillarType == PillarObjType.Division)
        {
            divisionCurrent += num;
        }

        if (pillarType == PillarObjType.Bomb)
        {
            bombCurrent += num;
        }

        if (pillarType == PillarObjType.BigCash)
        {
            bigCashCurrent += num;
        }

        if (pillarType == PillarObjType.BigGold)
        {
            bigGoldCurrent += num;
        }


        if (holdPillarObjList.Count >= num)
        {
            RefreshHoldPillar(num, pillarType);
        }
        else
        {
            int activeNum = num - holdPillarObjList.Count;
            RefreshActivePillar(activeNum, pillarType);
            RefreshHoldPillar(holdPillarObjList.Count, pillarType);
        }
    }

    public void CreateBigWinPillarType()
    {
        holdPillarObjList = new List<GameObject>();
        foreach (GameObject obj in allPillarObjList)
        {
            obj.GetComponent<PillarController>().RefreshObjByType(PillarObjType.Cash);
        }

        bombCurrent = 0;
        stoneCurrent = 0;
        divisionCurrent = 0;
        bigGoldCurrent = 0;
        bigCashCurrent = 0;
        littleGameObjList = new List<GameObject>();
    }


    public PillarObjType GetPillarRandomObj()
    {
        Dictionary<string, int> weightGroup = new Dictionary<string, int>(pillarWeightGroup);

        weightGroup["Cash"] = (int) (GameUtil.GetCashWeightMulti() * weightGroup["Cash"]);
        int steelBallCount = SteelBallManager.Instance.steelBallArea.transform.childCount;

        if (bombCurrent >= bombLimit || steelBallCount > 30)
        {
            weightGroup.Remove(PillarObjType.Bomb.ToString());
        }

        if (stoneCurrent >= stoneLimit)
        {
            weightGroup.Remove(PillarObjType.Stone.ToString());
        }

        if (divisionCurrent >= divisionLimit || steelBallCount > 30)
        {
            weightGroup.Remove(PillarObjType.Division.ToString());
        }

        if (bigGoldCurrent >= bigGoldLimit)
        {
            weightGroup.Remove(PillarObjType.BigGold.ToString());
        }

        if (bigCashCurrent >= bigCashLimit)
        {
            weightGroup.Remove(PillarObjType.BigCash.ToString());
        }

        string strType = RandomUtil.GetWeightRandom(weightGroup);

        PillarObjType targetType = CommonUtil.IsApple()
            ? PillarObjType.Gold
            : (PillarObjType) Enum.Parse(typeof(PillarObjType), strType);
        switch (targetType)
        {
            case PillarObjType.Bomb:
                bombCurrent++;
                break;
            case PillarObjType.Division:
                divisionCurrent++;
                break;
            case PillarObjType.Stone:
                stoneCurrent++;
                break;
            case PillarObjType.BigGold:
                bigGoldCurrent++;
                break;
            case PillarObjType.BigCash:
                bigCashCurrent++;
                break;
        }

        return targetType;
    }

    public void StartLittleGameTimeBar()
    {
        currentTime = 0;
        littleGameObjList = new List<GameObject>();
        StopCoroutine(nameof(littleGameTimeBar));
        StartCoroutine(nameof(littleGameTimeBar));
    }


    public void CloseBigWinPillar()
    {
        if (littleGameObjList.Count > 0)
        {
            littleGameObjList[0].gameObject.GetComponent<PillarController>().RefreshObjByType(PillarObjType.Gold);
            littleGameObjList.RemoveAt(0);
        }
    }


    private void RefreshHoldPillar(int num, PillarObjType pillarType)
    {
        holdPillarObjList = RandomUtil.RandomSort(holdPillarObjList);
        float time = 0;
        for (int i = num - 1; i >= 0; i--)
        {
            time += 0.2f;
            GameObject holdObj = holdPillarObjList[i];
            //加特效            
            AnimationController.SlotReward(holdObj.transform, slot.transform,
                () =>
                {
                    MusicMgr.GetInstance().PlayEffect(MusicType.SceneMusic.sound_slot_setcolumn, 0.1f);
                    holdObj.GetComponent<PillarController>().RefreshObjByType(pillarType);
                }, time, pillarType);
        }
    }

    private void RefreshActivePillar(int num, PillarObjType pillarType)
    {
        float time = 0;
        int needNum = 0;
        foreach (GameObject obj in allPillarObjList)
        {
            if (obj.GetComponent<PillarController>().goldObj.activeInHierarchy)
            {
                time += 0.2f;
                //加特效
                AnimationController.SlotReward(obj.transform, transform,
                    () =>
                    {
                        MusicMgr.GetInstance().PlayEffect(MusicType.SceneMusic.sound_slot_setcolumn, 0.1f);
                        obj.GetComponent<PillarController>().RefreshObjByType(pillarType);
                    }, time, pillarType);
                needNum++;
                if (needNum == num)
                {
                    break;
                }
            }
        }
    }


    private void StopLittleGameTimeBar()
    {
        StopCoroutine(nameof(littleGameTimeBar));
        currentTime = 0;
    }


    private void CreateLittleGame()
    {
        if (littleGameObjList.Count > 0 || FeverTimeManager.Instance.isFeverTime ||
            SteelBallManager.Instance.drop777BallList.Count > 0 ||
            SaveDataManager.GetString(CConfig.sv_start_little_game) == "new")
        {
            return;
        }

        StopLittleGameTimeBar();

        lastLittleGameType = (lastLittleGameType == PillarObjType.Scratch)
            ? PillarObjType.Lottery
            : PillarObjType.Scratch;
        underPillarObjList = RandomUtil.RandomSort(underPillarObjList);

        foreach (GameObject obj in underPillarObjList)
        {
            if (!obj.activeInHierarchy)
            {
                obj.GetComponent<PillarController>().CreateLittleGameObj(lastLittleGameType);
                return;
            }
        }

        foreach (GameObject obj in underPillarObjList)
        {
            if (obj.GetComponent<PillarController>().stoneObj.activeInHierarchy)
            {
                obj.GetComponent<PillarController>().CreateLittleGameObj(lastLittleGameType);
                stoneCurrent--;
                return;
            }
        }

        foreach (GameObject obj in underPillarObjList)
        {
            if (obj.GetComponent<PillarController>().goldObj.activeInHierarchy)
            {
                obj.GetComponent<PillarController>().CreateLittleGameObj(lastLittleGameType);
                return;
            }
        }

        foreach (GameObject obj in underPillarObjList)
        {
            if (obj.GetComponent<PillarController>().cashObj.activeInHierarchy)
            {
                obj.GetComponent<PillarController>().CreateLittleGameObj(lastLittleGameType);
                return;
            }
        }
    }


    IEnumerator littleGameTimeBar()
    {
        while (littleGameObjList.Count == 0)
        {
            currentTime++;
            if (currentTime > littleGameRefresh)
            {
                CreateLittleGame();
            }

            yield return new WaitForSeconds(1f);
        }
    }
}