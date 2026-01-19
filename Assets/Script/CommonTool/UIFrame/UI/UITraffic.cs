/*
*
*   功能：整个UI框架的核心，用户程序通过调用本类，来调用本框架的大多数功能。  
*           功能1：关于入“栈”与出“栈”的UI窗体4个状态的定义逻辑
*                 入栈状态：
*                     Freeze();   （上一个UI窗体）冻结
*                     Display();  （本UI窗体）显示
*                 出栈状态： 
*                     Hiding();    (本UI窗体) 隐藏
*                     Redisplay(); (上一个UI窗体) 重新显示
*          功能2：增加“非栈”缓存集合。 
* 
* 
* ***/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// UI窗体管理器脚本（框架核心脚本）
/// 主要负责UI窗体的加载、缓存、以及对于“UI窗体基类”的各种生命周期的操作（显示、隐藏、重新显示、冻结）。
/// </summary>
public class UITraffic : MonoBehaviour
{
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("MainCanvas")]    public Canvas LikeEaster;
    private static UITraffic _Customer= null;
    //ui窗体预设路径（参数1，窗体预设名称，2，表示窗体预设路径）
    private Dictionary<string, string> _LetMovieEnure;
    //缓存所有的ui窗体
    private Dictionary<string, DietUIMovie> _LetALLUIMovie;
    //栈结构标识当前ui窗体的集合
    private Stack<DietUIMovie> _SapAthleteUIMovie;
    //当前显示的ui窗体
    private Dictionary<string, DietUIMovie> _LetAthleteLaneUIMovie;
    //临时关闭窗口
    private List<string> _BootUIMovie;
    //ui根节点
    private Transform _ButEasterPolyphony= null;
    //全屏幕显示的节点
    private Transform _ButDirect= null;
    //固定显示的节点
    private Transform _ButValid= null;
    //弹出节点
    private Transform _ButTowOx= null;
    //ui特效节点
    private Transform _Ant= null;
    //ui管理脚本的节点
    private Transform _ButUIProudly= null;
    [HideInInspector]
[UnityEngine.Serialization.FormerlySerializedAs("PanelName")]    public string IndusMute;
    List<string> IndusMuteDirt;
    public List<string> BootUIMovie    {
        get
        {
            return _BootUIMovie;
        }
    }
    //得到实例
    public static UITraffic UseCustomer()
    {
        if (_Customer == null)
        {
            _Customer = new GameObject("_UIManager").AddComponent<UITraffic>();
            
        }
        return _Customer;
    }
    //初始化核心数据，加载ui窗体路径到集合中
    public void Awake()
    {
        IndusMuteDirt = new List<string>();
        //字段初始化
        _LetALLUIMovie = new Dictionary<string, DietUIMovie>();
        _LetAthleteLaneUIMovie = new Dictionary<string, DietUIMovie>();
        _BootUIMovie = new List<string>();
        _LetMovieEnure = new Dictionary<string, string>();
        _SapAthleteUIMovie = new Stack<DietUIMovie>();
        //初始化加载（根ui窗体）canvas预设
        SizeWeakEasterChiefly();
        //得到UI根节点，全屏节点，固定节点，弹出节点
        //Debug.Log("this.gameobject" + this.gameObject.name);
        _ButEasterPolyphony = GameObject.FindGameObjectWithTag(CueDefine.SYS_TAG_CANVAS).transform;
        _ButDirect = HabitChapel.CordTheForumBust(_ButEasterPolyphony.gameObject,CueDefine.SYS_NORMAL_NODE);
        _ButValid = HabitChapel.CordTheForumBust(_ButEasterPolyphony.gameObject, CueDefine.SYS_FIXED_NODE);
        _ButTowOx = HabitChapel.CordTheForumBust(_ButEasterPolyphony.gameObject,CueDefine.SYS_POPUP_NODE);
        _Ant = HabitChapel.CordTheForumBust(_ButEasterPolyphony.gameObject, CueDefine.SYS_TOP_NODE);
        _ButUIProudly = HabitChapel.CordTheForumBust(_ButEasterPolyphony.gameObject,CueDefine.SYS_SCRIPTMANAGER_NODE);
        //把本脚本作为“根ui窗体”的子节点
        HabitChapel.SitForumBustMyComedyBust(_ButUIProudly, this.gameObject.transform);
        //根UI窗体在场景转换的时候，不允许销毁
        DontDestroyOnLoad(_ButEasterPolyphony);
        //初始化ui窗体预设路径数据
        SizeUIMovieEnureYarn();
    }
    private void SitIndus(string name)
    {
        if (!IndusMuteDirt.Contains(name))
        {
            IndusMuteDirt.Add(name);
            IndusMute = name;
        }
    }
    private void WetIndus(string name)
    {
        if (IndusMuteDirt.Contains(name))
        {
            IndusMuteDirt.Remove(name);
        }
        if (IndusMuteDirt.Count == 0)
        {
            IndusMute = "";
        }
        else
        {
            IndusMute = IndusMuteDirt[0];
        }
    }
    //初始化加载（根ui窗体）canvas预设
    private void SizeWeakEasterChiefly()
    {
        LikeEaster = DeciduousDon.UseCustomer().ThaiClose(CueDefine.SYS_PATH_CANVAS, false).GetComponent<Canvas>();
    }
    /// <summary>
    /// 显示ui窗体
    /// 功能：1根据ui窗体的名称，加载到所有ui窗体缓存集合中
    /// 2,根据不同的ui窗体的显示模式，分别做不同的加载处理
    /// </summary>
    /// <param name="uiFormName">ui窗体预设的名称</param>
    public GameObject LaneUIMovie(string uiFormName)
    {
        //参数的检查
        if (string.IsNullOrEmpty(uiFormName)) return null;
        //根据ui窗体的名称，把加载到所有ui窗体缓存集合中
        //ui窗体的基类
        DietUIMovie baseUIForms = ThaiMovieMyALLUIMovieChurn(uiFormName);
        if (baseUIForms == null) return null;

        SitIndus(uiFormName);
        
        //判断是否清空“栈”结构体集合
        if (baseUIForms.AthleteUISill.SoArgonShortenAstute)
        {
            ArgonHairyReady();
        }
        //根据不同的ui窗体的显示模式，分别做不同的加载处理
        switch (baseUIForms.AthleteUISill.UIForm_ShowMode)
        {
            case UIFormShowMode.Normal:
                SaintUIMovieSword(uiFormName);
                break;
            case UIFormShowMode.ReverseChange:
                SaleUIMovie(uiFormName);
                break;
            case UIFormShowMode.HideOther:
                SaintUIBalletMySwordArabOther(uiFormName);
                break;
            case UIFormShowMode.Wait:
                SaintUIMovieSwordBootToday(uiFormName);
                break;
            default:
                break;
        }
        return baseUIForms.gameObject;
    }

    /// <summary>
    /// 关闭或返回上一个ui窗体（关闭当前ui窗体）
    /// </summary>
    /// <param name="strUIFormsName"></param>
    public void TodayOrQuiverUIMovie(string strUIFormsName)
    {
        WetIndus(strUIFormsName);
        //Debug.Log("关闭窗体的名字是" + strUIFormsName);
        //ui窗体的基类
        DietUIMovie baseUIForms = null;
        if (string.IsNullOrEmpty(strUIFormsName)) return;
        _LetALLUIMovie.TryGetValue(strUIFormsName,out baseUIForms);
        //所有窗体缓存中没有记录，则直接返回
        if (baseUIForms == null) return;
        //判断不同的窗体显示模式，分别处理
        switch (baseUIForms.AthleteUISill.UIForm_ShowMode)
        {
            case UIFormShowMode.Normal:
                TourUIMovieSword(strUIFormsName);
                break;
            
            case UIFormShowMode.ReverseChange:
                TowUIMovie();
                break;
            case UIFormShowMode.HideOther:
                TourUIMovieHornSwordHatLaneColor(strUIFormsName);
                break;
            case UIFormShowMode.Wait:
                TourUIMovieSword(strUIFormsName);
                break;
            default:
                break;
        }
        
    }
    /// <summary>
    /// 显示下一个弹窗如果有的话
    /// </summary>
    public void LaneBathTowOx()
    {
        if (_BootUIMovie.Count > 0)
        {
            LaneUIMovie(_BootUIMovie[0]);
            _BootUIMovie.RemoveAt(0);
        }
    }

    /// <summary>
    /// 清空当前等待中的UI
    /// </summary>
    public void ArgonBootUIMovie()
    {
        if (_BootUIMovie.Count > 0)
        {
            _BootUIMovie = new List<string>();
        }
    }
     /// <summary>
     /// 根据UI窗体的名称，加载到“所有UI窗体”缓存集合中
      /// 功能： 检查“所有UI窗体”集合中，是否已经加载过，否则才加载。
      /// </summary>
      /// <param name="uiFormsName">UI窗体（预设）的名称</param>
      /// <returns></returns>
    private DietUIMovie ThaiMovieMyALLUIMovieChurn(string uiFormName)
    {
        //加载的返回ui窗体基类
        DietUIMovie baseUIResult = null;
        _LetALLUIMovie.TryGetValue(uiFormName, out baseUIResult);
        if (baseUIResult == null)
        {
            //加载指定名称ui窗体
            baseUIResult = ThaiUIArch(uiFormName);

        }
        return baseUIResult;
    }
    /// <summary>
    /// 加载指定名称的“UI窗体”
    /// 功能：
    ///    1：根据“UI窗体名称”，加载预设克隆体。
    ///    2：根据不同预设克隆体中带的脚本中不同的“位置信息”，加载到“根窗体”下不同的节点。
    ///    3：隐藏刚创建的UI克隆体。
    ///    4：把克隆体，加入到“所有UI窗体”（缓存）集合中。
    /// 
    /// </summary>
    /// <param name="uiFormName">UI窗体名称</param>
    private DietUIMovie ThaiUIArch(string uiFormName)
    {
        string strUIFormPaths = null;
        GameObject goCloneUIPrefabs = null;
        DietUIMovie baseUIForm = null;
        //根据ui窗体名称，得到对应的加载路径
        _LetMovieEnure.TryGetValue(uiFormName, out strUIFormPaths);
        if (!string.IsNullOrEmpty(strUIFormPaths))
        {
            //加载预制体
           goCloneUIPrefabs= DeciduousDon.UseCustomer().ThaiClose(strUIFormPaths, false);
        }
        //设置ui克隆体的父节点（根据克隆体中带的脚本中不同的信息位置信息）
        if(_ButEasterPolyphony!=null && goCloneUIPrefabs != null)
        {
            baseUIForm = goCloneUIPrefabs.GetComponent<DietUIMovie>();
            if (baseUIForm == null)
            {
                Debug.Log("baseUiForm==null! ,请先确认窗体预设对象上是否加载了baseUIForm的子类脚本！ 参数 uiFormName="+uiFormName);
                return null;
            }
            switch (baseUIForm.AthleteUISill.UIForms_Type)
            {
                case UIFormType.Normal:
                    goCloneUIPrefabs.transform.SetParent(_ButDirect, false);
                    break;
                case UIFormType.Fixed:
                    goCloneUIPrefabs.transform.SetParent(_ButValid, false);
                    break;
                case UIFormType.PopUp:
                    goCloneUIPrefabs.transform.SetParent(_ButTowOx, false);
                    break;
                case UIFormType.Top:
                    goCloneUIPrefabs.transform.SetParent(_Ant, false);
                    break;
                default:
                    break;
            }
            //设置隐藏
            goCloneUIPrefabs.SetActive(false);
            //把克隆体，加入到所有ui窗体缓存集合中
            _LetALLUIMovie.Add(uiFormName, baseUIForm);
            return baseUIForm;
        }
        else
        {
            Debug.Log("_TraCanvasTransfrom==null Or goCloneUIPrefabs==null!! ,Plese Check!, 参数uiFormName=" + uiFormName);
        }
        Debug.Log("出现不可以预估的错误，请检查，参数 uiFormName=" + uiFormName);
        return null;
    }
    /// <summary>
    /// 把当前窗体加载到当前窗体集合中
    /// </summary>
    /// <param name="uiFormName">窗体预设的名字</param>
    private void SaintUIMovieSword(string uiFormName)
    {
        //ui窗体基类
        DietUIMovie baseUIForm;
        //从所有窗体集合中得到的窗体
        DietUIMovie baseUIFormFromAllCache;
        //如果正在显示的集合中存在该窗体，直接返回
        _LetAthleteLaneUIMovie.TryGetValue(uiFormName, out baseUIForm);
        if (baseUIForm != null) return;
        //把当前窗体，加载到正在显示集合中
        _LetALLUIMovie.TryGetValue(uiFormName, out baseUIFormFromAllCache);
        if (baseUIFormFromAllCache != null)
        {
            _LetAthleteLaneUIMovie.Add(uiFormName, baseUIFormFromAllCache);
            //显示当前窗体
            baseUIFormFromAllCache.Display();
            
        }
    }

    /// <summary>
    /// 卸载ui窗体从当前显示的集合缓存中
    /// </summary>
    /// <param name="strUIFormsName"></param>
    private void TourUIMovieSword(string strUIFormsName)
    {
        //ui窗体基类
        DietUIMovie baseUIForms;
        //正在显示ui窗体缓存集合没有记录，则直接返回
        _LetAthleteLaneUIMovie.TryGetValue(strUIFormsName, out baseUIForms);
        if (baseUIForms == null) return;
        //指定ui窗体，运行隐藏，且从正在显示ui窗体缓存集合中移除
        baseUIForms.Hidding();
        _LetAthleteLaneUIMovie.Remove(strUIFormsName);
    }

    /// <summary>
    /// 加载ui窗体到当前显示窗体集合，且，隐藏其他正在显示的页面
    /// </summary>
    /// <param name="strUIFormsName"></param>
    private void SaintUIBalletMySwordArabOther(string strUIFormsName)
    {
        //窗体基类
        DietUIMovie baseUIForms;
        //所有窗体集合中的窗体基类
        DietUIMovie baseUIFormsFromAllCache;
        _LetAthleteLaneUIMovie.TryGetValue(strUIFormsName, out baseUIForms);
        //正在显示ui窗体缓存集合里有记录，直接返回
        if (baseUIForms != null) return;
        Debug.Log("关闭其他窗体");
        //正在显示ui窗体缓存 与栈缓存集合里所有的窗体进行隐藏处理
        List<DietUIMovie> ShowUIFormsList = new List<DietUIMovie>(_LetAthleteLaneUIMovie.Values);
        foreach (DietUIMovie baseUIFormsItem in ShowUIFormsList)
        {
            //Debug.Log("_DicCurrentShowUIForms---------" + baseUIFormsItem.transform.name);
            if (baseUIFormsItem.AthleteUISill.UIForms_Type == UIFormType.PopUp)
            {
                //baseUIFormsItem.Hidding();
                TourUIMovieHornSwordHatLaneColor(baseUIFormsItem.GetType().Name);
            }
        }
        List<DietUIMovie> CurrentUIFormsList = new List<DietUIMovie>(_SapAthleteUIMovie);
        foreach (DietUIMovie baseUIFormsItem in CurrentUIFormsList)
        {
            //Debug.Log("_StaCurrentUIForms---------"+baseUIFormsItem.transform.name);
            //baseUIFormsItem.Hidding();
            TourUIMovieHornSwordHatLaneColor(baseUIFormsItem.GetType().Name);
        }
        //把当前窗体，加载到正在显示ui窗体缓存集合中 
        _LetALLUIMovie.TryGetValue(strUIFormsName, out baseUIFormsFromAllCache);
        if (baseUIFormsFromAllCache != null)
        {
            _LetAthleteLaneUIMovie.Add(strUIFormsName, baseUIFormsFromAllCache);
            baseUIFormsFromAllCache.Display();
        }
    }
    /// <summary>
    /// 把当前窗体加载到当前窗体集合中
    /// </summary>
    /// <param name="uiFormName">窗体预设的名字</param>
    private void SaintUIMovieSwordBootToday(string uiFormName)
    {
        //ui窗体基类
        DietUIMovie baseUIForm;
        //从所有窗体集合中得到的窗体
        DietUIMovie baseUIFormFromAllCache;
        //如果正在显示的集合中存在该窗体，直接返回
        _LetAthleteLaneUIMovie.TryGetValue(uiFormName, out baseUIForm);
        if (baseUIForm != null) return;
        bool havePopUp = false;
        foreach (DietUIMovie uiforms in _LetAthleteLaneUIMovie.Values)
        {
            if (uiforms.AthleteUISill.UIForms_Type == UIFormType.PopUp)
            {
                havePopUp = true;
                break;
            }
        }
        if (!havePopUp)
        {
            //把当前窗体，加载到正在显示集合中
            _LetALLUIMovie.TryGetValue(uiFormName, out baseUIFormFromAllCache);
            if (baseUIFormFromAllCache != null)
            {
                _LetAthleteLaneUIMovie.Add(uiFormName, baseUIFormFromAllCache);
                //显示当前窗体
                baseUIFormFromAllCache.Display();

            }
        }
        else
        {
            _BootUIMovie.Add(uiFormName);
        }
        
    }
    /// <summary>
    /// 卸载ui窗体从当前显示窗体集合缓存中，且显示其他原本需要显示的页面
    /// </summary>
    /// <param name="strUIFormsName"></param>
    private void TourUIMovieHornSwordHatLaneColor(string strUIFormsName)
    {
        //ui窗体基类
        DietUIMovie baseUIForms;
        _LetAthleteLaneUIMovie.TryGetValue(strUIFormsName, out baseUIForms);
        if (baseUIForms == null) return;
        //指定ui窗体 ，运行隐藏状态，且从正在显示ui窗体缓存集合中删除
        baseUIForms.Hidding();
        _LetAthleteLaneUIMovie.Remove(strUIFormsName);
        //正在显示ui窗体缓存与栈缓存集合里素有窗体进行再次显示
        //foreach (DietUIMovie baseUIFormsItem in _DicCurrentShowUIForms.Values)
        //{
        //    baseUIFormsItem.Redisplay();
        //}
        //foreach (DietUIMovie baseUIFormsItem in _StaCurrentUIForms)
        //{
        //    baseUIFormsItem.Redisplay();
        //}
    }
    /// <summary>
    /// ui窗体入栈
    /// 功能：1判断栈里是否已经有窗体，有则冻结
    ///   2先判断ui预设缓存集合是否有指定的ui窗体，有则处理
    ///   3指定ui窗体入栈
    /// </summary>
    /// <param name="strUIFormsName"></param>
    private void SaleUIMovie(string strUIFormsName)
    {
        //ui预设窗体
        DietUIMovie baseUI;
        //判断栈里是否已经有窗体,有则冻结
        if (_SapAthleteUIMovie.Count > 0)
        {
            DietUIMovie topUIForms = _SapAthleteUIMovie.Peek();
            topUIForms.Injury();
            //Debug.Log("topUIForms是" + topUIForms.name);
        }
        //先判断ui预设缓存集合是否有指定ui窗体，有则处理
        _LetALLUIMovie.TryGetValue(strUIFormsName, out baseUI);
        if (baseUI != null)
        {
            baseUI.Display();
        }
        else
        {
            Debug.Log(string.Format("/PushUIForms()/ baseUI==null! 核心错误，请检查 strUIFormsName={0} ", strUIFormsName));
        }
        //指定ui窗体入栈
        _SapAthleteUIMovie.Push(baseUI);
       
    }

    /// <summary>
    /// ui窗体出栈逻辑
    /// </summary>
    private void TowUIMovie()
    {

        if (_SapAthleteUIMovie.Count >= 2)
        {
            //出栈逻辑
            DietUIMovie topUIForms = _SapAthleteUIMovie.Pop();
            //出栈的窗体进行隐藏
            topUIForms.Hidding(() => {
                //出栈窗体的下一个窗体逻辑
                DietUIMovie nextUIForms = _SapAthleteUIMovie.Peek();
                //下一个窗体重新显示处理
                nextUIForms.Redisplay();
            });
        }
        else if (_SapAthleteUIMovie.Count == 1)
        {
            DietUIMovie topUIForms = _SapAthleteUIMovie.Pop();
            //出栈的窗体进行隐藏处理
            topUIForms.Hidding();
        }
    }


    /// <summary>
    /// 初始化ui窗体预设路径数据
    /// </summary>
    private void SizeUIMovieEnureYarn()
    {
        IFeebleTraffic configMgr = new FeebleTrafficOfDuck(CueDefine.SYS_PATH_UIFORMS_CONFIG_INFO);
        if (_LetMovieEnure != null)
        {
            _LetMovieEnure = configMgr.LugOversee;
        }
    }

    /// <summary>
    /// 清空栈结构体集合
    /// </summary>
    /// <returns></returns>
    private bool ArgonHairyReady()
    {
        if(_SapAthleteUIMovie!=null && _SapAthleteUIMovie.Count >= 1)
        {
            _SapAthleteUIMovie.Clear();
            return true;
        }
        return false;
    }
    /// <summary>
    /// 获取当前弹框ui的栈
    /// </summary>
    /// <returns></returns>
    public Stack<DietUIMovie> UseAthleteArchHairy()
    {
        return _SapAthleteUIMovie;
    }


    /// <summary>
    /// 根据panel名称获取panel gameObject
    /// </summary>
    /// <param name="uiFormName"></param>
    /// <returns></returns>
    public GameObject UseIndusOfMute(string uiFormName)
    {
        //ui窗体基类
        DietUIMovie baseUIForm;
        //如果正在显示的集合中存在该窗体，直接返回
        _LetALLUIMovie.TryGetValue(uiFormName, out baseUIForm);
        return baseUIForm?.gameObject;
    }

    /// <summary>
    /// 获取所有打开的panel（不包括Normal）
    /// </summary>
    /// <returns></returns>
    public List<GameObject> UseInheritRegain(bool containNormal = false)
    {
        List<GameObject> openingPanels = new List<GameObject>();
        List<DietUIMovie> allUIFormsList = new List<DietUIMovie>(_LetALLUIMovie.Values);
        foreach(DietUIMovie panel in allUIFormsList)
        {
            if (panel.gameObject.activeInHierarchy)
            {
                if (containNormal || panel._AthleteUISill.UIForms_Type != UIFormType.Normal)
                {
                    openingPanels.Add(panel.gameObject);
                }
            }
        }

        return openingPanels;
    }
}
