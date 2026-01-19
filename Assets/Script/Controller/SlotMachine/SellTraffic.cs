// Project: Plinko
// FileName: SellTraffic.cs
// Author: AX
// CreateDate: 20230512
// CreateTime: 11:26
// Description:

using System;
using System.Collections;
using System.IO;
using DG.Tweening;
using DG.Tweening.Plugins.Options;
using Lofelt.NiceVibrations;
using UnityEngine;

public class SellTraffic : MonoBehaviour
{
    public static SellTraffic Instance;
[UnityEngine.Serialization.FormerlySerializedAs("slotGroup01")]
    public GameObject DirtReply01;
[UnityEngine.Serialization.FormerlySerializedAs("slotGroup02")]    public GameObject DirtReply02;
[UnityEngine.Serialization.FormerlySerializedAs("slotGroup03")]    public GameObject DirtReply03;
[UnityEngine.Serialization.FormerlySerializedAs("inLittleGame")]
    public bool IfMagnetFact;

    private int AllDomainCry;
[UnityEngine.Serialization.FormerlySerializedAs("currentBucketNum")]    public int ItalianDomainCry;


    private SlotObjData DirtTooYarn;

    private bool DairyFeed;
    private bool WeLawn;

    private Sequence DirtFen;

    private void Awake()
    {
        Instance = this;
        AllDomainCry = 8;
        ItalianDomainCry = 0;
        DairyFeed = false;
        WeLawn = false;
    }

    public void OptimalSellReply()
    {
        DirtReply01.transform.localPosition = new Vector3(-125f, 0, 0);
        DirtReply02.transform.localPosition = new Vector3(0, 0, 0);
        DirtReply03.transform.localPosition = new Vector3(125f, 0, 0);

        DirtReply01.GetComponent<SellTooReplyTyrannical>().OptimalYarn();
        DirtReply02.GetComponent<SellTooReplyTyrannical>().OptimalYarn();
        DirtReply03.GetComponent<SellTooReplyTyrannical>().OptimalYarn();
    }

    public void SellDrop()
    {
        WeLawn = true;
        DirtReply01.transform.DOPause();
        DirtReply02.transform.DOPause();
        DirtReply03.transform.DOPause();
    }

    public void SellIDWould()
    {
        WeLawn = false;
        DirtReply01.transform.DOPlay();
        DirtReply02.transform.DOPlay();
        DirtReply03.transform.DOPlay();
    }

    public void WouldSell()
    {
        DirtTooYarn = GameUtil.GetSlotObjData();
        //slotObjData.SlotObjType = SlotObjType.BigWin;
        if (CardYarnTraffic.UseMakeup(CFeeble.By_Blood_Lust_Lie_777) == "new")
        {
            DirtTooYarn.SlotObjType = SlotObjType.BigWin;
            CardYarnTraffic.YewMakeup(CFeeble.By_Blood_Lust_Lie_777, "done");
        }

        if (DirtTooYarn.SlotObjType == SlotObjType.Thanks)
        {
            SlotObjData slotObjData1 = GameUtil.GetSlotObjDataWithOutThanks();
            SlotObjData slotObjData2 = GameUtil.GetSlotObjDataWithOutThanks();
            SlotObjData slotObjData3 = GameUtil.GetSlotObjDataWithOutThanks();
            while (slotObjData1.SlotObjType == slotObjData2.SlotObjType)
            {
                slotObjData2 = GameUtil.GetSlotObjDataWithOutThanks();
            }

            DirtReply01.GetComponent<SellTooReplyTyrannical>().GoldenEnrichToo(slotObjData1);
            DirtReply02.GetComponent<SellTooReplyTyrannical>().GoldenEnrichToo(slotObjData2);
            DirtReply03.GetComponent<SellTooReplyTyrannical>().GoldenEnrichToo(slotObjData3);
        }
        else
        {
            DirtReply01.GetComponent<SellTooReplyTyrannical>().GoldenEnrichToo(DirtTooYarn);
            DirtReply02.GetComponent<SellTooReplyTyrannical>().GoldenEnrichToo(DirtTooYarn);
            DirtReply03.GetComponent<SellTooReplyTyrannical>().GoldenEnrichToo(DirtTooYarn);
        }
    }

    private void RuinSea()
    {
        DairyFeed = true;
        StartCoroutine(nameof(HissSellSuite));
        DirtReply01.transform.DOLocalMoveY(-80f * 28, 2f).OnComplete(() =>
        {
            SuiteDon.UseCustomer().HissRatify(SuiteSill.SceneMusic.sound_slotwheel_stop);
        });
        DirtReply02.transform.DOLocalMoveY(-80f * 28, 2f).SetDelay(0.3f).OnComplete(() =>
        {
            SuiteDon.UseCustomer().HissRatify(SuiteSill.SceneMusic.sound_slotwheel_stop);
        });
        DirtReply03.transform.DOLocalMoveY(-80f * 28, 2f).SetDelay(0.6f).OnComplete(() =>
        {
            SuiteDon.UseCustomer().HissRatify(SuiteSill.SceneMusic.sound_slotwheel_stop);
            DairyFeed = false;
            StopCoroutine(nameof(HissSellSuite));
            Invoke(nameof(UseSellEnrich), 0.2f);
        });
    }


    public void SitDomainCry()
    {
        ItalianDomainCry++;
        if (ItalianDomainCry == AllDomainCry)
        {
            SuiteDon.UseCustomer().HissRatify(SuiteSill.SceneMusic.sound_enter_allbox);
            HissSell();
        }
    }


    public void HissSell()
    {
        DairyFeed = false;
        DomainTraffic.Instance.OptimalCardSill();
        WouldSell();
        RuinSea();
    }


    private void UseSellEnrich()
    {
        int num = (int) DirtTooYarn.RewardNum;
        if (DirtTooYarn.SlotObjType != SlotObjType.Thanks)
        {
            SuiteDon.UseCustomer().HissRatify(SuiteSill.SceneMusic.sound_slot_reward);
            HapticPatterns.PlayPreset(HapticPatterns.PresetType.Success);
        }

        ComeSquatHunger.UseCustomer().UrgeSquat("1003", DirtTooYarn.SlotObjType.ToString());
        switch (DirtTooYarn.SlotObjType)
        {
            case SlotObjType.Ball:
                GoldsmithTyrannical.SellDirect();
                ScoreWallTraffic.Instance.NormGeneWall(num);
                break;
            case SlotObjType.Bomb:
                GoldsmithTyrannical.SellDirect();
                FriendTraffic.Instance.GoldenSellEnrichOfSill(num, PillarObjType.Bomb);
                break;
            case SlotObjType.Cash:
                GoldsmithTyrannical.SellDirect();
                FriendTraffic.Instance.GoldenSellEnrichOfSill(num, PillarObjType.Cash);
                break;
            case SlotObjType.Division:
                GoldsmithTyrannical.SellDirect();
                FriendTraffic.Instance.GoldenSellEnrichOfSill(num, PillarObjType.Division);
                break;
            case SlotObjType.BigWin:
                SuiteDon.UseCustomer().HissRatify(SuiteSill.SceneMusic.sound_slot_777);
                GoldsmithTyrannical.Sell777();
                Invoke(nameof(GinCat777UseEnrich), 2.7f);
                break;
            default:
                Invoke(nameof(LaneAwhileIndus), 0.5f);
                break;
        }

        OptimalSellReply();

        if (DirtTooYarn.SlotObjType != SlotObjType.BigWin)
        {
            OptimalDomain();
        }
    }


    public void OptimalDomain()
    {
        ItalianDomainCry = 0;
        DomainTraffic.Instance.OptimalDomainRoyal();
    }

    private void LaneAwhileIndus()
    {
        if (!IfMagnetFact)
        {
            ThreadTraffic.Instance.DropFact();
            UITraffic.UseCustomer().LaneUIMovie("PageSellIndus");
        }
    }

    void GinCat777UseEnrich()
    {
        FriendTraffic.Instance.GoldenGinCatFriendSill();
        DomainTraffic.Instance.OptimalDomainSill();
        ScoreWallTraffic.Instance.GeneWallOf777(50);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            HissSell();
        }
    }


    IEnumerator HissSellSuite()
    {
        while (DairyFeed)
        {
            if (!WeLawn)
            {
                SuiteDon.UseCustomer().HissRatify(SuiteSill.SceneMusic.sound_slotwheel_rotate, 0.1f);
            }

            yield return new WaitForSeconds(0.1f);
        }
    }
}