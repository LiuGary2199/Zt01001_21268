// Project: Plinko
// FileName: MudTombVenueTyrannical.cs
// Author: AX
// CreateDate: 20230526
// CreateTime: 15:28
// Description:

using System;
using UnityEngine;
using UnityEngine.UI;

public class MudTombVenueTyrannical : MonoBehaviour
{
    public static MudTombVenueTyrannical Instance;
[UnityEngine.Serialization.FormerlySerializedAs("firstBtn")]
    public Button BloodPen;
[UnityEngine.Serialization.FormerlySerializedAs("secondBtn")]
    public Button AnywayPen;
[UnityEngine.Serialization.FormerlySerializedAs("thirdBtn")]
    public Button LomasPen;
[UnityEngine.Serialization.FormerlySerializedAs("cashMaskObj")]
    public GameObject ShipGripToo;


    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        BloodPen.onClick.AddListener(() =>
        {
            BloodPen.gameObject.SetActive(false);
            if (!EndingMine.SoAlong())
            {
                Invoke(nameof(LaneSteppePen), 0.3f);
            }
            else
            {
                CardYarnTraffic.YewMakeup(CFeeble.By_Hungry_Beg_Army_Agree, "done");
            }
        });

        AnywayPen.onClick.AddListener(() =>
        {
            AnywayPen.gameObject.SetActive(false);
            Invoke(nameof(LaneThirdPen), 0.3f);
        });


        LomasPen.onClick.AddListener(() =>
        {
            LomasPen.gameObject.SetActive(false);
            CardYarnTraffic.YewMakeup(CFeeble.By_Hungry_Beg_Army_Agree, "done");
            Invoke(nameof(WouldFact), 0.3f);
        });

        if (CardYarnTraffic.UseMakeup(CFeeble.By_Army_Blood_Name_Ship_Beat) == "new")
        {
            LaneFolkGrip();
            BloodPen.gameObject.SetActive(false);
            //firstBtn.gameObject.SetActive(true);
            AnywayPen.gameObject.SetActive(false);
            LomasPen.gameObject.SetActive(false);
            //cashMaskObj.gameObject.SetActive(false);
            ThreadTraffic.Instance.PuffCart = true;
            WarOldTyrannical.Instance.DropOld();
        }
        else if (CardYarnTraffic.UseMakeup(CFeeble.By_Hungry_Beg_Army_Agree) == "new")
        {
            BloodPen.gameObject.SetActive(true);
            AnywayPen.gameObject.SetActive(false);
            LomasPen.gameObject.SetActive(false);
            ShipGripToo.gameObject.SetActive(false);
            ThreadTraffic.Instance.PuffCart = true;
            WarOldTyrannical.Instance.DropOld();
        }
        else
        {
            BloodPen.gameObject.SetActive(false);
            AnywayPen.gameObject.SetActive(false);
            LomasPen.gameObject.SetActive(false);
            ShipGripToo.gameObject.SetActive(false);
        }


    }

    public void LaneTenthPen()
    {
        BloodPen.gameObject.SetActive(true);
    }


    private void LaneSteppePen()
    {
        AnywayPen.gameObject.SetActive(true);
    }

    private void LaneThirdPen()
    {
        LomasPen.gameObject.SetActive(true);
    }

    private void WouldFact()
    {
        ThreadTraffic.Instance.IDWouldFact();
    }

    public void LaneFolkGrip()
    {
        if (EndingMine.SoAlong())
        {
            return;
        }
        ShipGripToo.gameObject.SetActive(true);
    }

    public void TodayFolkGrip()
    {
        ShipGripToo.gameObject.SetActive(false);
    }

}