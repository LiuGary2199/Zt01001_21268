// Project: Plinko
// FileName: MoreSlotPanel.cs
// Author: AX
// CreateDate: 20230510
// CreateTime: 9:23
// Description:

using System;
using UnityEngine;
using UnityEngine.UI;

public class MoreSlotPanel : BaseUIForms
{
    public Button closeBtn;
    public Button getBtn;


    public GameObject getBtnText;
    public GameObject adImg;


    private string eventType;

    private void Start()
    {
        closeBtn.onClick.AddListener(() =>
        {
            eventType = "0";
            ADManager.Instance.NoThanksAddCount();
            CloseThisPanel();
        });

        getBtn.onClick.AddListener(() =>
        {
            if (SaveDataManager.GetString(CConfig.sv_first_slot_again) == "new")
            {
                SaveDataManager.SetString(CConfig.sv_first_slot_again, "done");
                GetReward();
            }
            else
            {
                ADManager.Instance.playRewardVideo((success) => { GetReward(); }, "1");
            }
        });
    }

    public override void Display()
    {
        base.Display();

        if (SaveDataManager.GetString(CConfig.sv_first_slot_again) == "new")
        {
            adImg.gameObject.SetActive(false);
            getBtnText.transform.localPosition = new Vector3(0f, 0f, 0f);
        }
        else
        {
            getBtnText.transform.localPosition = new Vector3(37f, 0f, 0f);
            adImg.gameObject.SetActive(true);
        }
    }


    private void GetReward()
    {
        eventType = "1";
        SlotManager.Instance.PlaySlot();
        CloseThisPanel();
    }


    private void CloseThisPanel()
    {
        PostEventScript.GetInstance().SendEvent("1004", eventType);
        CloseUIForm(GetType().Name);
        PlinkoManager.Instance.ReStartGame();
    }
}