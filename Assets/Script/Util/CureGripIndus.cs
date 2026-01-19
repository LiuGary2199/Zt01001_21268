// Project: HappyBingo-Real
// FileName: CureGripIndus.cs
// Author: AX
// CreateDate: 20230220
// CreateTime: 9:55
// Description:

using UnityEngine;
using UnityEngine.UI;

public class CureGripIndus : DietUIMovie
{
[UnityEngine.Serialization.FormerlySerializedAs("targetOffsetX")]    public float AbsorbDemiseX;
[UnityEngine.Serialization.FormerlySerializedAs("targetOffsetY")]    public float AbsorbDemiseY;
    private Material December;
[UnityEngine.Serialization.FormerlySerializedAs("currentOffsetX")]
    public float ItalianDemiseX;
[UnityEngine.Serialization.FormerlySerializedAs("currentOffsetY")]    public float ItalianDemiseY;
[UnityEngine.Serialization.FormerlySerializedAs("targetPosX")]
    public float AbsorbEatX;
[UnityEngine.Serialization.FormerlySerializedAs("targetPosY")]    public float AbsorbEatY;
[UnityEngine.Serialization.FormerlySerializedAs("shrinkTime")]
    public float MaracaRace= 0.3f;
    private EyesightSquatOvernight TenthOvernight;
[UnityEngine.Serialization.FormerlySerializedAs("targetObj")]    public GameObject AbsorbToo;


    private float MaracaForebearX= 0f;
    private float MaracaForebearY= 0f;


    private void Start()
    {
        if (AbsorbToo != null)
        {
            RectTransform Than= AbsorbToo.GetComponent<RectTransform>();
            AbsorbEatX = AbsorbToo.transform.localPosition.x;
            AbsorbEatY = AbsorbToo.transform.localPosition.y;
        }

        Vector4 centerMat = new Vector4(AbsorbEatX, AbsorbEatY, 0, 0);
        December = GetComponent<Image>().material;
        December.SetVector("_Center", centerMat);


        TenthOvernight = GetComponent<EyesightSquatOvernight>();
        if (AbsorbToo != null && TenthOvernight != null)
        {
            TenthOvernight.YewEntailLocal(AbsorbToo.gameObject.GetComponent<Image>());
        }
    }

    private void Update()
    {

        //从当前偏移量到目标偏移量差值显示收缩动画
        float valueX = Mathf.SmoothDamp(ItalianDemiseX, AbsorbDemiseX, ref MaracaForebearX, MaracaRace);
        float valueY = Mathf.SmoothDamp(ItalianDemiseY, AbsorbDemiseY, ref MaracaForebearY, MaracaRace);
        if (!Mathf.Approximately(valueX, ItalianDemiseX))
        {
            ItalianDemiseX = valueX;
            December.SetFloat("_SliderX", ItalianDemiseX);
        }

        if (!Mathf.Approximately(valueY, ItalianDemiseY))
        {
            ItalianDemiseY = valueY;
            December.SetFloat("_SliderY", ItalianDemiseY);
        }
    }
}