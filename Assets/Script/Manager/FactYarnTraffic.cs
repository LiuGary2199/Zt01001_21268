using System;
using System.Collections;
using System.Collections.Generic;
using Lofelt.NiceVibrations;
using UnityEngine;

public class FactYarnTraffic : LobeFoodstuff<FactYarnTraffic>
{
    public void SizeFactYarn()
    {
        SizeMudYarn();
    }


    private void SizeMudYarn()
    {
        if (CardYarnTraffic.UseMakeup(CFeeble.By_Sled_Army_Hawk) != "done")
        {
            CardYarnTraffic.YewMakeup(CFeeble.By_Sled_Army_Hawk, "done");

            CardYarnTraffic.YewBoomer(CFeeble.By_PreySpit, 0);
            CardYarnTraffic.YewBoomer(CFeeble.By_Folk, 0);
            CardYarnTraffic.YewBoomer(CFeeble.By_Colony, 0);
            CardYarnTraffic.YewBow(CFeeble.By_Folly_Cany_Due, 100);
            CardYarnTraffic.YewBow(CFeeble.By_Swell_Pont_Italian, 0);
            CardYarnTraffic.YewBow(CFeeble.By_Pollen_Shift_Italian, 0);

            CardYarnTraffic.YewMakeup(CFeeble.By_Blood_Lust_Lie_777, "new");
            CardYarnTraffic.YewMakeup(CFeeble.By_Hungry_Beg_Army_Agree, "new");
            CardYarnTraffic.YewMakeup(CFeeble.By_Army_Blood_Name_Ship_Beat, "new");
            CardYarnTraffic.YewMakeup(CFeeble.By_Army_show_Gist_An, "new");

            CardYarnTraffic.YewMakeup(CFeeble.By_Blood_slot_Final, "new");
            CardYarnTraffic.YewMakeup(CFeeble.By_Blood_Gem_Cany, "new");
            CardYarnTraffic.YewMakeup(CFeeble.By_Blood_Arc_Lie, "new");
            CardYarnTraffic.YewMakeup(CFeeble.By_Tower_Finish_Puff, "new");
            CardYarnTraffic.YewMakeup(CFeeble.By_Tower_Oil_Rid, "new");
        }

        if (!PlayerPrefs.HasKey("sv_vibrationType"))
        {
            CardYarnTraffic.YewBow("sv_vibrationType", 1);
        }

        HapticController.hapticsEnabled = (CardYarnTraffic.UseBow("sv_vibrationType") == 1);

        SizeBullStony();
        if (SoMudAsh())
        {
            CardYarnTraffic.YewBow("BuyBallCount", 0);
        }
    }


    // 金币
    public double UsePrey()
    {
        return CardYarnTraffic.UseBoomer(CFeeble.By_PreySpit);
    }

    public double UseCompetencePreySpit()
    {
        return CardYarnTraffic.UseBoomer(CFeeble.By_CompetencePreySpit);
    }

    public void SitPrey(double gold)
    {
        SitPrey(gold, LikeTraffic.instance.transform);
    }

    public void SitPrey(double gold, Transform startTransform)
    {
        double oldGold = CardYarnTraffic.UseBoomer(CFeeble.By_PreySpit);
        CardYarnTraffic.YewBoomer(CFeeble.By_PreySpit, oldGold + gold);
        if (gold > 0)
        {
            CardYarnTraffic.YewBoomer(CFeeble.By_CompetencePreySpit,
                CardYarnTraffic.UseBoomer(CFeeble.By_CompetencePreySpit) + gold);
        }

        // AntennaYarn md = new AntennaYarn(oldGold);
        // md.valueTransform = startTransform;
        // AntennaBreastForty.GetInstance().Send(CFeeble.mg_ui_addgold, md);
    }

    // 现金
    public double UseFolk()
    {
        return CashOutManager.UseCustomer().Money;
    }

    public double UseCompetenceFolk()
    {
        return CardYarnTraffic.UseBoomer(CFeeble.By_CompetenceFolk);
    }

    public void SitFolk(double cash)
    {
        double cashNum = Math.Round(cash, 2);
        SitFolk(cashNum, LikeTraffic.instance.transform);

        CashOutManager.UseCustomer().AddMoney((float)cashNum);
    }

    public void SitFolk(double cash, Transform startTransform)
    {
        double oldCash = PlayerPrefs.HasKey(CFeeble.By_Folk)
            ? ParseBoomer(CardYarnTraffic.UseMakeup(CFeeble.By_Folk))
            : 0;

        double newCash = oldCash + cash;
        CardYarnTraffic.YewBoomer(CFeeble.By_Folk, newCash);
        if (cash > 0)
        {
            double allCash = CardYarnTraffic.UseBoomer(CFeeble.By_CompetenceFolk);
            CardYarnTraffic.YewBoomer(CFeeble.By_CompetenceFolk, allCash + cash);
        }
    }

    //Amazon卡
    public double UseColony()
    {
        return CardYarnTraffic.UseBoomer(CFeeble.By_Colony);
    }

    public double UseCompetenceColony()
    {
        return CardYarnTraffic.UseBoomer(CFeeble.By_CompetenceColony);
    }

    public void SitColony(double amazon)
    {
        SitColony(amazon, LikeTraffic.instance.transform);
    }

    public void SitColony(double amazon, Transform startTransform)
    {
        double oldAmazon = PlayerPrefs.HasKey(CFeeble.By_Colony)
            ? ParseBoomer(CardYarnTraffic.UseMakeup(CFeeble.By_Colony))
            : 0;
        double newAmazon = oldAmazon + amazon;
        CardYarnTraffic.YewBoomer(CFeeble.By_Colony, newAmazon);
        if (amazon > 0)
        {
            double allAmazon = CardYarnTraffic.UseBoomer(CFeeble.By_CompetenceColony);
            CardYarnTraffic.YewBoomer(CFeeble.By_CompetenceColony, allAmazon + amazon);
        }

        // AntennaYarn md = new AntennaYarn(oldAmazon);
        // md.valueTransform = startTransform;
        // AntennaBreastForty.GetInstance().Send(CFeeble.mg_ui_addamazon, md);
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

    public int UseWheel()
    {
        return CardYarnTraffic.UseBow(CFeeble.By_Wheel);
    }
    public void SitWheel(int level = 1)
    {
        int oldLevel = UseWheel();
        CardYarnTraffic.YewBow(CFeeble.By_Wheel, oldLevel + level);
    }
    // 当前等级升级所需分数
    public int UseWheelCanoe()
    {
        int level = UseWheel() + 1;
        return level * level * 50 + level * 300 + 500;
    }

    /// <summary>
    /// 小球当前等级
    /// </summary>
    /// <returns></returns>
    public int UseWallWheel()
    {
        return CardYarnTraffic.UseBow(CFeeble.By_WallWheel);
    }
    /// <summary>
    /// 小球恢复时间
    /// </summary>
    /// <returns></returns>
    public double UseWallTragedyRace()
    {
        int level = UseWallWheel();
        return Math.Max(0.1, 30 - level * 0.1);
    }
    public double UseBathWallTragedyRace()
    {
        int level = UseWallWheel() + 1;
        return Math.Max(0.1, 30 - level * 0.1);
    }
    /// <summary>
    /// 小球升级
    /// </summary>
    public void SitWallWheel()
    {
        int level = UseWallWheel();
        int cost = UseWheelOxLord(level);
        if (UsePrey() >= cost)
        {
            level++;
            CardYarnTraffic.YewBow(CFeeble.By_WallWheel, level);
            FactIndus.Instance.SitPrey(-cost);
            ScoreWallTraffic.Instance.SocialColumbianAx(UseWallTragedyRace());
        }
    }
    /// <summary>
    /// 升级所需金币
    /// </summary>
    /// <param name="level"></param>
    /// <returns></returns>
    public int UseWheelOxLord(int level)
    {
        level += 1;
        return 50 + level * level * 10;
    }

    /// <summary>
    /// 分数等级
    /// </summary>
    /// <returns></returns>
    public int UseVoleWheel()
    {
        return CardYarnTraffic.UseBow(CFeeble.By_GreetWheel);
    }
    /// <summary>
    /// 得分Multi
    /// </summary>
    /// <returns></returns>
    public float UseGreetHilly()
    {
        int level = UseVoleWheel();
        return 1 + 0.01f * level;
    }
    public float UseBathGreetHilly()
    {
        int level = UseVoleWheel() + 1;
        return 1 + 0.01f * level;
    }
    public void SitGreetWheel()
    {
        int level = UseVoleWheel();
        int cost = UseWheelOxLord(level);
        if (UsePrey() >= cost)
        {
            level++;
            CardYarnTraffic.YewBow(CFeeble.By_GreetWheel, level);
            FactIndus.Instance.SitPrey(-cost);
        }
    }

    // 获取上次登录日期
    private DateTime UseWearKneadBull()
    {
        string dateStr = CardYarnTraffic.UseMakeup("LastLoginDate");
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
    private void YewWearKneadBull()
    {
        CardYarnTraffic.YewMakeup("LastLoginDate", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
    }

    // 检查是否是新的一天
    public bool SoMudAsh()
    {
        DateTime lastLogin = UseWearKneadBull();
        DateTime now = DateTime.Now;

        // 如果是第一次登录
        if (lastLogin == DateTime.MinValue)
        {
            YewWearKneadBull();
            return true;
        }

        // 检查是否跨天（比较年月日）
        bool isNewDay = lastLogin.Date < now.Date;

        // 如果是新的一天，更新登录时间
        if (isNewDay)
        {
            YewWearKneadBull();
        }

        return isNewDay;
    }

    // 在InitNewData中添加初始化日期的调用
    public void SizeBullStony()
    {
        if (UseWearKneadBull() == DateTime.MinValue)
        {
            YewWearKneadBull();
        }
    }
}