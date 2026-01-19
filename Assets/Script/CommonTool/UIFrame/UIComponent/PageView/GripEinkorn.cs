using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class GripEinkorn : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("mask")]    public RectTransform Must;
[UnityEngine.Serialization.FormerlySerializedAs("mypageview")]    public FolkLive Persuasion;
    private void Awake()
    {
        Persuasion.SoPageAstute = Immobility;
    }

    void Immobility(int index)
    {
        if (index >= this.transform.childCount) return;
        Vector3 pos= this.transform.GetChild(index).GetComponent<RectTransform>().position;
        Must.GetComponent<RectTransform>().position = pos;
    }
}
