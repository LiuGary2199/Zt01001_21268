using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Oasis : DietUIMovie
{
[UnityEngine.Serialization.FormerlySerializedAs("ToastText")]    public Text OasisLieu;

    public override void Display()
    {
        base.Display();

        OasisLieu.text = OasisTraffic.UseCustomer().Flow;
        StartCoroutine(nameof(PrayTodayOasis));
    }

    private IEnumerator PrayTodayOasis()
    {
        yield return new WaitForSeconds(2);
        TodayUIArch(GetType().Name);
    }

}
