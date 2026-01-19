using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class LightGroup : MonoBehaviour
{
    public GameObject LightYellowBG;
    public List<GameObject> LightYellow;
    public List<GameObject> LightPink;
    public List<GameObject> LightList;
    public GameObject LightGroup_1;
    public GameObject LightGroup_2;
    public GameObject LightGroup_3;
    public GameObject FX_Fire;
    public GameObject FireWork;
    public Sequence J;

    public IEnumerator LightController() 
    {
        LightGroup_1.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        LightGroup_2.SetActive(true);
    }

    public IEnumerator LottoLight() 
    {
        
        CloseAll(LightYellow);
        CloseAll(LightPink);
        float Delaytime = 0;
        float Delaytime_1 = 0;
        for (int i = 0; i < LightYellow.Count; i++) 
        {
            Delaytime += 0.01f;
            GameObject Item = LightYellow[i];
            yield return new WaitForSeconds(Delaytime);
            Item.SetActive(true);
        }
        for (int k = 0; k < LightPink.Count; k++)
        {
            Delaytime_1 += 0.01f;
            GameObject Item = LightPink[k];
            yield return new WaitForSeconds(Delaytime);
            Item.SetActive(true);
        }
    }
    public void OnRotate() 
    {
        StartCoroutine(LottoLight());
        FX_Fire.SetActive(false);
    }

    public void GetLotto() 
    {
        FX_Fire.SetActive(true);
        FireWork.SetActive(true);
        CloseAll(LightYellow);
        CloseAll(LightPink);
        var T = DOTween.Sequence();
        T.Append(LightYellowBG.GetComponent<Image>().DOFade(1, 0.2f));
        T.Append(LightYellowBG.GetComponent<Image>().DOFade(0.5f, 0.2f));
        T.Append(LightYellowBG.GetComponent<Image>().DOFade(1, 0.2f));
        T.SetLoops(3, LoopType.Yoyo).OnComplete(()=> 
        {
            LightYellowBG.GetComponent<Image>().color = new Color(1, 1, 1, 0.73f);

        });
    }

    public void CloseAll(List<GameObject> CloseList) 
    {
        for (int i = 0; i < CloseList.Count; i++)
        {
            GameObject Item = CloseList[i].gameObject;
            Item.SetActive(false);
        }
    }

    public void LightAnimation()
    {
        J = DOTween.Sequence();
        J.Append(LightList[0].GetComponent<Image>().DOFade(1, 0.15f));
        J.Append(LightList[0].GetComponent<Image>().DOFade(0, 0.15f));
        J.Join(LightList[1].GetComponent<Image>().DOFade(1, 0.15f));
        J.Append(LightList[1].GetComponent<Image>().DOFade(0, 0.15f));
        J.Join(LightList[2].GetComponent<Image>().DOFade(1, 0.15f));
        J.Append(LightList[2].GetComponent<Image>().DOFade(0, 0.15f));
        J.SetLoops(-1, loopType: LoopType.Restart);
    }

    // Start is called before the first frame update
    void Start()
    {
        FX_Fire.SetActive(false);
        LightYellowBG.GetComponent<Image>().color = new Color(1, 1, 1, 0.73f);
        StartCoroutine(LightController());
        LightAnimation();
    }

    private void OnEnable()
    {
        FX_Fire.SetActive(false);
        LightGroup_3.SetActive(true);
        LightYellowBG.GetComponent<Image>().color = new Color(1, 1, 1, 0.73f);
        StartCoroutine(LightController());
        LightAnimation();
        FireWork.SetActive(false);
    }
    private void OnDisable()
    {
        FX_Fire.SetActive(false);
        LightGroup_1.SetActive(false);
        LightGroup_2.SetActive(false);
        LightYellowBG.GetComponent<Image>().color = new Color(1, 1, 1, 0.73f);
        J.Kill();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
