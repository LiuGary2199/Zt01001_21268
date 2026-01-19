using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class RoyalReply : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("LightYellowBG")]    public GameObject RoyalCavityBG;
[UnityEngine.Serialization.FormerlySerializedAs("LightYellow")]    public List<GameObject> RoyalCavity;
[UnityEngine.Serialization.FormerlySerializedAs("LightPink")]    public List<GameObject> RoyalYolk;
[UnityEngine.Serialization.FormerlySerializedAs("LightList")]    public List<GameObject> RoyalDirt;
[UnityEngine.Serialization.FormerlySerializedAs("LightGroup_1")]    public GameObject RoyalReply_1;
[UnityEngine.Serialization.FormerlySerializedAs("LightGroup_2")]    public GameObject RoyalReply_2;
[UnityEngine.Serialization.FormerlySerializedAs("LightGroup_3")]    public GameObject RoyalReply_3;
[UnityEngine.Serialization.FormerlySerializedAs("FX_Fire")]    public GameObject FX_Barb;
[UnityEngine.Serialization.FormerlySerializedAs("FireWork")]    public GameObject BarbScat;
[UnityEngine.Serialization.FormerlySerializedAs("J")]    public Sequence J;

    public IEnumerator RoyalTyrannical() 
    {
        RoyalReply_1.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        RoyalReply_2.SetActive(true);
    }

    public IEnumerator StintRoyal() 
    {
        
        TodayMat(RoyalCavity);
        TodayMat(RoyalYolk);
        float Delaytime = 0;
        float Delaytime_1 = 0;
        for (int i = 0; i < RoyalCavity.Count; i++) 
        {
            Delaytime += 0.01f;
            GameObject Item = RoyalCavity[i];
            yield return new WaitForSeconds(Delaytime);
            Item.SetActive(true);
        }
        for (int k = 0; k < RoyalYolk.Count; k++)
        {
            Delaytime_1 += 0.01f;
            GameObject Item = RoyalYolk[k];
            yield return new WaitForSeconds(Delaytime);
            Item.SetActive(true);
        }
    }
    public void OnRotate() 
    {
        StartCoroutine(StintRoyal());
        FX_Barb.SetActive(false);
    }

    public void UseStint() 
    {
        FX_Barb.SetActive(true);
        BarbScat.SetActive(true);
        TodayMat(RoyalCavity);
        TodayMat(RoyalYolk);
        var T = DOTween.Sequence();
        T.Append(RoyalCavityBG.GetComponent<Image>().DOFade(1, 0.2f));
        T.Append(RoyalCavityBG.GetComponent<Image>().DOFade(0.5f, 0.2f));
        T.Append(RoyalCavityBG.GetComponent<Image>().DOFade(1, 0.2f));
        T.SetLoops(3, LoopType.Yoyo).OnComplete(()=> 
        {
            RoyalCavityBG.GetComponent<Image>().color = new Color(1, 1, 1, 0.73f);

        });
    }

    public void TodayMat(List<GameObject> CloseList) 
    {
        for (int i = 0; i < CloseList.Count; i++)
        {
            GameObject Item = CloseList[i].gameObject;
            Item.SetActive(false);
        }
    }

    public void RoyalGoldsmith()
    {
        J = DOTween.Sequence();
        J.Append(RoyalDirt[0].GetComponent<Image>().DOFade(1, 0.15f));
        J.Append(RoyalDirt[0].GetComponent<Image>().DOFade(0, 0.15f));
        J.Join(RoyalDirt[1].GetComponent<Image>().DOFade(1, 0.15f));
        J.Append(RoyalDirt[1].GetComponent<Image>().DOFade(0, 0.15f));
        J.Join(RoyalDirt[2].GetComponent<Image>().DOFade(1, 0.15f));
        J.Append(RoyalDirt[2].GetComponent<Image>().DOFade(0, 0.15f));
        J.SetLoops(-1, loopType: LoopType.Restart);
    }

    // Start is called before the first frame update
    void Start()
    {
        FX_Barb.SetActive(false);
        RoyalCavityBG.GetComponent<Image>().color = new Color(1, 1, 1, 0.73f);
        StartCoroutine(RoyalTyrannical());
        RoyalGoldsmith();
    }

    private void OnEnable()
    {
        FX_Barb.SetActive(false);
        RoyalReply_3.SetActive(true);
        RoyalCavityBG.GetComponent<Image>().color = new Color(1, 1, 1, 0.73f);
        StartCoroutine(RoyalTyrannical());
        RoyalGoldsmith();
        BarbScat.SetActive(false);
    }
    private void OnDisable()
    {
        FX_Barb.SetActive(false);
        RoyalReply_1.SetActive(false);
        RoyalReply_2.SetActive(false);
        RoyalCavityBG.GetComponent<Image>().color = new Color(1, 1, 1, 0.73f);
        J.Kill();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
