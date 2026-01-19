using System;
using System.Collections;
using System.Collections.Generic;
using Lofelt.NiceVibrations;
using UnityEngine;

public class GameDataManager : MonoSingleton<GameDataManager>
{
    public void InitGameData()
    {
        InitNewData();
    }


    private void InitNewData()
    {
        if (SaveDataManager.GetString(CConfig.sv_init_user_data) != "done")
        {
            SaveDataManager.SetString(CConfig.sv_init_user_data, "done");

            SaveDataManager.SetDouble(CConfig.sv_GoldCoin, 0);
            SaveDataManager.SetDouble(CConfig.sv_Cash, 0);
            SaveDataManager.SetDouble(CConfig.sv_Amazon, 0);
            SaveDataManager.SetInt(CConfig.sv_steel_ball_num, 100);
            SaveDataManager.SetInt(CConfig.sv_fever_time_current, 0);
            SaveDataManager.SetInt(CConfig.sv_golden_piggy_current, 0);

            SaveDataManager.SetString(CConfig.sv_first_bing_win_777, "new");
            SaveDataManager.SetString(CConfig.sv_finish_new_user_guide, "new");
            SaveDataManager.SetString(CConfig.sv_user_first_open_cash_shop, "new");
            SaveDataManager.SetString(CConfig.sv_user_show_rate_us, "new");

            SaveDataManager.SetString(CConfig.sv_first_slot_again, "new");
            SaveDataManager.SetString(CConfig.sv_first_add_ball, "new");
            SaveDataManager.SetString(CConfig.sv_first_big_win, "new");
            SaveDataManager.SetString(CConfig.sv_start_little_game, "new");
            SaveDataManager.SetString(CConfig.sv_start_fiy_box, "new");
        }

        if (!PlayerPrefs.HasKey("sv_vibrationType"))
        {
            SaveDataManager.SetInt("sv_vibrationType", 1);
        }

        HapticController.hapticsEnabled = (SaveDataManager.GetInt("sv_vibrationType") == 1);

        InitDateCheck();
        if (IsNewDay())
        {
            SaveDataManager.SetInt("BuyBallCount", 0);
        }
    }


    // 金币
    public double GetGold()
    {
        return SaveDataManager.GetDouble(CConfig.sv_GoldCoin);
    }

    public double GetCumulativeGoldCoin()
    {
        return SaveDataManager.GetDouble(CConfig.sv_CumulativeGoldCoin);
    }

    public void AddGold(double gold)
    {
        AddGold(gold, MainManager.instance.transform);
    }

    public void AddGold(double gold, Transform startTransform)
    {
        double oldGold = SaveDataManager.GetDouble(CConfig.sv_GoldCoin);
        SaveDataManager.SetDouble(CConfig.sv_GoldCoin, oldGold + gold);
        if (gold > 0)
        {
            SaveDataManager.SetDouble(CConfig.sv_CumulativeGoldCoin,
                SaveDataManager.GetDouble(CConfig.sv_CumulativeGoldCoin) + gold);
        }

        // MessageData md = new MessageData(oldGold);
        // md.valueTransform = startTransform;
        // MessageCenterLogic.GetInstance().Send(CConfig.mg_ui_addgold, md);
    }

    // 现金
    public double GetCash()
    {
        return CashOutManager.GetInstance().Money;
    }

    public double GetCumulativeCash()
    {
        return SaveDataManager.GetDouble(CConfig.sv_CumulativeCash);
    }

    public void AddCash(double cash)
    {
        double cashNum = Math.Round(cash, 2);
        AddCash(cashNum, MainManager.instance.transform);

        CashOutManager.GetInstance().AddMoney((float)cashNum);
    }

    public void AddCash(double cash, Transform startTransform)
    {
        double oldCash = PlayerPrefs.HasKey(CConfig.sv_Cash)
            ? ParseDouble(SaveDataManager.GetString(CConfig.sv_Cash))
            : 0;

        double newCash = oldCash + cash;
        SaveDataManager.SetDouble(CConfig.sv_Cash, newCash);
        if (cash > 0)
        {
            double allCash = SaveDataManager.GetDouble(CConfig.sv_CumulativeCash);
            SaveDataManager.SetDouble(CConfig.sv_CumulativeCash, allCash + cash);
        }
    }

    //Amazon卡
    public double GetAmazon()
    {
        return SaveDataManager.GetDouble(CConfig.sv_Amazon);
    }

    public double GetCumulativeAmazon()
    {
        return SaveDataManager.GetDouble(CConfig.sv_CumulativeAmazon);
    }

    public void AddAmazon(double amazon)
    {
        AddAmazon(amazon, MainManager.instance.transform);
    }

    public void AddAmazon(double amazon, Transform startTransform)
    {
        double oldAmazon = PlayerPrefs.HasKey(CConfig.sv_Amazon)
            ? ParseDouble(SaveDataManager.GetString(CConfig.sv_Amazon))
            : 0;
        double newAmazon = oldAmazon + amazon;
        SaveDataManager.SetDouble(CConfig.sv_Amazon, newAmazon);
        if (amazon > 0)
        {
            double allAmazon = SaveDataManager.GetDouble(CConfig.sv_CumulativeAmazon);
            SaveDataManager.SetDouble(CConfig.sv_CumulativeAmazon, allAmazon + amazon);
        }

        // MessageData md = new MessageData(oldAmazon);
        // md.valueTransform = startTransform;
        // MessageCenterLogic.GetInstance().Send(CConfig.mg_ui_addamazon, md);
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

    public int GetLevel()
    {
        return SaveDataManager.GetInt(CConfig.sv_Level);
    }
    public void AddLevel(int level = 1)
    {
        int oldLevel = GetLevel();
        SaveDataManager.SetInt(CConfig.sv_Level, oldLevel + level);
    }
    // 当前等级升级所需分数
    public int GetLevelTotal()
    {
        int level = GetLevel() + 1;
        return level * level * 50 + level * 300 + 500;
    }

    /// <summary>
    /// 小球当前等级
    /// </summary>
    /// <returns></returns>
    public int GetBallLevel()
    {
        return SaveDataManager.GetInt(CConfig.sv_BallLevel);
    }
    /// <summary>
    /// 小球恢复时间
    /// </summary>
    /// <returns></returns>
    public double GetBallRecoverTime()
    {
        int level = GetBallLevel();
        return Math.Max(0.1, 30 - level * 0.1);
    }
    public double GetNextBallRecoverTime()
    {
        int level = GetBallLevel() + 1;
        return Math.Max(0.1, 30 - level * 0.1);
    }
    /// <summary>
    /// 小球升级
    /// </summary>
    public void AddBallLevel()
    {
        int level = GetBallLevel();
        int cost = GetLevelUpCost(level);
        if (GetGold() >= cost)
        {
            level++;
            SaveDataManager.SetInt(CConfig.sv_BallLevel, level);
            GamePanel.Instance.AddGold(-cost);
            SteelBallManager.Instance.UpdateMultiballCd(GetBallRecoverTime());
        }
    }
    /// <summary>
    /// 升级所需金币
    /// </summary>
    /// <param name="level"></param>
    /// <returns></returns>
    public int GetLevelUpCost(int level)
    {
        level += 1;
        return 50 + level * level * 10;
    }

    /// <summary>
    /// 分数等级
    /// </summary>
    /// <returns></returns>
    public int GetSoreLevel()
    {
        return SaveDataManager.GetInt(CConfig.sv_ScoreLevel);
    }
    /// <summary>
    /// 得分Multi
    /// </summary>
    /// <returns></returns>
    public float GetScoreMulti()
    {
        int level = GetSoreLevel();
        return 1 + 0.01f * level;
    }
    public float GetNextScoreMulti()
    {
        int level = GetSoreLevel() + 1;
        return 1 + 0.01f * level;
    }
    public void AddScoreLevel()
    {
        int level = GetSoreLevel();
        int cost = GetLevelUpCost(level);
        if (GetGold() >= cost)
        {
            level++;
            SaveDataManager.SetInt(CConfig.sv_ScoreLevel, level);
            GamePanel.Instance.AddGold(-cost);
        }
    }

    // 获取上次登录日期
    private DateTime GetLastLoginDate()
    {
        string dateStr = SaveDataManager.GetString("LastLoginDate");
        if (string.IsNullOrEmpty(dateStr))
        {
            return DateTime.MinValue;
        }

        if (DateTime.TryParse(dateStr, out DateTime result))
        {
            return result;
        }
        return DateTime.MinValue;
    }

    // 设置当前登录日期
    private void SetLastLoginDate()
    {
        SaveDataManager.SetString("LastLoginDate", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
    }

    // 检查是否是新的一天
    public bool IsNewDay()
    {
        DateTime lastLogin = GetLastLoginDate();
        DateTime now = DateTime.Now;

        // 如果是第一次登录
        if (lastLogin == DateTime.MinValue)
        {
            SetLastLoginDate();
            return true;
        }

        // 检查是否跨天（比较年月日）
        bool isNewDay = lastLogin.Date < now.Date;

        // 如果是新的一天，更新登录时间
        if (isNewDay)
        {
            SetLastLoginDate();
        }

        return isNewDay;
    }

    // 在InitNewData中添加初始化日期的调用
    public void InitDateCheck()
    {
        if (GetLastLoginDate() == DateTime.MinValue)
        {
            SetLastLoginDate();
        }
    }
}