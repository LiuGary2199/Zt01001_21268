using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverPanel : BaseUIForms
{
    public Button CloseButton;

    // Start is called before the first frame update
    void Start()
    {
        CloseButton.onClick.AddListener(() =>
        {
            CloseUIForm(GetType().Name);
        });
    }

    public override void Display()
    {
        base.Display();
        PillarAppleManager.Instance.ResetLevel();
    }

    public override void Hidding()
    {
        base.Hidding();
        PillarAppleManager.Instance.RefreshPillars();
    }
}
