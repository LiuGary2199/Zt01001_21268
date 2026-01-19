using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class PlayImageAnimation : MonoBehaviour
{
    public List<Sprite> imageList;
    private Image image;
    public float speen;
    IEnumerator playAction ()
    {
        foreach(Sprite sprite in imageList)
        {
            image.sprite = sprite;
            yield return new WaitForSeconds(speen);
        }
    }
    private void OnEnable()
    {
        image = GetComponent<Image>();
        StartCoroutine(nameof(playAction));
    }
    // private void OnDisable()
    // {
    //     StopCoroutine("playAction");
    // }
}
