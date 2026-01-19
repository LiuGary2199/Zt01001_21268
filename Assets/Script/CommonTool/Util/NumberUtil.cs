using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NumberUtil
{
    public static string DoubleToStr(double a)
    {
        string str = Math.Round(a, CommonConfig.RoundDigits).ToString();
        string language = I2.Loc.LocalizationManager.CurrentLanguage;
        if (language == "Russian" || language == "Portuguese (Brazil)")
            str = str.Replace(".", ",");
        return str;
    }

    public static double DoubleRound(double num)
    {
        return Math.Round(num, CommonConfig.RoundDigits);
    }

    public static double Round(double a)
    {
        return Math.Round(a, CommonConfig.RoundDigits);
    }
}