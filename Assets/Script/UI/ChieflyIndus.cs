using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChieflyIndus : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("sliderImage")]    public Image DebateLocal;
[UnityEngine.Serialization.FormerlySerializedAs("progressText")]    public Text AffinityLieu;

    void Start()
    {
        if (!PlayerPrefs.HasKey(CFeeble.Hot_Basement))
        {
            CardYarnTraffic.YewMakeup(CFeeble.Hot_Basement, I2.Loc.LocalizationManager.CurrentLanguage);
        }
        DebateLocal.fillAmount = 0;
        AffinityLieu.text = "0%";
    }

    void Update()
    {
        if (DebateLocal.fillAmount <= 0.8f || (LagFlowDon.instance.Coral && CashOutManager.UseCustomer().Ready))
        {
            DebateLocal.fillAmount += Time.deltaTime * .2f;
            AffinityLieu.text = (int)(DebateLocal.fillAmount * 100) + "%";
            if (DebateLocal.fillAmount >= 1)
            {
                EndingMine.SoAlong();
                EndingMine.SoAlong_FolkBus();
                Destroy(transform.parent.gameObject);
                LikeTraffic.instance.PuffSize();
            }
        }
    }
}
