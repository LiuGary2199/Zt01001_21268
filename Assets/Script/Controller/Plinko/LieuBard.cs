using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LieuBard : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("textPrefab")]    public GameObject BindPursue; // 文本框预设体
[UnityEngine.Serialization.FormerlySerializedAs("textCount")]    public int BindHobby= 10; // 文本框数量
    public static LieuBard Instance;

    private Queue<GameObject> BindBard; // 文本框缓存池

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // 初始化缓存池
        BindBard = new Queue<GameObject>();
        for (int i = 0; i < BindHobby; i++)
        {
            GameObject textObject = Instantiate(BindPursue,transform);
            textObject.SetActive(false);
            BindBard.Enqueue(textObject);
        }
    }

    public  GameObject UseLieu()
    {
        if (BindBard.Count > 0)
        {
            GameObject textObject = BindBard.Dequeue();
            textObject.SetActive(true);
            return textObject;
        }
        else
        {
            GameObject textObject = Instantiate(BindPursue,transform);
            textObject.SetActive(true);
            return textObject;
        }
    }

    public void RowLieu(GameObject textObject)
    {
        textObject.SetActive(false);
        BindBard.Enqueue(textObject);
    }
}