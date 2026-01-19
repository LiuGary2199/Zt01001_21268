/**
 * 
 * 常量配置
 * 
 * 
 * **/
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CFeeble
{
    #region 常量字段
    //登录url
    public const string KneadHay= "/api/client/user/getId?gameCode=";
    //配置url
    public const string FeebleHay= "/api/client/config?gameCode=";
    //时间戳url
    public const string RaceHay= "/api/client/common/current_timestamp?gameCode=";
    //更新AdjustId url
    public const string PhylumHay= "/api/client/user/setAdjustId?gameCode=";
    
    public const string Hot_Basement= "sys_language";
    #endregion

    #region 本地存储的字符串
    /// <summary>
    /// 本地用户id (string)
    /// </summary>
    public const string By_BrawlTombHe= "sv_LocalUserId";
    /// <summary>
    /// 本地服务器id (string)
    /// </summary>
    public const string By_BrawlKernelHe= "sv_LocalServerId";
    /// <summary>
    /// 是否是新用户玩家 (bool)
    /// </summary>
    public const string By_IsMudLocust= "sv_IsNewPlayer";

    /// <summary>
    /// 签到次数 (int)
    /// </summary>
    public const string By_ExcelHeartUseHobby= "sv_DailyBounsGetCount";
    /// <summary>
    /// 签到最后日期 (int)
    /// </summary>
    public const string By_ExcelHeartBull= "sv_DailyBounsDate";
    /// <summary>
    /// 新手引导完成的步数
    /// </summary>
    public const string By_MudTombBulk= "sv_NewUserStep";
    /// <summary>
    /// 金币余额
    /// </summary>
    public const string By_PreySpit= "sv_GoldCoin";
    /// <summary>
    /// 累计金币总数
    /// </summary>
    public const string By_CompetencePreySpit= "sv_CumulativeGoldCoin";
    /// <summary>
    /// 钻石/现金余额
    /// </summary>
    public const string By_Folk= "sv_Cash";
    /// <summary>
    /// 累计钻石/现金总数
    /// </summary>
    public const string By_CompetenceFolk= "sv_CumulativeCash";
    /// <summary>
    /// 钻石Amazon
    /// </summary>
    public const string By_Colony= "sv_Amazon";
    /// <summary>
    /// 累计Amazon总数
    /// </summary>
    public const string By_CompetenceColony= "sv_CumulativeAmazon";
    
    public const string By_CompetenceWall= "sv_CumulativeBall";
    /// <summary>
    /// 游戏总时长
    /// </summary>
    public const string By_CanoeFactRace= "sv_TotalGameTime";
    /// <summary>
    /// 第一次获得钻石奖励
    /// </summary>
    public const string By_FirstUseReact= "sv_FirstGetToken";
    /// <summary>
    /// 是否已显示评级弹框
    /// </summary>
    public const string By_TopLaneHerdIndus= "sv_HasShowRatePanel";
    /// <summary>
    /// 累计Roblox奖券总数
    /// </summary>
    public const string By_CompetenceReverse= "sv_CumulativeLottery";
    /// <summary>
    /// 已经通过一次的关卡(int array)
    /// </summary>
    public const string By_LifewayLawnSeason= "sv_AlreadyPassLevels";
    /// <summary>
    /// 新手引导
    /// </summary>
    public const string By_MudTombBulkRevolt= "sv_NewUserStepFinish";
    public const string By_task_Cling_Thorn= "sv_task_level_count";
    // 是否第一次使用过slot
    public const string By_TenthSell= "sv_FirstSlot";
    /// <summary>
    /// adjust adid
    /// </summary>
    public const string By_PhylumForm= "sv_AdjustAdid";

    /// <summary>
    /// 广告相关 - trial_num
    /// </summary>
    public const string By_So_Rural_Due= "sv_ad_trial_num";
    /// <summary>
    /// 看广告总次数
    /// </summary>
    public const string By_Alpha_So_Due= "sv_total_ad_num";

    public const string By_Arc_Lie_Ship= "sv_big_win_cash";

    public const string By_Arc_Lie_Moat= "sv_big_win_type";
    
    public const string By_Arc_Lie_So_Up= "sv_big_win_ad_id";
    
    public const string By_Design_Lie_Moat= "sv_normal_win_type";

    public const string By_Design_Lie_So_Up= "sv_normal_win_ad_id";
    
    public const string By_Sled_Army_Hawk= "sv_init_user_data";

    public const string By_Folly_Cany_Due= "sv_steel_ball_num";
    
    public const string By_Swell_Pont_Italian= "sv_fever_time_current";
    
    public const string By_Pollen_Shift_Italian= "sv_golden_piggy_current";
    
    public const string By_Folly_Cany_Self= "sv_steel_ball_date";
    
    public const string By_Blood_Lust_Lie_777= "sv_first_bing_win_777";

    public const string By_Hungry_Beg_Army_Agree= "sv_finish_new_user_guide";
    
    public const string By_Army_Blood_Name_Ship_Beat= "sv_user_first_open_cash_shop";

    public const string By_Army_show_Gist_An= "sv_user_show_rate_us";

    public const string By_Blood_slot_Final= "sv_first_slot_again";
    
    public const string By_Blood_Gem_Cany= "sv_first_add_ball";
    
    public const string By_Blood_Arc_Lie= "sv_first_big_win";
    
    public const string By_Tower_Finish_Puff= "sv_start_little_game";
    
    public const string By_Tower_Oil_Rid= "sv_start_fiy_box";
    /// <summary>
    /// 分数
    /// </summary>
    public const string By_Greet= "sv_Score";
    /// <summary>
    /// 等级
    /// </summary>
    public const string By_Wheel= "sv_Level";
    /// <summary>
    /// 小球等级
    /// </summary>
    public const string By_WallWheel= "sv_BallLevel";
    /// <summary>
    /// 加分等级
    /// </summary>
    public const string By_GreetWheel= "sv_ScoreLevel";

    #endregion

    #region 监听发送的消息

    /// <summary>
    /// 有窗口打开
    /// </summary>
    public static string mg_LoggerWick= "mg_WindowOpen";
    /// <summary>
    /// 窗口关闭
    /// </summary>
    public static string ID_LoggerToday= "mg_WindowClose";
    /// <summary>
    /// 关卡结算时传值
    /// </summary>
    public static string ID_ui_Oceanographer= "mg_ui_levelcomplete";
    /// <summary>
    /// 增加金币
    /// </summary>
    public static string ID_Up_Eminent= "mg_ui_addgold";
    /// <summary>
    /// 增加钻石/现金
    /// </summary>
    public static string ID_Up_Outbreak= "mg_ui_addtoken";
    /// <summary>
    /// 增加amazon
    /// </summary>
    public static string ID_Up_Cognitive= "mg_ui_addamazon";

    /// <summary>
    /// 游戏暂停/继续
    /// </summary>
    public static string ID_FactPublish= "mg_GameSuspend";

    public static string msg_Adopt_Quill_and_Tower= "msg_close_panel_and_start";

    public static string Fly_Wear_Ship_Must= "msg_show_cash_mask";
    
    #endregion

    #region 动态加载资源的路径

    // 金币图片
    public static string Holm_PreySpit_Gender= "Art/Tex/UI/jiangli1";
    // 钻石图片
    public static string Holm_React_Gender_Tariff= "Art/Tex/UI/jiangli4";

    #endregion
}

