// Project: Plinko
// FileName: FactIndus.cs
// Author: AX
// CreateDate: 20230504
// CreateTime: 9:55
// Description:

using System;
using com.adjust.sdk;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class FactIndus : DietUIMovie
{
    public static FactIndus Instance;
[UnityEngine.Serialization.FormerlySerializedAs("settingBtn")]
    public Button PreventPen;
[UnityEngine.Serialization.FormerlySerializedAs("cashOutBtn")]
    public Button ShipBusPen;
[UnityEngine.Serialization.FormerlySerializedAs("goldBarBtn")]
    public Button ToneUsePen;
[UnityEngine.Serialization.FormerlySerializedAs("cashBarBtn")]    public Button ShipUsePen;
[UnityEngine.Serialization.FormerlySerializedAs("amazonBarBtn")]    public Button MetricUsePen;
[UnityEngine.Serialization.FormerlySerializedAs("goldText")]
    public Text ToneLieu;
[UnityEngine.Serialization.FormerlySerializedAs("cashText")]    public Text ShipLieu;
[UnityEngine.Serialization.FormerlySerializedAs("amazonText")]    public Text MetricLieu;
[UnityEngine.Serialization.FormerlySerializedAs("goldImage")]
    public Image ToneLocal;
[UnityEngine.Serialization.FormerlySerializedAs("cashImage")]    public Image ShipLocal;
[UnityEngine.Serialization.FormerlySerializedAs("amazonImage")]    public Image MetricLocal;
[UnityEngine.Serialization.FormerlySerializedAs("ballText")]

    public Text CanyLieu;
[UnityEngine.Serialization.FormerlySerializedAs("cdText")]    public Text MeLieu;
[UnityEngine.Serialization.FormerlySerializedAs("goldBigImgOn")]
    public Image ToneGinDewOn;
[UnityEngine.Serialization.FormerlySerializedAs("goldBigProgressImg")]

    public Image ToneGinHardwoodDew;
[UnityEngine.Serialization.FormerlySerializedAs("goldBigBtn")]    public Button ToneGinPen;
[UnityEngine.Serialization.FormerlySerializedAs("flyBoxController")]
    public WarOldTyrannical HowOldTyrannical;
[UnityEngine.Serialization.FormerlySerializedAs("newGuideController")]
    public MudTombVenueTyrannical BegVenueTyrannical;
[UnityEngine.Serialization.FormerlySerializedAs("LevelUpBtn")]

    public Button WheelOxPen;
[UnityEngine.Serialization.FormerlySerializedAs("ScoreBar")]    public GameObject GreetUse;
[UnityEngine.Serialization.FormerlySerializedAs("ScoreProgreessImg")]    public Image GreetProjectorDew;
[UnityEngine.Serialization.FormerlySerializedAs("ScoreLevelText")]    public Text GreetWheelLieu;
[UnityEngine.Serialization.FormerlySerializedAs("NewSettingBtn")]
    public Button MudOverseePen;
[UnityEngine.Serialization.FormerlySerializedAs("TopBtn")]    public GameObject AntPen;
[UnityEngine.Serialization.FormerlySerializedAs("NewTopBtn")]    public GameObject MudAntPen;
[UnityEngine.Serialization.FormerlySerializedAs("NewgoldBarBtn")]
    public Button AnxietyUsePen;
[UnityEngine.Serialization.FormerlySerializedAs("NewcashBarBtn")]    public Button FresherUsePen;
[UnityEngine.Serialization.FormerlySerializedAs("NewamazonBarBtn")]    public Button AlligatorUsePen;
[UnityEngine.Serialization.FormerlySerializedAs("NewgoldText")]    public Text AnxietyLieu;
[UnityEngine.Serialization.FormerlySerializedAs("NewcashText")]    public Text FresherLieu;
[UnityEngine.Serialization.FormerlySerializedAs("NewamazonText")]    public Text AlligatorLieu;
[UnityEngine.Serialization.FormerlySerializedAs("NewgoldImage")]    public Image AnxietyLocal;
[UnityEngine.Serialization.FormerlySerializedAs("NewcashImage")]    public Image FresherLocal;
[UnityEngine.Serialization.FormerlySerializedAs("NewamazonImage")]    public Image AlligatorLocal;
[UnityEngine.Serialization.FormerlySerializedAs("NewballText")]    public Text DismissLieu;
[UnityEngine.Serialization.FormerlySerializedAs("NewcdText")]    public Text BrownLieu;

    private float ItalianPigCry;
    private float AllWallCry;

    private bool PollenGinOccupy;

    [Header("长屏特殊配置")]
[UnityEngine.Serialization.FormerlySerializedAs("CashOutBtn_Long")]    public Button FolkBusPen_Teem; //长屏使用的按钮
[UnityEngine.Serialization.FormerlySerializedAs("CashImage_Long")]    public Image FolkLocal_Teem; //长屏使用的图片
[UnityEngine.Serialization.FormerlySerializedAs("Guide_Mask")]    public CureGripIndus Venue_Grip; //长屏使用的遮罩

    protected override void Awake()
    {
        base.Awake();
        Instance = this;

        //判断屏幕比例 改一些适配
        if ((float)Screen.height / (float)Screen.width >= 2) //长屏
        {
            ShipBusPen.gameObject.SetActive(false);
            ShipBusPen = FolkBusPen_Teem;
            ShipBusPen.gameObject.SetActive(true);
            ShipLocal = FolkLocal_Teem;
            Venue_Grip.AbsorbToo = ShipBusPen.gameObject;
            Venue_Grip.AbsorbDemiseX = 450;
            Venue_Grip.AbsorbDemiseY = 90;
            MudOverseePen.transform.localPosition = new Vector2(475, MudOverseePen.transform.localPosition.y);
        }


        AllWallCry = LagFlowDon.instance.FactYarn.golden_piggy_limit;
        ItalianPigCry = CardYarnTraffic.UseBow(CFeeble.By_Pollen_Shift_Italian);
        PollenGinOccupy = false;
        ToneGinDewOn.gameObject.SetActive(PollenGinOccupy);
    }

    private void Start()
    {
        ShipBusPen.onClick.AddListener(() =>
        {
            if (EndingMine.SoAlong_FolkBus())
                return;

            ThreadTraffic.Instance.DropFact();
            if (CardYarnTraffic.UseMakeup(CFeeble.By_Army_Blood_Name_Ship_Beat) == "new")
            {
                if (CardYarnTraffic.UseMakeup(CFeeble.By_Tower_Oil_Rid) == "new")
                {
                    CardYarnTraffic.YewMakeup(CFeeble.By_Tower_Oil_Rid, "done");
                }

                ComeSquatHunger.UseCustomer().UrgeSquat("1002");
                CardYarnTraffic.YewMakeup(CFeeble.By_Army_Blood_Name_Ship_Beat, "done");
                BegVenueTyrannical.TodayFolkGrip();

                BegVenueTyrannical.LaneTenthPen();
                ThreadTraffic.Instance.DropFact();
            }

            //UITraffic.GetInstance().ShowUIForms(nameof(CashOutPanel));
        });

        ShipUsePen.onClick.AddListener(() =>
        {
            if (EndingMine.SoAlong_FolkBus())
                return;

            ThreadTraffic.Instance.DropFact();
            UITraffic.UseCustomer().LaneUIMovie(nameof(CashOutPanel));
        });
        FresherUsePen.onClick.AddListener(() =>
        {
            if (EndingMine.SoAlong_FolkBus())
                return;

            ThreadTraffic.Instance.DropFact();
            UITraffic.UseCustomer().LaneUIMovie(nameof(CashOutPanel));
        });

        ToneUsePen.onClick.AddListener(() =>
        {
            if (EndingMine.SoAlong_FolkBus())
                return;

            if (EndingMine.SoAlong()) return;
            ThreadTraffic.Instance.DropFact();
            UITraffic.UseCustomer().LaneUIMovie(nameof(CashOutPanel));
        });

        AnxietyUsePen.onClick.AddListener(() =>
        {
            if (EndingMine.SoAlong_FolkBus())
                return;

            if (EndingMine.SoAlong()) return;
            ThreadTraffic.Instance.DropFact();
            UITraffic.UseCustomer().LaneUIMovie(nameof(CashOutPanel));
        });

        MetricUsePen.onClick.AddListener(() =>
        {
            if (EndingMine.SoAlong_FolkBus())
                return;

            if (EndingMine.SoAlong()) return;
            ThreadTraffic.Instance.DropFact();
            UITraffic.UseCustomer().LaneUIMovie(nameof(CashOutPanel));
        });
        AlligatorUsePen.onClick.AddListener(() =>
        {
            if (EndingMine.SoAlong_FolkBus())
                return;

            if (EndingMine.SoAlong()) return;
            ThreadTraffic.Instance.DropFact();
            UITraffic.UseCustomer().LaneUIMovie(nameof(CashOutPanel));
        });

        PreventPen.onClick.AddListener(() =>
        {
            ThreadTraffic.Instance.DropFact();
            WickUIArch(nameof(MudOverseeIndus));
            // OpenUIForm("StintIndus");
        });
        MudOverseePen.onClick.AddListener(() =>
        {
            ThreadTraffic.Instance.DropFact();
            WickUIArch(nameof(OverseeIndus));
            // OpenUIForm("StintIndus");
        });

        ToneGinPen.onClick.AddListener(() =>
        {
            if (!PollenGinOccupy)
            {
                I2.Loc.LocalizedString str = "Golden Piggy Not Full";
                OasisTraffic.UseCustomer().LaneOasis(str + " \n" + ItalianPigCry + " / " + AllWallCry);
            }
            else
            {
                ThreadTraffic.Instance.DropFact();
                WickUIArch(nameof(AnimalMountGoodsIndus));
            }
        });


        AntennaBreastForty.UseCustomer().Squirrel(CFeeble.ID_FactPublish,
            (messageData) =>
            {
                ThreadTraffic.Instance.IDWouldFact();
                OptimalAfraidYarn();
            });

        // AntennaBreastForty.GetInstance().Register(CFeeble.msg_show_cash_mask,
        //     (messageData) =>
        //     {
        //         if (CardYarnTraffic.GetString(CFeeble.sv_user_first_open_cash_shop) == "new")
        //         {
        //             Invoke(nameof(ShowCashMask), 0.5f);
        //         }

        //         if (CardYarnTraffic.GetString(CFeeble.sv_user_first_open_cash_shop) == "done")
        //         {
        //             if (CardYarnTraffic.GetString(CFeeble.sv_user_show_rate_us) == "new")
        //             {
        //                 Invoke(nameof(ShowRateUsPanel), 1f);
        //             }
        //         }
        //     });

        // 小球升级按钮
        WheelOxPen.onClick.AddListener(() =>
        {
            UITraffic.UseCustomer().LaneUIMovie(nameof(WallWheelOxIndus));
        });


        SizeYarn();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            UITraffic.UseCustomer().LaneUIMovie(nameof(StintIndus));
        }
    }

    public override void Display()
    {
        base.Display();
        ShipBusPen.gameObject.SetActive(!EndingMine.SoAlong());
        ShipUsePen.gameObject.SetActive(!EndingMine.SoAlong());
        MetricUsePen.gameObject.SetActive(!EndingMine.SoAlong());
        ToneGinPen.gameObject.SetActive(!EndingMine.SoAlong());

        PreventPen.gameObject.SetActive(EndingMine.SoAlong());
        MudOverseePen.gameObject.SetActive(!EndingMine.SoAlong());
        AntPen.SetActive(EndingMine.SoAlong());
        MudAntPen.SetActive(!EndingMine.SoAlong());

        WheelOxPen.gameObject.SetActive(EndingMine.SoAlong());
        GreetUse.SetActive(EndingMine.SoAlong());

        print("adid: " + Adjust.getAdid());

        if (EndingMine.SoAlong())
        {
            // cdText.GetComponent<RectTransform>().localPosition = new Vector3(-167, 0, 0);
        }
        else
        {
            // cdText.GetComponent<RectTransform>().localPosition = new Vector3(24, -85, 0);
            // NewcdText.GetComponent<RectTransform>().localPosition = new Vector3(24, 0, 0);
        }
    }


    private void LaneFolkGrip()
    {
        if (EndingMine.SoAlong_FolkBus()) return;

        // 暂停 小球移动
        SellTraffic.Instance.SellDrop();

        ScoreWallTraffic.Instance.DropScoreWall();
        WarOldTyrannical.Instance.DropOld();
        BefitRaceTraffic.Instance.DropBefit();
        ThreadTraffic.Instance.PuffCart = true;
        BegVenueTyrannical.LaneFolkGrip();
    }

    private void LaneHerdUsIndus()
    {
        CardYarnTraffic.YewMakeup(CFeeble.By_Army_show_Gist_An, "done");
        if (EndingMine.SoAlong_FolkBus()) return;
#if UNITY_IOS
        ThreadTraffic.Instance.DropFact();
        WickUIArch("HerdIfIndus");
#endif
    }


    private void OptimalAfraidYarn()
    {
        ToneLieu.text = FactYarnTraffic.UseCustomer().UsePrey() + "";
        AnxietyLieu.text = FactYarnTraffic.UseCustomer().UsePrey() + "";
        ShipLieu.text = FactYarnTraffic.UseCustomer().UseFolk() + "";
        FresherLieu.text = FactYarnTraffic.UseCustomer().UseFolk() + "";
        MetricLieu.text = FactYarnTraffic.UseCustomer().UseColony() + "";
    }


    private void SizeYarn()
    {
        OptimalGin();
        OptimalAfraidYarn();
        HowOldTyrannical.UncleHatWouldOld();
    }

    public void ArgonAnimalMount()
    {
        PollenGinOccupy = false;
        ToneGinDewOn.gameObject.SetActive(PollenGinOccupy);
        ItalianPigCry = 0;
        CardYarnTraffic.YewBow(CFeeble.By_Pollen_Shift_Italian, 0);
        OptimalGin();
    }

    public void SitAnimalGinCry()
    {
        if (PollenGinOccupy) return;
        ItalianPigCry++;
        OptimalGin();
    }

    private void OptimalGin()
    {
        CardYarnTraffic.YewBow(CFeeble.By_Pollen_Shift_Italian, (int)ItalianPigCry);
        ToneGinHardwoodDew.fillAmount = ItalianPigCry / AllWallCry;
        if (ItalianPigCry == AllWallCry)
        {
            ComeSquatHunger.UseCustomer().UrgeSquat("1013");
            PollenGinOccupy = true;
            ToneGinDewOn.gameObject.SetActive(PollenGinOccupy);
        }
    }


    public void SitPreyEaseCry(Transform imgTransform, double gold)
    {
        // SuiteDon.GetInstance().PlayEffect(SuiteSill.UIMusic.SFX_Coin);
        FactYarnTraffic.UseCustomer().SitPrey(gold);
        PreySitGoldsmith(imgTransform, 5);
    }

    public void SitFolkEaseCry(Transform imgTransform, double cash)
    {
        // SuiteDon.GetInstance().PlayEffect(SuiteSill.UIMusic.SFX_Cash);
        FactYarnTraffic.UseCustomer().SitFolk(cash);
        //CashAddAnimation(imgTransform, 5);
    }

    public void SitColonyEaseCry(Transform imgTransform, double amazon)
    {
        // SuiteDon.GetInstance().PlayEffect(SuiteSill.UIMusic.SFX_Cash);
        FactYarnTraffic.UseCustomer().SitColony(amazon);
        ColonySitGoldsmith(imgTransform, 5);
    }


    public void SitPrey(double gold)
    {
        FactYarnTraffic.UseCustomer().SitPrey(gold);
        PreySitGoldsmith(null, 1);
    }

    public void SitFolk(double cash)
    {
        FactYarnTraffic.UseCustomer().SitFolk(cash);
        //CashAddAnimation(null, cash);
    }

    public void SitColony(double amazon)
    {
        FactYarnTraffic.UseCustomer().SitColony(amazon);
        ColonySitGoldsmith(null, amazon);
    }

    // 刷新分数
    public void OptimalGreet()
    {
        int score = FriendAlongTraffic.Instance.AthleteGreet;
        int levelScore = FriendAlongTraffic.Instance.CanoeGreet;
        float fillAmount = (float)score / levelScore;
        GreetProjectorDew.DOFillAmount(fillAmount, 0.5f);
        GreetWheelLieu.text = (FactYarnTraffic.UseCustomer().UseWheel() + 1).ToString();
    }

    // 加 金币动画
    private void PreySitGoldsmith(Transform startTransform, double num)
    {
        if (!EndingMine.SoAlong())
        {
            SitGoldsmith(startTransform, AnxietyLocal.transform, AnxietyLocal.gameObject, AnxietyLieu,
                FactYarnTraffic.UseCustomer().UsePrey(), num);
        }
        else
        {
            SitGoldsmith(startTransform, ToneLocal.transform, ToneLocal.gameObject, ToneLieu,
                FactYarnTraffic.UseCustomer().UsePrey(), num);
        }
    }

    //  加现金动画
    private void FolkSitGoldsmith(Transform startTransform, double num)
    {
        if (!EndingMine.SoAlong())
        {
            SitGoldsmith(startTransform, FresherLocal.transform, FresherLocal.gameObject, FresherLieu,
            FactYarnTraffic.UseCustomer().UseFolk(), num);
        }
        else
        {
            SitGoldsmith(startTransform, ShipLocal.transform, ShipLocal.gameObject, ShipLieu,
                       FactYarnTraffic.UseCustomer().UseFolk(), num);
        }
    }

    // 加亚马逊币动画
    private void ColonySitGoldsmith(Transform startTransform, double num)
    {
        if (!EndingMine.SoAlong())
        {
            SitGoldsmith(startTransform, AlligatorLocal.transform, AlligatorLocal.gameObject, AlligatorLieu,
                FactYarnTraffic.UseCustomer().UseColony(), num);
        }
        else
        {
            SitGoldsmith(startTransform, MetricLocal.transform, MetricLocal.gameObject, MetricLieu,
                FactYarnTraffic.UseCustomer().UseColony(), num);
        }
    }

    // // 碎片动画
    // private void PuzzleAddAnimation(GameObject puzzleObj, double num)
    // {
    //     GoldsmithTyrannical.GoldMoveBest(puzzleImg.gameObject, Mathf.Max((int) num, 1), puzzleObj.transform,
    //         puzzleBtn.transform,
    //         () => { });
    // }
    //

    // 动画基类
    private void SitGoldsmith(Transform startTransform, Transform endTransform, GameObject icon, Text text,
        double textValue, double num)
    {
        if (startTransform != null)
        {
            GoldsmithTyrannical.PreyRuinShoe(icon, Mathf.Max((int)num, 1), startTransform, endTransform,
                () =>
                {
                    double parsedValue = ParseBoomer(text.text);
                    GoldsmithTyrannical.AstuteAgency(parsedValue, textValue, 0.1f, text,
                        () => { text.text = AgencyMine.BoomerMyFog(textValue); });
                });
        }
        else
        {
            double parsedValue = ParseBoomer(text.text);
            GoldsmithTyrannical.AstuteAgency(parsedValue, textValue, 0.1f, text,
                () => { text.text = AgencyMine.BoomerMyFog(textValue); });
        }
    }

    private double ParseBoomer(string s)
    {
        if (string.IsNullOrEmpty(s))
            return 0;
        double result;
        if (double.TryParse(s, out result))
            return result;
        // 尝试将逗号替换为点后解析
        s = s.Replace(",", ".");
        if (double.TryParse(s, out result))
            return result;
        // 如果上一步失败，尝试将点替换为逗号后解析
        s = s.Replace(".", ",");
        return double.TryParse(s, out result) ? result : 0;
    }
}