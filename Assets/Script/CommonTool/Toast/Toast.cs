using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Toast : BaseUIForms
{
    public Text ToastText;

    public override void Display()
    {
        base.Display();

        ToastText.text = ToastManager.GetInstance().Info;
        StartCoroutine(nameof(autoCloseToast));
    }

    private IEnumerator autoCloseToast()
    {
        yield return new WaitForSeconds(2);
        CloseUIForm(GetType().Name);
    }

}
