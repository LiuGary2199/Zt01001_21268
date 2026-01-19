using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary> i2插件换图经常出问题 用这个脚本代替 </summary>
public class ChangeUiByLanguage : MonoBehaviour
{
    public Sprite English; //英语
    public Sprite Portuguese; //巴西
    public Sprite Russian; //俄语
    public Sprite Arabic; //阿拉伯
    public Sprite Japanese; //日语
    public Sprite Indonesian; //印度尼西亚语


    private void Awake()
    {
        Image Ui = GetComponent<Image>();
        string Language = I2.Loc.LocalizationManager.CurrentLanguage;
        try
        {
            switch (Language)
            {
                case "English":
                    Ui.sprite = English;
                    break;
                case "Portuguese (Brazil)":
                    Ui.sprite = Portuguese;
                    break;
                case "Russian":
                    Ui.sprite = Russian;
                    break;
                case "Arabic":
                    Ui.sprite = Arabic;
                    break;
                case "Japanese":
                    Ui.sprite = Japanese;
                    break;
                case "Indonesian":
                    Ui.sprite = Indonesian;
                    break;
                default:
                    Ui.sprite = English;
                    break;
            }
        }
        catch (System.Exception e)
        {
            Ui.sprite = English;
        }
    }
}
