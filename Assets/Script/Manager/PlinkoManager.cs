// Project: Plinko
// FileName: PlinkoManager.cs
// Author: AX
// CreateDate: 20230504
// CreateTime: 10:08
// Description:

using System;
using UnityEngine;

public class PlinkoManager : MonoBehaviour
{
    public static PlinkoManager Instance;

    public GameObject clickArea;
    public GameObject FX_Group;
    public GameObject FX_StunGroup;
    public GameObject FX_VFX_Buff_Cast;
    public GameObject FX_ExplosionRoundFire;
    public GameObject FX_Hit_light;
    public GameObject FX_SlotGroup;
    public GameObject TextGroup;

    public GameObject pillarGroup;
    public GameObject steelGroup;
    
    public MovingStoneController movingStone;
    public WallManager wallManager;
    public bool gameLock;
    
    
    private void Awake()
    {
        Instance = this;
    }


    private void Start()
    {
        // clickArea.gameObject.SetActive(true);
        
        MessageCenterLogic.GetInstance().Register(CConfig.msg_close_panel_and_start, (messageData) =>
        {
            ReStartGame();
        });
        
    }




    public void StopGame()
    {
        gameLock = true;
        // 禁止 点击投放钢球
        // clickArea.gameObject.SetActive(false);
        // 暂停 横版移动
        movingStone.StopMoving();
        // 暂停 小球移动
        if (SlotManager.Instance != null)
        {
            SlotManager.Instance.SlotStop();
        }

        SteelBallManager.Instance.StopSteelBall();
        FlyBoxController.Instance.StopBox();
        FeverTimeManager.Instance.StopFever();
        pillarGroup.gameObject.SetActive(false);
        steelGroup.gameObject.SetActive(false);
        ADManager.Instance.PauseTimeInterstitial();

       // wallManager.RefreshWalls();
    }

    public void ReStartGame()
    {
        gameLock = false;
        if (SlotManager.Instance != null)
        {
            SlotManager.Instance.SlotReStart();
        }
        // clickArea.gameObject.SetActive(true);
        movingStone.ReStartMoving();
        FlyBoxController.Instance.RestartBox();
        pillarGroup.gameObject.SetActive(true);
        steelGroup.gameObject.SetActive(true);
        SteelBallManager.Instance.ReStartSteelBall();
        FeverTimeManager.Instance.ReStartFeverTime();
        ADManager.Instance.ResumeTimeInterstitial();
        SteelBallManager.Instance.SetSteelBallLock();

    }

    public void ToNorthVoteApple()
    {
        gameLock = false;
        movingStone.ReStartMoving();
        pillarGroup.gameObject.SetActive(true);
        steelGroup.gameObject.SetActive(true);
        SteelBallManager.Instance.ReStartSteelBall();
        FeverTimeManager.Instance.ReStartFeverTime();
        ADManager.Instance.ResumeTimeInterstitial();
        SteelBallManager.Instance.SetSteelBallLock();
    }
}