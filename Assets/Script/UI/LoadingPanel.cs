using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadingPanel : MonoBehaviour
{
    public Image sliderImage;
    public Text progressText;

    void Start()
    {
        if (!PlayerPrefs.HasKey(CConfig.sys_language))
        {
            SaveDataManager.SetString(CConfig.sys_language, I2.Loc.LocalizationManager.CurrentLanguage);
        }
        sliderImage.fillAmount = 0;
        progressText.text = "0%";
    }

    void Update()
    {
        if (sliderImage.fillAmount <= 0.8f || (NetInfoMgr.instance.ready && CashOutManager.GetInstance().Ready))
        {
            sliderImage.fillAmount += Time.deltaTime * .2f;
            progressText.text = (int)(sliderImage.fillAmount * 100) + "%";
            if (sliderImage.fillAmount >= 1)
            {
                CommonUtil.IsApple();
                CommonUtil.IsApple_CashOut();
                Destroy(transform.parent.gameObject);
                MainManager.instance.gameInit();
            }
        }
    }
}
