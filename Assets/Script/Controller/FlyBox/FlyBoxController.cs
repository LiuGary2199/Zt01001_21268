// Project: HappyBingo
// FileName: FlyBoxController.cs
// Author: AX
// CreateDate: 20221124
// CreateTime: 11:39
// Description:

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyBoxController : MonoBehaviour
{
    public GameObject flyBox;

    private int _timeInterval;

    private int _currentTime;

    public bool isOnFlag;

    private Dictionary<RewardType, double> rewardMap;

    public static FlyBoxController Instance;


    private void Awake()
    {
        Instance = this;
        _timeInterval = NetInfoMgr.instance.GameData.bubble_time;
    }

    IEnumerator BoxTimeInterval()
    {
        while (isOnFlag)
        {
            if (_currentTime >= _timeInterval)
            {
                _currentTime = 0;
                CreateFlyBox();
            }

            _currentTime++;
            yield return new WaitForSeconds(1);
        }
    }


    public void ResetAndStartBox()
    {
        isOnFlag = true;
        _currentTime = 0;
        StartCoroutine(BoxTimeInterval());
        CreateFlyBox();
    }

    public void StopBox()
    {
        if (!gameObject.activeInHierarchy) return;
        isOnFlag = false;
        StopCoroutine(BoxTimeInterval());
        if (transform.childCount > 0)
        {
            transform.GetChild(0).GetComponent<FlyScript>().FlyPause();
            transform.GetChild(0).GetComponent<Canvas>().sortingOrder = 90;
            transform.gameObject.SetActive(false);
        }
    }

    public void SetBoxBtnEnable()
    {
        if (transform.childCount > 0)
        {
            transform.GetChild(0).GetComponent<FlyScript>().SetBtnEnable();
        }
    }

    public void SetBoxBtnDisable()
    {
        if (transform.childCount > 0)
        {
            transform.GetChild(0).GetComponent<FlyScript>().SetBtnDisable();
        }
    }

    public void RestartBox()
    {
        gameObject.SetActive(true);
        if (gameObject.activeInHierarchy)
        {
            isOnFlag = true;
            StartCoroutine(BoxTimeInterval());
            if (transform.childCount > 0)
            {
                transform.GetChild(0).GetComponent<FlyScript>().FlyResume();
                transform.GetChild(0).GetComponent<Canvas>().sortingOrder = 120;
                transform.gameObject.SetActive(true);
            }
        }
    }

    public void CreateFlyBox()
    {
        // if (SaveDataManager.GetString(CConfig.sv_firstPlay) == "new"||CommonUtil.IsApple()) return;
        if (CommonUtil.IsApple()) return;
        if (SaveDataManager.GetString(CConfig.sv_start_fiy_box) == "new") return;
        GameObject obj = Instantiate(flyBox, transform);
        obj.transform.SetParent(gameObject.transform);
        obj.SetActive(true);
    }

    public void ClearData()
    {
        isOnFlag = false;
        _currentTime = 0;
        if (transform.childCount > 0)
        {
            Destroy(transform.GetChild(0).gameObject);
        }
    }

    public void ShowBonusPanel()
    {
        PlinkoManager.Instance.StopGame();

        rewardMap = new Dictionary<RewardType, double>();
        BubbleObjData bubbleObjData = GameUtil.GetBubbleObjData();

        string type = bubbleObjData.BubbleObjType.ToString();
        RewardType rewardType = (RewardType) Enum.Parse(typeof(RewardType), type);
        rewardMap.Add(rewardType, bubbleObjData.RewardNum);

        SaveDataManager.SetString(CConfig.sv_normal_win_type, "1012");
        SaveDataManager.SetString(CConfig.sv_normal_win_ad_id, "6");
        UIManager.GetInstance().ShowUIForms("NormalWinBonusPanel");
        NormalWinBonusPanel.Instance.InitData(rewardMap, GetType().Name);
    }
}