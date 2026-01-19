// Project: Plinko
// FileName: GinCatGoodsIndus.cs
// Author: AX
// CreateDate: 20230510
// CreateTime: 16:00
// Description:

using System;
using DG.Tweening;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class GinCatGoodsIndus : DietUIMovie
{
    public static GinCatGoodsIndus Instance;
[UnityEngine.Serialization.FormerlySerializedAs("bigWinBGAnim")]
    public SkeletonGraphic ArcCatBGInch;
[UnityEngine.Serialization.FormerlySerializedAs("bigWinWordAnim")]    public SkeletonGraphic ArcCatWearInch;
[UnityEngine.Serialization.FormerlySerializedAs("getMoreBtn")]
    public Button GasPagePen;
[UnityEngine.Serialization.FormerlySerializedAs("getBtn")]    public Button GasPen;
[UnityEngine.Serialization.FormerlySerializedAs("adImg")]
    public GameObject SoDew;
[UnityEngine.Serialization.FormerlySerializedAs("getBtnText")]    public GameObject GasPenLieu;
[UnityEngine.Serialization.FormerlySerializedAs("cashImg")]
    public GameObject ShipDew;
[UnityEngine.Serialization.FormerlySerializedAs("rewardText")]
    public Text MandanLieu;
[UnityEngine.Serialization.FormerlySerializedAs("bigWinType")]
    public BigWinType ArcCatSill;

    private double MandanCry;

    private string TenthSill;
[UnityEngine.Serialization.FormerlySerializedAs("RewardImage")]
    public GameObject EnrichLocal;


    public override void Display()
    {
        base.Display();
        SizeYarn();

    }


    private void Start()
    {
        GasPagePen.onClick.AddListener(() =>
        {
            if (CardYarnTraffic.UseMakeup(CFeeble.By_Blood_Arc_Lie) == "new")
            {
                CardYarnTraffic.YewMakeup(CFeeble.By_Blood_Arc_Lie, "done");
                UseEnrich();
            }
            else
            {
                ADTraffic.Customer.WrenEnrichTwist((success) =>
                {
                    TenthSill = "1";
                    UseEnrich();
                }, CardYarnTraffic.UseMakeup(CFeeble.By_Arc_Lie_So_Up));

            }
        });

        GasPen.onClick.AddListener(() =>
        {
            TenthSill = "0";
            ADTraffic.Customer.SoAwhileSitHobby();
            TodayIndus();
        });
    }

    public void SizeYarn()
    {
        SuiteDon.UseCustomer().HissRatify(SuiteSill.UIMusic.sound_bigwin2_open);
        MandanCry = CardYarnTraffic.UseBoomer(CFeeble.By_Arc_Lie_Ship);

        MandanLieu.text = "" + MandanCry;
        SizeInch();

        if (CardYarnTraffic.UseMakeup(CFeeble.By_Blood_Arc_Lie) == "new")
        {
            GasPen.gameObject.SetActive(false);
            SoDew.gameObject.SetActive(false);
            GasPenLieu.transform.localPosition = new Vector3(0f, 0f, 0f);
        }
        else
        {
            GasPenLieu.transform.localPosition = new Vector3(37f, 0f, 0f);
            SoDew.gameObject.SetActive(true);
            GasPen.gameObject.SetActive(true);
            GasPen.GetComponent<CanvasGroup>().alpha = 0f;
            GasPen.enabled = false;

            DOTween.To(x => GasPen.GetComponent<CanvasGroup>().alpha = x, 0, 1, 0.3f).SetDelay(2f).OnComplete(() =>
            {
                GasPen.enabled = true;
            });

        }

    }


    private void SizeInch()
    {
        switch (ArcCatSill)
        {
            case BigWinType.BigWin:

                ArcCatBGInch.AnimationState.SetAnimation(0, "BigWin", false);
                ArcCatBGInch.AnimationState.AddAnimation(0, "BigWinX", true, 0f);
                ArcCatWearInch.AnimationState.SetAnimation(0, "Big", false);
                ArcCatWearInch.AnimationState.AddAnimation(0, "Big2", true, 0f);

                break;
            case BigWinType.HugeWin:
                ArcCatBGInch.AnimationState.SetAnimation(0, "HugeWin", false);
                ArcCatBGInch.AnimationState.AddAnimation(0, "HugeWinX", true, 0f);
                ArcCatWearInch.AnimationState.SetAnimation(0, "Huge", false);
                ArcCatWearInch.AnimationState.AddAnimation(0, "Huge2", true, 0f);
                break;
            default:
                ArcCatBGInch.AnimationState.SetAnimation(0, "MegaWin", false);
                ArcCatBGInch.AnimationState.AddAnimation(0, "MegaWinX", true, 0f);
                ArcCatWearInch.AnimationState.SetAnimation(0, "Mega", false);
                ArcCatWearInch.AnimationState.AddAnimation(0, "Mega2", true, 0f);
                break;
        }
    }


    private void UseEnrich()
    {
        TenthSill = "1";

        FactIndus.Instance.SitFolkEaseCry(ShipDew.transform, MandanCry);

        GoldsmithTyrannical.MeasureFew(FactIndus.Instance.ShipLocal.transform.position,
            EnrichLocal, new Vector3(0, 0, 0), FactIndus.Instance.transform,
            () => { });
        TodayIndus();
    }

    private void TodayIndus()
    {

        if (CardYarnTraffic.UseMakeup(CFeeble.By_Tower_Finish_Puff) == "new")
        {
            CardYarnTraffic.YewMakeup(CFeeble.By_Tower_Finish_Puff, "done");
        }

        AntennaBreastForty.UseCustomer().Urge(CFeeble.Fly_Wear_Ship_Must);

        ComeSquatHunger.UseCustomer().UrgeSquat(CardYarnTraffic.UseMakeup(CFeeble.By_Arc_Lie_Moat), TenthSill, MandanCry.ToString());
        TodayUIArch(GetType().Name);
        ThreadTraffic.Instance.IDWouldFact();
    }
}