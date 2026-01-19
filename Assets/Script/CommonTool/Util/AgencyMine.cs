using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AgencyMine
{
    public static string BoomerMyFog(double a)
    {
        string str = Math.Round(a, EndingFeeble.SmearEscape).ToString();
        string language = I2.Loc.LocalizationManager.CurrentLanguage;
        if (language == "Russian" || language == "Portuguese (Brazil)")
            str = str.Replace(".", ",");
        return str;
    }

    public static double BoomerSmear(double num)
    {
        return Math.Round(num, EndingFeeble.SmearEscape);
    }

    public static double Smear(double a)
    {
        return Math.Round(a, EndingFeeble.SmearEscape);
    }
}