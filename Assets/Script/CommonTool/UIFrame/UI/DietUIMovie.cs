using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// 基础UI窗体脚本（父类，其他窗体都继承此脚本）
/// </summary>
public class DietUIMovie : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("_CurrentUIType")]    //当前（基类）窗口的类型
    public UISill _AthleteUISill= new UISill();
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("close_button")]    public Button Adopt_Corpse;
    //属性，当前ui窗体类型
    internal UISill AthleteUISill    {
        set
        {
            _AthleteUISill = value;
        }
        get
        {
            return _AthleteUISill;
        }
    }
    protected virtual void Awake()
    {
        CordForumSitInnovator(gameObject);
        if (transform.Find("Window/Content/CloseBtn"))
        {
            Adopt_Corpse = transform.Find("Window/Content/CloseBtn").GetComponent<Button>();
            Adopt_Corpse.onClick.AddListener(() => {
                UITraffic.UseCustomer().TodayOrQuiverUIMovie(this.GetType().Name);
            });
        }
        if (_AthleteUISill.UIForms_Type == UIFormType.PopUp)
        {
            gameObject.AddComponent<CanvasGroup>();
        }
        gameObject.name = GetType().Name;
    }


    public static void CordForumSitInnovator(GameObject goParent)
    {
        Transform parent = goParent.transform;
        int childCount = parent.childCount;
        for (int i = 0; i < childCount; i++)
        {
            Transform chile = parent.GetChild(i);
            if (chile.GetComponent<Button>())
            {
                chile.GetComponent<Button>().onClick.AddListener(() => {

                    SuiteDon.UseCustomer().HissRatify(SuiteSill.UIMusic.Sound_UIButton);
                });
            }
            
            if (chile.childCount > 0)
            {
                CordForumSitInnovator(chile.gameObject);
            }
        }
    }

    //页面显示
    public virtual void Display()
    {
        //Debug.Log(this.GetType().Name);
        this.gameObject.SetActive(true);
        // 设置模态窗体调用(必须是弹出窗体)
        if (_AthleteUISill.UIForms_Type == UIFormType.PopUp && _AthleteUISill.UIForm_LucencyType != UIFormLucenyType.NoMask)
        {
            UIGripDon.UseCustomer().YewGripLogger(this.gameObject, _AthleteUISill.UIForm_LucencyType);
        }
        if (_AthleteUISill.UIForms_Type == UIFormType.PopUp)
        {

            //动画添加
            switch (_AthleteUISill.UIForm_animationType)
            {
                case UIFormShowAnimationType.scale:
                    GoldsmithTyrannical.TowLane(gameObject, () =>
                    {

                    });
                    break;
                case UIFormShowAnimationType.moveDown:
                    GoldsmithTyrannical.TowRuinThem(gameObject, () =>
                    {

                    });
                    break;
            }
            
        }
        //NewUserManager.GetInstance().TriggerEvent(TriggerType.panel_display);
    }
    //页面隐藏（不在栈集合中）
    public virtual void Hidding(System.Action finish = null)
    {
        if (_AthleteUISill.UIForms_Type == UIFormType.PopUp && _AthleteUISill.UIForm_LucencyType != UIFormLucenyType.NoMask)
        {
            UIGripDon.UseCustomer().ArabGripLogger();
        }

        //取消模态窗体调用

        if (_AthleteUISill.UIForms_Type == UIFormType.PopUp)
        {
            switch (_AthleteUISill.UIForm_animationType)
            {
                case UIFormShowAnimationType.scale:
                    GoldsmithTyrannical.TowArab(gameObject, () =>
                    {
                        this.gameObject.SetActive(false);
                        if (_AthleteUISill.UIForms_Type == UIFormType.PopUp && _AthleteUISill.UIForm_LucencyType != UIFormLucenyType.NoMask)
                        {
                            UIGripDon.UseCustomer().RefuseGripLogger();
                        }
                        UITraffic.UseCustomer().LaneBathTowOx();
                        finish?.Invoke();
                    });
                    break;
                case UIFormShowAnimationType.moveDown:
                    GoldsmithTyrannical.TowRuinOx(gameObject, () =>
                    {
                        this.gameObject.SetActive(false);
                        if (_AthleteUISill.UIForms_Type == UIFormType.PopUp && _AthleteUISill.UIForm_LucencyType != UIFormLucenyType.NoMask)
                        {
                            UIGripDon.UseCustomer().RefuseGripLogger();
                        }
                        UITraffic.UseCustomer().LaneBathTowOx();
                        finish?.Invoke();
                    });
                    break;
                case UIFormShowAnimationType.none:
                    this.gameObject.SetActive(false);
                    if (_AthleteUISill.UIForms_Type == UIFormType.PopUp && _AthleteUISill.UIForm_LucencyType != UIFormLucenyType.NoMask)
                    {
                        UIGripDon.UseCustomer().RefuseGripLogger();
                    }
                    UITraffic.UseCustomer().LaneBathTowOx();
                    finish?.Invoke();
                    break;

            }

        }
        else
        {
            this.gameObject.SetActive(false);
            if (_AthleteUISill.UIForms_Type == UIFormType.PopUp && _AthleteUISill.UIForm_LucencyType != UIFormLucenyType.NoMask)
            {
                UIGripDon.UseCustomer().RefuseGripLogger();
            }
            finish?.Invoke();
        }
    }

    public virtual void Hidding()
    {
        Hidding(null);
    }

    //页面重新显示
    public virtual void Redisplay()
    {
        this.gameObject.SetActive(true);
        if (_AthleteUISill.UIForms_Type == UIFormType.PopUp)
        {
            UIGripDon.UseCustomer().YewGripLogger(this.gameObject, _AthleteUISill.UIForm_LucencyType); 
        }
    }
    //页面冻结（还在栈集合中）
    public virtual void Injury()
    {
        this.gameObject.SetActive(true);
    }

    /// <summary>
    /// 注册按钮事件
    /// </summary>
    /// <param name="buttonName">按钮节点名称</param>
    /// <param name="delHandle">委托，需要注册的方法</param>
    protected void SeleniumRegimeFriskySquat(string buttonName,SquatToddlerEohippus.VoidDelegate delHandle)
    {
        GameObject goButton = HabitChapel.CordTheForumBust(this.gameObject, buttonName).gameObject;
        //给按钮注册事件方法
        if (goButton != null)
        {
            SquatToddlerEohippus.Use(goButton).onMaker = delHandle;
        }
    }

    /// <summary>
    /// 打开ui窗体
    /// </summary>
    /// <param name="uiFormName"></param>
    protected void WickUIArch(string uiFormName)
    {
        UITraffic.UseCustomer().LaneUIMovie(uiFormName);
    }

    /// <summary>
    /// 关闭当前ui窗体
    /// </summary>
    protected void TodayUIArch(string uiFormName)
    {
        //处理后的uiform名称
        UITraffic.UseCustomer().TodayOrQuiverUIMovie(uiFormName);
    }

    /// <summary>
    /// 发送消息
    /// </summary>
    /// <param name="msgType">消息的类型</param>
    /// <param name="msgName">消息名称</param>
    /// <param name="msgContent">消息内容</param>
    protected void UrgeAntenna(string msgType,string msgName,object msgContent)
    {
        KeyValuesUpdate kvs = new KeyValuesUpdate(msgName, msgContent);
        AntennaBreast.UrgeAntenna(msgType, kvs);
    }

    /// <summary>
    /// 接受消息
    /// </summary>
    /// <param name="messageType">消息分类</param>
    /// <param name="handler">消息委托</param>
    public void BrieflyAntenna(string messageType,AntennaBreast.DelMessageDelivery handler)
    {
        AntennaBreast.SitMsgEohippus(messageType, handler);
    }

    /// <summary>
    /// 显示语言
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public string Lane(string id)
    {
        string strResult = string.Empty;
        strResult = OverlandDon.UseCustomer().LaneLieu(id);
        return strResult;
    }
}
