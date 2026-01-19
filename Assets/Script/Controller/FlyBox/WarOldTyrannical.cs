// Project: HappyBingo
// FileName: WarOldTyrannical.cs
// Author: AX
// CreateDate: 20221124
// CreateTime: 11:39
// Description:

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarOldTyrannical : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("flyBox")]    public GameObject HowOld;

    private int _PontMystique;

    private int _ItalianRace;
[UnityEngine.Serialization.FormerlySerializedAs("isOnFlag")]
    public bool WeSoFeed;

    private Dictionary<RewardType, double> MandanShe;

    public static WarOldTyrannical Instance;


    private void Awake()
    {
        Instance = this;
        _PontMystique = LagFlowDon.instance.FactYarn.bubble_time;
    }

    IEnumerator OldRaceMystique()
    {
        while (WeSoFeed)
        {
            if (_ItalianRace >= _PontMystique)
            {
                _ItalianRace = 0;
                GoldenWarOld();
            }

            _ItalianRace++;
            yield return new WaitForSeconds(1);
        }
    }


    public void UncleHatWouldOld()
    {
        WeSoFeed = true;
        _ItalianRace = 0;
        StartCoroutine(OldRaceMystique());
        GoldenWarOld();
    }

    public void DropOld()
    {
        if (!gameObject.activeInHierarchy) return;
        WeSoFeed = false;
        StopCoroutine(OldRaceMystique());
        if (transform.childCount > 0)
        {
            transform.GetChild(0).GetComponent<WarHunger>().WarGlide();
            transform.GetChild(0).GetComponent<Canvas>().sortingOrder = 90;
            transform.gameObject.SetActive(false);
        }
    }

    public void YewOldPenFungal()
    {
        if (transform.childCount > 0)
        {
            transform.GetChild(0).GetComponent<WarHunger>().YewPenFungal();
        }
    }

    public void YewOldPenDisdain()
    {
        if (transform.childCount > 0)
        {
            transform.GetChild(0).GetComponent<WarHunger>().YewPenDisdain();
        }
    }

    public void PricklyOld()
    {
        gameObject.SetActive(true);
        if (gameObject.activeInHierarchy)
        {
            WeSoFeed = true;
            StartCoroutine(OldRaceMystique());
            if (transform.childCount > 0)
            {
                transform.GetChild(0).GetComponent<WarHunger>().WarExempt();
                transform.GetChild(0).GetComponent<Canvas>().sortingOrder = 120;
                transform.gameObject.SetActive(true);
            }
        }
    }

    public void GoldenWarOld()
    {
        // if (CardYarnTraffic.GetString(CFeeble.sv_firstPlay) == "new"||EndingMine.IsApple()) return;
        if (EndingMine.SoAlong()) return;
        if (CardYarnTraffic.UseMakeup(CFeeble.By_Tower_Oil_Rid) == "new") return;
        GameObject obj = Instantiate(HowOld, transform);
        obj.transform.SetParent(gameObject.transform);
        obj.SetActive(true);
    }

    public void ArgonYarn()
    {
        WeSoFeed = false;
        _ItalianRace = 0;
        if (transform.childCount > 0)
        {
            Destroy(transform.GetChild(0).gameObject);
        }
    }

    public void LaneGoodsIndus()
    {
        ThreadTraffic.Instance.DropFact();

        MandanShe = new Dictionary<RewardType, double>();
        BubbleObjData bubbleObjData = GameUtil.GetBubbleObjData();

        string type = bubbleObjData.BubbleObjType.ToString();
        RewardType MandanSill= (RewardType) Enum.Parse(typeof(RewardType), type);
        MandanShe.Add(MandanSill, bubbleObjData.RewardNum);

        CardYarnTraffic.YewMakeup(CFeeble.By_Design_Lie_Moat, "1012");
        CardYarnTraffic.YewMakeup(CFeeble.By_Design_Lie_So_Up, "6");
        UITraffic.UseCustomer().LaneUIMovie("DirectCatGoodsIndus");
        DirectCatGoodsIndus.Instance.SizeYarn(MandanShe, GetType().Name);
    }
}