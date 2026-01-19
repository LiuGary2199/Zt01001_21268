// Project: Plinko
// FileName: SlotObjController.cs
// Author: AX
// CreateDate: 20230512
// CreateTime: 14:21
// Description:

using System;
using UnityEngine;
using UnityEngine.UI;

public class SlotObjController : MonoBehaviour
{
    public GameObject bombImg;
    public GameObject cashImg;
    public GameObject ballImg;
    public GameObject divisionImg;
    public GameObject bigWinImg;

    public Text numText;

    public SlotObjData slotObjData;


    public void InitDataRandom()
    {
        slotObjData = GameUtil.GetSlotObjDataWithOutThanks();
        InitDataByData(slotObjData);
    }

    public void InitDataByData(SlotObjData targetObj)
    {
        if (CommonUtil.IsApple())
        {
            if (targetObj.SlotObjType == SlotObjType.Cash)
            {
                targetObj.SlotObjType = SlotObjType.Ball;
            }
        }

        slotObjData = targetObj;
        CloseImg();
        ShowImg();
    }


    private void CloseImg()
    {
        bombImg.gameObject.SetActive(false);
        cashImg.gameObject.SetActive(false);
        ballImg.gameObject.SetActive(false);
        divisionImg.gameObject.SetActive(false);
        bigWinImg.gameObject.SetActive(false);
    }


    private void ShowImg()
    {
        switch (slotObjData.SlotObjType)
        {
            case SlotObjType.Bomb:
                bombImg.gameObject.SetActive(true);
                numText.text = slotObjData.RewardNum + "";
                break;
            case SlotObjType.Ball:
                ballImg.gameObject.SetActive(true);
                numText.text = slotObjData.RewardNum + "";
                break;
            case SlotObjType.Cash:
                cashImg.gameObject.SetActive(true);
                numText.text = slotObjData.RewardNum + "";
                break;
            case SlotObjType.Division:
                divisionImg.gameObject.SetActive(true);
                numText.text = slotObjData.RewardNum + "";
                break;
            default:
                bigWinImg.gameObject.SetActive(true);
                numText.text = "";
                break;
        }
    }
}