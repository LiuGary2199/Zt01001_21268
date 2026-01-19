using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class LightBG : MonoBehaviour
{
    public List<GameObject> LightList;
    public GameObject FX_LightBgGroup;
    // Start is called before the first frame update
    void Start()
    {
        LightAnimation();
        //canvasAnimation();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LightAnimation() 
    {
        Sequence T = DOTween.Sequence();
        T.Append(LightList[0].GetComponent<Image>().DOFade(1, 0.15f));
        T.Append(LightList[0].GetComponent<Image>().DOFade(0, 0.15f));
        T.Join(LightList[1].GetComponent<Image>().DOFade(1, 0.15f));
        T.Append(LightList[1].GetComponent<Image>().DOFade(0, 0.15f));
        T.Join(LightList[2].GetComponent<Image>().DOFade(1, 0.15f));
        T.Append(LightList[2].GetComponent<Image>().DOFade(0, 0.15f));
        T.Join(LightList[3].GetComponent<Image>().DOFade(1, 0.15f));
        T.Append(LightList[3].GetComponent<Image>().DOFade(0, 0.15f));
        T.SetLoops(-1, loopType: LoopType.Restart);
    }
    public void canvasAnimation() 
    {
        Sequence D = DOTween.Sequence();
        D.Append(transform.GetComponent<CanvasGroup>().DOFade(1, 1f));
        D.Append(transform.GetComponent<CanvasGroup>().DOFade(0, 1f));
        D.SetLoops(-1,loopType:LoopType.Yoyo);
    }
}
