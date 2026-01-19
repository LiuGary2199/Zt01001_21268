// Project: Plinko
// FileName: SteelBallManager.cs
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

public class SteelBallManager : MonoBehaviour
{
    public static SteelBallManager Instance;

    public GameObject baseSteelBallObj;

    public GameObject steelBallArea;

    public int currentBallNum;

    private float ballLimit;

    private double multiballCd;


    private bool passFlag;

    private bool isFeverTime;

    public List<GameObject> drop777BallList;

    public double startCash;
    public double endCash;

    public int ballOf777;
    string cdTime;

    private bool steelBallLock;

    private void Awake()
    {
        Instance = this;
        ballLimit = NetInfoMgr.instance.GameData.ball_limit;
        multiballCd = NetInfoMgr.instance.GameData.multiball_cd;
        currentBallNum = SaveDataManager.GetInt(CConfig.sv_steel_ball_num);
        isFeverTime = false;
        ballOf777 = 0;
        steelBallLock = false;
    }

    private void Start()
    {
        startCash = 0;
        endCash = 0;
        RefreshData();
        drop777BallList = new List<GameObject>();
        StartCoroutine(nameof(RecoverSteelBall));
    }


    public void AutoDropBall(int num)
    {
        StartCoroutine(DropSteelBall(num));
    }

    public void DropBallBy777(int num)
    {
        ballOf777 += num;
        startCash = SaveDataManager.GetDouble(CConfig.sv_CumulativeCash);
        if (ballOf777 > 0)
        {
            StopCoroutine(nameof(DropSteelBallBy777));
            StartCoroutine(nameof(DropSteelBallBy777));
        }
    }

    public void Check777Finish()
    {
        if (drop777BallList.Count == 0)
        {
            SlotManager.Instance.RefreshBucket();
            if (CommonUtil.IsApple()) return;

            endCash = SaveDataManager.GetDouble(CConfig.sv_CumulativeCash);
            double cash = Math.Round((endCash - startCash), 2);
            SaveDataManager.SetDouble(CConfig.sv_big_win_cash, cash);
            PlinkoManager.Instance.StopGame();

            SaveDataManager.SetString(CConfig.sv_big_win_type, "1005");
            SaveDataManager.SetString(CConfig.sv_big_win_ad_id, "2");
            UIManager.GetInstance().ShowUIForms("BigWinBonusPanel");
        }
    }

    public void DropOneBall(float x)
    {
        if (PlinkoManager.Instance.gameLock)
        {
            return;
        }

        if (currentBallNum <= 0)
        {
            if (!steelBallLock)
            {
                ShowAddBallPanel();
            }

            return;
        }

        SaveDataManager.SetInt(CConfig.sv_CumulativeBall, SaveDataManager.GetInt(CConfig.sv_CumulativeBall) + 1);
        if (currentBallNum == ballLimit)
        {
            SaveDataManager.SetString(CConfig.sv_steel_ball_date, DateTime.Now.ToString());
        }

        currentBallNum--;
        RefreshData();
        
        AdjustInitManager.Instance.AddActCount();
        GameObject item = CreateSteelBall();
        Vector3 pos = new Vector3();
        pos.x = (x - Screen.width / 2f) * 1080f / Screen.width;
        item.transform.localPosition = pos;
    }

    public void DivisionThreeBall(Vector3 pillar)
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject item = CreateSteelBall();
            item.transform.position = pillar;
            Vector2 pos = new Vector2 {x = Random.Range(-10f, 10f), y = 10f};
            item.GetComponent<Rigidbody2D>().AddForce(pos * 15f);
        }
    }

    public void SetSteelBallLock()
    {
        steelBallLock = true;
        StopCoroutine(nameof(ChangeSteelBallLock));
        StartCoroutine(nameof(ChangeSteelBallLock));
    }

    public void AddSteelBall()
    {
        currentBallNum = NetInfoMgr.instance.GameData.ball_limit;
        StopCoroutine(nameof(RecoverSteelBallTime));
        cdTime = "";
        GamePanel.Instance.cdText.text = cdTime;
        RefreshData();
    }
    public void AddOneSteelBall(int num = 1)
    {
        currentBallNum += num;
        RefreshData();
    }
    public void StartFeverTimeForSteelBall()
    {
        currentBallNum = 100;
        RefreshData();
        isFeverTime = true;
        ChangeSteelBallBounciness(0.8f);
    }

    public void CloseFeverTimeForSteelBall()
    {
        isFeverTime = false;
        ChangeSteelBallBounciness(0.3f);
    }


    public void StopSteelBall()
    {
        passFlag = true;
        CloseSteelBall();
    }

    public void ReStartSteelBall()
    {
        passFlag = false;
        OpenSteelBall();
    }

    private void CloseSteelBall()
    {
        int childCount = steelBallArea.transform.childCount;
        if (childCount > 0)
        {
            for (int i = 0; i < childCount; i++)
            {
                steelBallArea.transform.GetChild(i).GetComponent<Rigidbody2D>().constraints =
                    RigidbodyConstraints2D.FreezeAll;
            }
        }
    }

    private void ChangeSteelBallBounciness(float bounciness)
    {
        int childCount = steelBallArea.transform.childCount;
        if (childCount > 0)
        {
            for (int i = 0; i < childCount; i++)
            {
                steelBallArea.transform.GetChild(i).GetComponent<CircleCollider2D>().sharedMaterial.bounciness =
                    bounciness;
            }
        }
    }


    private void OpenSteelBall()
    {
        int childCount = steelBallArea.transform.childCount;
        if (childCount > 0)
        {
            for (int i = 0; i < childCount; i++)
            {
                steelBallArea.transform.GetChild(i).GetComponent<Rigidbody2D>().constraints =
                    RigidbodyConstraints2D.FreezeRotation;
            }
        }
    }


    private void RefreshData()
    {
        SaveDataManager.SetInt(CConfig.sv_steel_ball_num, currentBallNum);
        //GamePanel.Instance.ballText.text = currentBallNum + "";
        GamePanel.Instance.ballText.text = currentBallNum.ToString();
        GamePanel.Instance.NewballText.text = currentBallNum.ToString();
        GamePanel.Instance.cdText.text = cdTime;
        GamePanel.Instance.NewcdText.text = cdTime;
    }


    private GameObject CreateSteelBall()
    {
        MusicMgr.GetInstance().PlayEffect(MusicType.SceneMusic.sound_drop_ball, 0.1f);
        GameObject item = Instantiate(baseSteelBallObj, steelBallArea.transform);
        if (isFeverTime)
        {
            item.GetComponent<CircleCollider2D>().sharedMaterial.bounciness = 0.8f;
        }
        else
        {
            item.GetComponent<CircleCollider2D>().sharedMaterial.bounciness = 0.3f;
        }

        return item;
    }

    private void ShowAddBallPanel()
    {
        if (SlotManager.Instance != null)
        {
            SlotManager.Instance.inLittleGame = true;
        }
        PlinkoManager.Instance.StopGame();
        if (!CommonUtil.IsApple())
        {
            UIManager.GetInstance().ShowUIForms(nameof(MoreRewardPanel));
        }
        else
        {
            UIManager.GetInstance().ShowUIForms(nameof(NewMoreRewardPanel));
        }
    }

    IEnumerator DropSteelBallBy777()
    {
        while (ballOf777 > 0)
        {
            if (!passFlag)
            {
                ballOf777--;
                GameObject item = CreateSteelBall();
                Vector3 pos = new Vector3();
                pos.x = Random.Range(-300f, 300f);
                item.transform.localPosition = pos;
                drop777BallList.Add(item);
            }

            yield return new WaitForSeconds(0.1f);
        }
    }


    IEnumerator DropSteelBall(int num)
    {
        int i = 0;
        while (i < num)
        {
            if (!passFlag)
            {
                i++;
                GameObject item = CreateSteelBall();
                Vector3 pos = new Vector3();
                pos.x = Random.Range(-300f, 300f);
                item.transform.localPosition = pos;
            }

            yield return new WaitForSeconds(0.1f);
        }
    }
    public void HideAllBall()
    {
        for (int i = steelBallArea.transform.childCount - 1; i >= 0; i--)
        {
            Destroy(steelBallArea.transform.GetChild(i).gameObject);
        }
    }

    IEnumerator RecoverSteelBall()
    {
        while (currentBallNum > -10)
        {
            if (currentBallNum < ballLimit)
            {
                string time = SaveDataManager.GetString(CConfig.sv_steel_ball_date);
                if (time.Length == 0)
                {
                    SaveDataManager.SetString(CConfig.sv_steel_ball_date, DateTime.Now.ToString());
                    StopCoroutine(nameof(RecoverSteelBallTime));
                    StartCoroutine(nameof(RecoverSteelBallTime));
                }
                else
                {
                    int a = (int) (GetSystemData.GetInstance().SecDateDiff(time, DateTime.Now) / multiballCd);
                    if (a >= 1)
                    {
                        currentBallNum += a;
                        SaveDataManager.SetString(CConfig.sv_steel_ball_date, DateTime.Now.ToString());
                        if (currentBallNum < ballLimit)
                        {
                            StopCoroutine(nameof(RecoverSteelBallTime));
                            StartCoroutine(nameof(RecoverSteelBallTime));
                        }
                        else
                        {
                            currentBallNum = (int) ballLimit;
                            StopCoroutine(nameof(RecoverSteelBallTime));
                            cdTime = "";
                            GamePanel.Instance.cdText.text = cdTime;
                        }
                    }
                    else
                    {
                        if (cdTime == "")
                        {
                            StopCoroutine(nameof(RecoverSteelBallTime));
                            StartCoroutine(nameof(RecoverSteelBallTime));
                        }
                    }
                }

                RefreshData();
            }
            else
            {
                cdTime = "";
            }

            yield return new WaitForSeconds((float) 0.05);
        }
    }

    IEnumerator RecoverSteelBallTime()
    {
        for (int i = (int) multiballCd; i > 0; i--)
        {
            cdTime = i + "s";
            GamePanel.Instance.cdText.text = cdTime;
            yield return new WaitForSeconds(1);
        }
    }

    IEnumerator ChangeSteelBallLock()
    {
        // yield return new WaitForSeconds((float) multiballCd);
        yield return new WaitForSeconds(0.5f);
        steelBallLock = false;
    }

    public void UpdateMultiballCd(double time)
    {
        multiballCd = time;
    }
}