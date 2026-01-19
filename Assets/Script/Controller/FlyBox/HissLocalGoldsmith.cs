using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class HissLocalGoldsmith : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("imageList")]    public List<Sprite> ValseDirt;
    private Image Valse;
[UnityEngine.Serialization.FormerlySerializedAs("speen")]    public float These;
    IEnumerator WrenTimely()
    {
        foreach(Sprite sprite in ValseDirt)
        {
            Valse.sprite = sprite;
            yield return new WaitForSeconds(These);
        }
    }
    private void OnEnable()
    {
        Valse = GetComponent<Image>();
        StartCoroutine(nameof(WrenTimely));
    }
    // private void OnDisable()
    // {
    //     StopCoroutine("playAction");
    // }
}
