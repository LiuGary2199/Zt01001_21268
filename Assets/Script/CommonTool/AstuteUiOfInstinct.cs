using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary> i2插件换图经常出问题 用这个脚本代替 </summary>
public class AstuteUiOfInstinct : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("English")]    public Sprite Dilemma; //英语
[UnityEngine.Serialization.FormerlySerializedAs("Portuguese")]    public Sprite Plasticity; //巴西
[UnityEngine.Serialization.FormerlySerializedAs("Russian")]    public Sprite Prevail; //俄语
[UnityEngine.Serialization.FormerlySerializedAs("Arabic")]    public Sprite Bluish; //阿拉伯
[UnityEngine.Serialization.FormerlySerializedAs("Japanese")]    public Sprite Activity; //日语
[UnityEngine.Serialization.FormerlySerializedAs("Indonesian")]    public Sprite Washington; //印度尼西亚语


    private void Awake()
    {
        Image Ui = GetComponent<Image>();
        string Language = I2.Loc.LocalizationManager.CurrentLanguage;
        try
        {
            switch (Language)
            {
                case "English":
                    Ui.sprite = Dilemma;
                    break;
                case "Portuguese (Brazil)":
                    Ui.sprite = Plasticity;
                    break;
                case "Russian":
                    Ui.sprite = Prevail;
                    break;
                case "Arabic":
                    Ui.sprite = Bluish;
                    break;
                case "Japanese":
                    Ui.sprite = Activity;
                    break;
                case "Indonesian":
                    Ui.sprite = Washington;
                    break;
                default:
                    Ui.sprite = Dilemma;
                    break;
            }
        }
        catch (System.Exception e)
        {
            Ui.sprite = Dilemma;
        }
    }
}
