// Project: Plinko
// FileName: BaseLottoBallController.cs
// Author: AX
// CreateDate: 20230523
// CreateTime: 11:40
// Description:

using System;
using UnityEngine;

public class BaseLottoBallController : MonoBehaviour
{
    public GameObject cashImg;
    public GameObject goldImg;
    public GameObject amazonImg;
    public UnityEngine.UI.Text text;


    private LottoObjData lottoObjData;


    private Vector3 firstPos;
    
    private void Awake()
    {
        firstPos = transform.localPosition;
    }

    public void ShowReward(LottoObjData obj)
    {
        lottoObjData = obj;
        transform.localPosition = firstPos;
        gameObject.layer = 5;
        switch (lottoObjData.LottoObjType)
        {
            case LottoObjType.Gold:
                text.text = (lottoObjData.RewardNum * GameUtil.GetGoldMulti()).ToString();
                break;
            case LottoObjType.Cash:
                double cashReward = lottoObjData.RewardNum * GameUtil.GetCashMultiWithOutRandom();
                text.text = Math.Round(cashReward, 2).ToString(); 
                break;
            case LottoObjType.Amazon:
                text.text = (lottoObjData.RewardNum * GameUtil.GetAmazonMulti()).ToString();
                break;
        }
        CloseImg();
        ShowImg();
    }


    private void ShowImg()
    {
        switch (lottoObjData.LottoObjType)
        {
            case LottoObjType.Gold:
                goldImg.gameObject.SetActive(true);
                break;
            case LottoObjType.Cash:
                cashImg.gameObject.SetActive(true);
                break;
             default:
                amazonImg.gameObject.SetActive(true);
                break;
            
        }
    }

    private void CloseImg()
    {
        cashImg.gameObject.SetActive(false);
        goldImg.gameObject.SetActive(false);
        amazonImg.gameObject.SetActive(false);
    }


}