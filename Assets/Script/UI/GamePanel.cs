// Project: Plinko
// FileName: GamePanel.cs
// Author: AX
// CreateDate: 20230504
// CreateTime: 9:55
// Description:

using System;
using com.adjust.sdk;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class GamePanel : BaseUIForms
{
    public static GamePanel Instance;

    public Button settingBtn;

    public Button cashOutBtn;

    public Button goldBarBtn;
    public Button cashBarBtn;
    public Button amazonBarBtn;

    public Text goldText;
    public Text cashText;
    public Text amazonText;

    public Image goldImage;
    public Image cashImage;
    public Image amazonImage;


    public Text ballText;
    public Text cdText;

    public Image goldBigImgOn;


    public Image goldBigProgressImg;
    public Button goldBigBtn;

    public FlyBoxController flyBoxController;

    public NewUserGuideController newGuideController;


    public Button LevelUpBtn;
    public GameObject ScoreBar;
    public Image ScoreProgreessImg;
    public Text ScoreLevelText;

    public Button NewSettingBtn;
    public GameObject TopBtn;
    public GameObject NewTopBtn;

    public Button NewgoldBarBtn;
    public Button NewcashBarBtn;
    public Button NewamazonBarBtn;
    public Text NewgoldText;
    public Text NewcashText;
    public Text NewamazonText;
    public Image NewgoldImage;
    public Image NewcashImage;
    public Image NewamazonImage;
    public Text NewballText;
    public Text NewcdText;

    private float currentPigNum;
    private float maxBallNum;

    private bool goldenPigStatus;

    [Header("长屏特殊配置")]
    public Button CashOutBtn_Long; //长屏使用的按钮
    public Image CashImage_Long; //长屏使用的图片
    public RectMaskPanel Guide_Mask; //长屏使用的遮罩

    protected override void Awake()
    {
        base.Awake();
        Instance = this;

        //判断屏幕比例 改一些适配
        if ((float)Screen.height / (float)Screen.width >= 2) //长屏
        {
            cashOutBtn.gameObject.SetActive(false);
            cashOutBtn = CashOutBtn_Long;
            cashOutBtn.gameObject.SetActive(true);
            cashImage = CashImage_Long;
            Guide_Mask.targetObj = cashOutBtn.gameObject;
            Guide_Mask.targetOffsetX = 450;
            Guide_Mask.targetOffsetY = 90;
            NewSettingBtn.transform.localPosition = new Vector2(475, NewSettingBtn.transform.localPosition.y);
        }


        maxBallNum = NetInfoMgr.instance.GameData.golden_piggy_limit;
        currentPigNum = SaveDataManager.GetInt(CConfig.sv_golden_piggy_current);
        goldenPigStatus = false;
        goldBigImgOn.gameObject.SetActive(goldenPigStatus);
    }

    private void Start()
    {
        cashOutBtn.onClick.AddListener(() =>
        {
            if (CommonUtil.IsApple_CashOut())
                return;

            PlinkoManager.Instance.StopGame();
            if (SaveDataManager.GetString(CConfig.sv_user_first_open_cash_shop) == "new")
            {
                if (SaveDataManager.GetString(CConfig.sv_start_fiy_box) == "new")
                {
                    SaveDataManager.SetString(CConfig.sv_start_fiy_box, "done");
                }

                PostEventScript.GetInstance().SendEvent("1002");
                SaveDataManager.SetString(CConfig.sv_user_first_open_cash_shop, "done");
                newGuideController.CloseCashMask();

                newGuideController.ShowFirstBtn();
                PlinkoManager.Instance.StopGame();
            }

            //UIManager.GetInstance().ShowUIForms(nameof(CashOutPanel));
        });

        cashBarBtn.onClick.AddListener(() =>
        {
            if (CommonUtil.IsApple_CashOut())
                return;

            PlinkoManager.Instance.StopGame();
            UIManager.GetInstance().ShowUIForms(nameof(CashOutPanel));
        });
        NewcashBarBtn.onClick.AddListener(() =>
        {
            if (CommonUtil.IsApple_CashOut())
                return;

            PlinkoManager.Instance.StopGame();
            UIManager.GetInstance().ShowUIForms(nameof(CashOutPanel));
        });

        goldBarBtn.onClick.AddListener(() =>
        {
            if (CommonUtil.IsApple_CashOut())
                return;

            if (CommonUtil.IsApple()) return;
            PlinkoManager.Instance.StopGame();
            UIManager.GetInstance().ShowUIForms(nameof(CashOutPanel));
        });

        NewgoldBarBtn.onClick.AddListener(() =>
        {
            if (CommonUtil.IsApple_CashOut())
                return;

            if (CommonUtil.IsApple()) return;
            PlinkoManager.Instance.StopGame();
            UIManager.GetInstance().ShowUIForms(nameof(CashOutPanel));
        });

        amazonBarBtn.onClick.AddListener(() =>
        {
            if (CommonUtil.IsApple_CashOut())
                return;

            if (CommonUtil.IsApple()) return;
            PlinkoManager.Instance.StopGame();
            UIManager.GetInstance().ShowUIForms(nameof(CashOutPanel));
        });
        NewamazonBarBtn.onClick.AddListener(() =>
        {
            if (CommonUtil.IsApple_CashOut())
                return;

            if (CommonUtil.IsApple()) return;
            PlinkoManager.Instance.StopGame();
            UIManager.GetInstance().ShowUIForms(nameof(CashOutPanel));
        });

        settingBtn.onClick.AddListener(() =>
        {
            PlinkoManager.Instance.StopGame();
            OpenUIForm(nameof(NewSettingPanel));
            // OpenUIForm("LottoPanel");
        });
        NewSettingBtn.onClick.AddListener(() =>
        {
            PlinkoManager.Instance.StopGame();
            OpenUIForm(nameof(SettingPanel));
            // OpenUIForm("LottoPanel");
        });

        goldBigBtn.onClick.AddListener(() =>
        {
            if (!goldenPigStatus)
            {
                I2.Loc.LocalizedString str = "Golden Piggy Not Full";
                ToastManager.GetInstance().ShowToast(str + " \n" + currentPigNum + " / " + maxBallNum);
            }
            else
            {
                PlinkoManager.Instance.StopGame();
                OpenUIForm(nameof(GoldenPiggyBonusPanel));
            }
        });


        MessageCenterLogic.GetInstance().Register(CConfig.mg_GameSuspend,
            (messageData) =>
            {
                PlinkoManager.Instance.ReStartGame();
                RefreshWalletData();
            });

        // MessageCenterLogic.GetInstance().Register(CConfig.msg_show_cash_mask,
        //     (messageData) =>
        //     {
        //         if (SaveDataManager.GetString(CConfig.sv_user_first_open_cash_shop) == "new")
        //         {
        //             Invoke(nameof(ShowCashMask), 0.5f);
        //         }

        //         if (SaveDataManager.GetString(CConfig.sv_user_first_open_cash_shop) == "done")
        //         {
        //             if (SaveDataManager.GetString(CConfig.sv_user_show_rate_us) == "new")
        //             {
        //                 Invoke(nameof(ShowRateUsPanel), 1f);
        //             }
        //         }
        //     });

        // 小球升级按钮
        LevelUpBtn.onClick.AddListener(() =>
        {
            UIManager.GetInstance().ShowUIForms(nameof(BallLevelUpPanel));
        });


        InitData();
    }


    public override void Display()
    {
        base.Display();
        cashOutBtn.gameObject.SetActive(!CommonUtil.IsApple());
        cashBarBtn.gameObject.SetActive(!CommonUtil.IsApple());
        amazonBarBtn.gameObject.SetActive(!CommonUtil.IsApple());
        goldBigBtn.gameObject.SetActive(!CommonUtil.IsApple());

        settingBtn.gameObject.SetActive(CommonUtil.IsApple());
        NewSettingBtn.gameObject.SetActive(!CommonUtil.IsApple());
        TopBtn.SetActive(CommonUtil.IsApple());
        NewTopBtn.SetActive(!CommonUtil.IsApple());

        LevelUpBtn.gameObject.SetActive(CommonUtil.IsApple());
        ScoreBar.SetActive(CommonUtil.IsApple());

        print("adid: " + Adjust.getAdid());

        if (CommonUtil.IsApple())
        {
            // cdText.GetComponent<RectTransform>().localPosition = new Vector3(-167, 0, 0);
        }
        else
        {
            // cdText.GetComponent<RectTransform>().localPosition = new Vector3(24, -85, 0);
            // NewcdText.GetComponent<RectTransform>().localPosition = new Vector3(24, 0, 0);
        }
    }


    private void ShowCashMask()
    {
        if (CommonUtil.IsApple_CashOut()) return;

        // 暂停 小球移动
        SlotManager.Instance.SlotStop();

        SteelBallManager.Instance.StopSteelBall();
        FlyBoxController.Instance.StopBox();
        FeverTimeManager.Instance.StopFever();
        PlinkoManager.Instance.gameLock = true;
        newGuideController.ShowCashMask();
    }

    private void ShowRateUsPanel()
    {
        SaveDataManager.SetString(CConfig.sv_user_show_rate_us, "done");
        if (CommonUtil.IsApple_CashOut()) return;
#if UNITY_IOS
        PlinkoManager.Instance.StopGame();
        OpenUIForm("RateUsPanel");
#endif
    }


    private void RefreshWalletData()
    {
        goldText.text = GameDataManager.GetInstance().GetGold() + "";
        NewgoldText.text = GameDataManager.GetInstance().GetGold() + "";
        cashText.text = GameDataManager.GetInstance().GetCash() + "";
        NewcashText.text = GameDataManager.GetInstance().GetCash() + "";
        amazonText.text = GameDataManager.GetInstance().GetAmazon() + "";
    }


    private void InitData()
    {
        RefreshPig();
        RefreshWalletData();
        flyBoxController.ResetAndStartBox();
    }

    public void ClearGoldenPiggy()
    {
        goldenPigStatus = false;
        goldBigImgOn.gameObject.SetActive(goldenPigStatus);
        currentPigNum = 0;
        SaveDataManager.SetInt(CConfig.sv_golden_piggy_current, 0);
        RefreshPig();
    }

    public void AddGoldenPigNum()
    {
        if (goldenPigStatus) return;
        currentPigNum++;
        RefreshPig();
    }

    private void RefreshPig()
    {
        SaveDataManager.SetInt(CConfig.sv_golden_piggy_current, (int)currentPigNum);
        goldBigProgressImg.fillAmount = currentPigNum / maxBallNum;
        if (currentPigNum == maxBallNum)
        {
            PostEventScript.GetInstance().SendEvent("1013");
            goldenPigStatus = true;
            goldBigImgOn.gameObject.SetActive(goldenPigStatus);
        }
    }


    public void AddGoldWithNum(Transform imgTransform, double gold)
    {
        // MusicMgr.GetInstance().PlayEffect(MusicType.UIMusic.SFX_Coin);
        GameDataManager.GetInstance().AddGold(gold);
        GoldAddAnimation(imgTransform, 5);
    }

    public void AddCashWithNum(Transform imgTransform, double cash)
    {
        // MusicMgr.GetInstance().PlayEffect(MusicType.UIMusic.SFX_Cash);
        GameDataManager.GetInstance().AddCash(cash);
        //CashAddAnimation(imgTransform, 5);
    }

    public void AddAmazonWithNum(Transform imgTransform, double amazon)
    {
        // MusicMgr.GetInstance().PlayEffect(MusicType.UIMusic.SFX_Cash);
        GameDataManager.GetInstance().AddAmazon(amazon);
        AmazonAddAnimation(imgTransform, 5);
    }


    public void AddGold(double gold)
    {
        GameDataManager.GetInstance().AddGold(gold);
        GoldAddAnimation(null, 1);
    }

    public void AddCash(double cash)
    {
        GameDataManager.GetInstance().AddCash(cash);
        //CashAddAnimation(null, cash);
    }

    public void AddAmazon(double amazon)
    {
        GameDataManager.GetInstance().AddAmazon(amazon);
        AmazonAddAnimation(null, amazon);
    }

    // 刷新分数
    public void RefreshScore()
    {
        int score = PillarAppleManager.Instance.CurrentScore;
        int levelScore = PillarAppleManager.Instance.TotalScore;
        float fillAmount = (float)score / levelScore;
        ScoreProgreessImg.DOFillAmount(fillAmount, 0.5f);
        ScoreLevelText.text = (GameDataManager.GetInstance().GetLevel() + 1).ToString();
    }

    // 加 金币动画
    private void GoldAddAnimation(Transform startTransform, double num)
    {
        if (!CommonUtil.IsApple())
        {
            AddAnimation(startTransform, NewgoldImage.transform, NewgoldImage.gameObject, NewgoldText,
                GameDataManager.GetInstance().GetGold(), num);
        }
        else
        {
            AddAnimation(startTransform, goldImage.transform, goldImage.gameObject, goldText,
                GameDataManager.GetInstance().GetGold(), num);
        }
    }

    //  加现金动画
    private void CashAddAnimation(Transform startTransform, double num)
    {
        if (!CommonUtil.IsApple())
        {
            AddAnimation(startTransform, NewcashImage.transform, NewcashImage.gameObject, NewcashText,
            GameDataManager.GetInstance().GetCash(), num);
        }
        else
        {
            AddAnimation(startTransform, cashImage.transform, cashImage.gameObject, cashText,
                       GameDataManager.GetInstance().GetCash(), num);
        }
    }

    // 加亚马逊币动画
    private void AmazonAddAnimation(Transform startTransform, double num)
    {
        if (!CommonUtil.IsApple())
        {
            AddAnimation(startTransform, NewamazonImage.transform, NewamazonImage.gameObject, NewamazonText,
                GameDataManager.GetInstance().GetAmazon(), num);
        }
        else
        {
            AddAnimation(startTransform, amazonImage.transform, amazonImage.gameObject, amazonText,
                GameDataManager.GetInstance().GetAmazon(), num);
        }
    }

    // // 碎片动画
    // private void PuzzleAddAnimation(GameObject puzzleObj, double num)
    // {
    //     AnimationController.GoldMoveBest(puzzleImg.gameObject, Mathf.Max((int) num, 1), puzzleObj.transform,
    //         puzzleBtn.transform,
    //         () => { });
    // }
    //

    // 动画基类
    private void AddAnimation(Transform startTransform, Transform endTransform, GameObject icon, Text text,
        double textValue, double num)
    {
        if (startTransform != null)
        {
            AnimationController.GoldMoveBest(icon, Mathf.Max((int)num, 1), startTransform, endTransform,
                () =>
                {
                    double parsedValue = ParseDouble(text.text);
                    AnimationController.ChangeNumber(parsedValue, textValue, 0.1f, text,
                        () => { text.text = NumberUtil.DoubleToStr(textValue); });
                });
        }
        else
        {
            double parsedValue = ParseDouble(text.text);
            AnimationController.ChangeNumber(parsedValue, textValue, 0.1f, text,
                () => { text.text = NumberUtil.DoubleToStr(textValue); });
        }
    }

    private double ParseDouble(string s)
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