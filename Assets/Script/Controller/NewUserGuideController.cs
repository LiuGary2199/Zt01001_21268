// Project: Plinko
// FileName: NewUserGuideController.cs
// Author: AX
// CreateDate: 20230526
// CreateTime: 15:28
// Description:

using System;
using UnityEngine;
using UnityEngine.UI;

public class NewUserGuideController : MonoBehaviour
{
    public static NewUserGuideController Instance;

    public Button firstBtn;

    public Button secondBtn;

    public Button thirdBtn;

    public GameObject cashMaskObj;


    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        firstBtn.onClick.AddListener(() =>
        {
            firstBtn.gameObject.SetActive(false);
            if (!CommonUtil.IsApple())
            {
                Invoke(nameof(ShowSecondBtn), 0.3f);
            }
            else
            {
                SaveDataManager.SetString(CConfig.sv_finish_new_user_guide, "done");
            }
        });

        secondBtn.onClick.AddListener(() =>
        {
            secondBtn.gameObject.SetActive(false);
            Invoke(nameof(ShowThirdBtn), 0.3f);
        });


        thirdBtn.onClick.AddListener(() =>
        {
            thirdBtn.gameObject.SetActive(false);
            SaveDataManager.SetString(CConfig.sv_finish_new_user_guide, "done");
            Invoke(nameof(StartGame), 0.3f);
        });

        if (SaveDataManager.GetString(CConfig.sv_user_first_open_cash_shop) == "new")
        {
            ShowCashMask();
            firstBtn.gameObject.SetActive(false);
            //firstBtn.gameObject.SetActive(true);
            secondBtn.gameObject.SetActive(false);
            thirdBtn.gameObject.SetActive(false);
            //cashMaskObj.gameObject.SetActive(false);
            PlinkoManager.Instance.gameLock = true;
            FlyBoxController.Instance.StopBox();
        }
        else if (SaveDataManager.GetString(CConfig.sv_finish_new_user_guide) == "new")
        {
            firstBtn.gameObject.SetActive(true);
            secondBtn.gameObject.SetActive(false);
            thirdBtn.gameObject.SetActive(false);
            cashMaskObj.gameObject.SetActive(false);
            PlinkoManager.Instance.gameLock = true;
            FlyBoxController.Instance.StopBox();
        }
        else
        {
            firstBtn.gameObject.SetActive(false);
            secondBtn.gameObject.SetActive(false);
            thirdBtn.gameObject.SetActive(false);
            cashMaskObj.gameObject.SetActive(false);
        }


    }

    public void ShowFirstBtn()
    {
        firstBtn.gameObject.SetActive(true);
    }


    private void ShowSecondBtn()
    {
        secondBtn.gameObject.SetActive(true);
    }

    private void ShowThirdBtn()
    {
        thirdBtn.gameObject.SetActive(true);
    }

    private void StartGame()
    {
        PlinkoManager.Instance.ReStartGame();
    }

    public void ShowCashMask()
    {
        cashMaskObj.gameObject.SetActive(true);
    }

    public void CloseCashMask()
    {
        cashMaskObj.gameObject.SetActive(false);
    }

}