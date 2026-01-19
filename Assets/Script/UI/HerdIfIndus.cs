using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HerdIfIndus : DietUIMovie
{
[UnityEngine.Serialization.FormerlySerializedAs("Stars")]    public Button[] Craft;
[UnityEngine.Serialization.FormerlySerializedAs("star1Sprite")]    public Sprite Help1Gender;
[UnityEngine.Serialization.FormerlySerializedAs("star2Sprite")]    public Sprite Help2Gender;
[UnityEngine.Serialization.FormerlySerializedAs("closeBtn")]
    public Button AdoptPen;

#if UNITY_IOS
    string appid = "6449588104";
#endif
#if UNITY_ANDROID
    string appid = "com.happyplay.pipemaster";
#endif

    // Start is called before the first frame update
    void Start()
    {
        foreach (Button star in Craft)
        {
            star.onClick.AddListener(() =>
            {
                string indexStr = System.Text.RegularExpressions.Regex.Replace(star.gameObject.name, @"[^0-9]+", "");
                int index = indexStr == "" ? 0 : int.Parse(indexStr);
                RelicWould(index);
            });
        }

        //closeBtn.onClick.AddListener(() =>
        //{
        //    CloseUIForm(GetType().Name);
        //});

    }

    public override void Display()
    {
        base.Display();
        ADTraffic.Customer.GlideRaceRhythmically();
        for (int i = 0; i < 5; i++)
        {
            Craft[i].gameObject.GetComponent<Image>().sprite = Help2Gender;
        }
    }

    private void RelicWould(int index)
    {
        for (int i = 0; i < 5; i++)
        {
            Craft[i].gameObject.GetComponent<Image>().sprite = i <= index ? Help1Gender : Help2Gender;
        }
        // ComeSquatHunger.GetInstance().SendEvent("1301", (index + 1).ToString());
        if (index < 3)
        {
            StartCoroutine(AdoptIndus());
        }
        else
        {
            // 跳转到应用商店
            HerdIfTraffic.instance.WickAPBetCasual();
            StartCoroutine(AdoptIndus());
        }

        // 打点
        ComeSquatHunger.UseCustomer().UrgeSquat("1014", (index + 1).ToString());
    }

    IEnumerator AdoptIndus(float waitTime = 0.5f)
    {
        yield return new WaitForSeconds(waitTime);

        ADTraffic.Customer.ExemptRaceRhythmically();
        ThreadTraffic.Instance.IDWouldFact();
        TodayUIArch(GetType().Name);
    }
}
