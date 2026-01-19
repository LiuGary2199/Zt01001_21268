using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SocialGrip : DietUIMovie
{
[UnityEngine.Serialization.FormerlySerializedAs("targetObj")]
    public GameObject AbsorbToo;
[UnityEngine.Serialization.FormerlySerializedAs("CurrentRadius")]
    public float AthleteRumble;
[UnityEngine.Serialization.FormerlySerializedAs("TargetRadius")]    public float EntailRumble;
[UnityEngine.Serialization.FormerlySerializedAs("shrinkTime")]    public float MaracaRace=0f;

    private Material December;



    private EyesightSquatOvernight TenthOvernight;


    private void Start()
    {

        Vector3 targetPos = AbsorbToo.transform.localPosition;
        Vector4 centerMat = new Vector4(targetPos.x, targetPos.y, 0, 0);
        December = GetComponent<Image>().material;
        December.SetVector("_Center", centerMat);


        TenthOvernight = GetComponent<EyesightSquatOvernight>();
        if (TenthOvernight != null)
        {
            TenthOvernight.YewEntailLocal(AbsorbToo.gameObject.GetComponent<Image>());
        }

    }

  
    /// <summary>
    /// 收缩速度
    /// </summary>
    private float MaracaForebear= 0f;
    private void Update()
    {
  
        float value = Mathf.SmoothDamp(AthleteRumble, EntailRumble, ref MaracaForebear, MaracaRace);
        if (!Mathf.Approximately(value, AthleteRumble))
        {
            AthleteRumble = value;
            December.SetFloat("_Slider", AthleteRumble);

        }

    }


}
