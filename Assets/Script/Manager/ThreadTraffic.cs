// Project: Plinko
// FileName: ThreadTraffic.cs
// Author: AX
// CreateDate: 20230504
// CreateTime: 10:08
// Description:

using System;
using UnityEngine;

public class ThreadTraffic : MonoBehaviour
{
    public static ThreadTraffic Instance;
[UnityEngine.Serialization.FormerlySerializedAs("clickArea")]
    public GameObject DrakeFate;
[UnityEngine.Serialization.FormerlySerializedAs("FX_Group")]    public GameObject FX_Reply;
[UnityEngine.Serialization.FormerlySerializedAs("FX_StunGroup")]    public GameObject FX_WhomReply;
[UnityEngine.Serialization.FormerlySerializedAs("FX_VFX_Buff_Cast")]    public GameObject FX_VFX_Buff_Tint;
[UnityEngine.Serialization.FormerlySerializedAs("FX_ExplosionRoundFire")]    public GameObject FX_CongenialSmearBarb;
[UnityEngine.Serialization.FormerlySerializedAs("FX_Hit_light")]    public GameObject FX_Sty_Relic;
[UnityEngine.Serialization.FormerlySerializedAs("FX_SlotGroup")]    public GameObject FX_SellReply;
[UnityEngine.Serialization.FormerlySerializedAs("TextGroup")]    public GameObject LieuReply;
[UnityEngine.Serialization.FormerlySerializedAs("pillarGroup")]
    public GameObject TundraReply;
[UnityEngine.Serialization.FormerlySerializedAs("steelGroup")]    public GameObject FollyReply;
[UnityEngine.Serialization.FormerlySerializedAs("movingStone")]    
    public PromptPlantTyrannical GrainyPlant;
[UnityEngine.Serialization.FormerlySerializedAs("wallManager")]    public CoalTraffic HireTraffic;
[UnityEngine.Serialization.FormerlySerializedAs("gameLock")]    public bool PuffCart;
    
    
    private void Awake()
    {
        Instance = this;
    }


    private void Start()
    {
        // clickArea.gameObject.SetActive(true);
        
        AntennaBreastForty.UseCustomer().Squirrel(CFeeble.msg_Adopt_Quill_and_Tower, (messageData) =>
        {
            IDWouldFact();
        });
        
    }




    public void DropFact()
    {
        PuffCart = true;
        // 禁止 点击投放钢球
        // clickArea.gameObject.SetActive(false);
        // 暂停 横版移动
        GrainyPlant.DropPrompt();
        // 暂停 小球移动
        if (SellTraffic.Instance != null)
        {
            SellTraffic.Instance.SellDrop();
        }

        ScoreWallTraffic.Instance.DropScoreWall();
        WarOldTyrannical.Instance.DropOld();
        BefitRaceTraffic.Instance.DropBefit();
        TundraReply.gameObject.SetActive(false);
        FollyReply.gameObject.SetActive(false);
        ADTraffic.Customer.GlideRaceRhythmically();

       // wallManager.RefreshWalls();
    }

    public void IDWouldFact()
    {
        PuffCart = false;
        if (SellTraffic.Instance != null)
        {
            SellTraffic.Instance.SellIDWould();
        }
        // clickArea.gameObject.SetActive(true);
        GrainyPlant.ReWouldPrompt();
        WarOldTyrannical.Instance.PricklyOld();
        TundraReply.gameObject.SetActive(true);
        FollyReply.gameObject.SetActive(true);
        ScoreWallTraffic.Instance.IDWouldScoreWall();
        BefitRaceTraffic.Instance.IDWouldBefitRace();
        ADTraffic.Customer.ExemptRaceRhythmically();
        ScoreWallTraffic.Instance.YewScoreWallCart();

    }

    public void MyCouldWeedAlong()
    {
        PuffCart = false;
        GrainyPlant.ReWouldPrompt();
        TundraReply.gameObject.SetActive(true);
        FollyReply.gameObject.SetActive(true);
        ScoreWallTraffic.Instance.IDWouldScoreWall();
        BefitRaceTraffic.Instance.IDWouldBefitRace();
        ADTraffic.Customer.ExemptRaceRhythmically();
        ScoreWallTraffic.Instance.YewScoreWallCart();
    }
}