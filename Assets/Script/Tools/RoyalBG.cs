using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class RoyalBG : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("LightList")]    public List<GameObject> RoyalDirt;
[UnityEngine.Serialization.FormerlySerializedAs("FX_LightBgGroup")]    public GameObject FX_RoyalOxReply;
    // Start is called before the first frame update
    void Start()
    {
        RoyalGoldsmith();
        //canvasAnimation();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RoyalGoldsmith() 
    {
        Sequence T = DOTween.Sequence();
        T.Append(RoyalDirt[0].GetComponent<Image>().DOFade(1, 0.15f));
        T.Append(RoyalDirt[0].GetComponent<Image>().DOFade(0, 0.15f));
        T.Join(RoyalDirt[1].GetComponent<Image>().DOFade(1, 0.15f));
        T.Append(RoyalDirt[1].GetComponent<Image>().DOFade(0, 0.15f));
        T.Join(RoyalDirt[2].GetComponent<Image>().DOFade(1, 0.15f));
        T.Append(RoyalDirt[2].GetComponent<Image>().DOFade(0, 0.15f));
        T.Join(RoyalDirt[3].GetComponent<Image>().DOFade(1, 0.15f));
        T.Append(RoyalDirt[3].GetComponent<Image>().DOFade(0, 0.15f));
        T.SetLoops(-1, loopType: LoopType.Restart);
    }
    public void RationGoldsmith() 
    {
        Sequence D = DOTween.Sequence();
        D.Append(transform.GetComponent<CanvasGroup>().DOFade(1, 1f));
        D.Append(transform.GetComponent<CanvasGroup>().DOFade(0, 1f));
        D.SetLoops(-1,loopType:LoopType.Yoyo);
    }
}
