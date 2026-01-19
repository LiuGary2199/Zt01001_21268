using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextPool : MonoBehaviour
{
    public GameObject textPrefab; // 文本框预设体
    public int textCount = 10; // 文本框数量
    public static TextPool Instance;

    private Queue<GameObject> textPool; // 文本框缓存池

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // 初始化缓存池
        textPool = new Queue<GameObject>();
        for (int i = 0; i < textCount; i++)
        {
            GameObject textObject = Instantiate(textPrefab,transform);
            textObject.SetActive(false);
            textPool.Enqueue(textObject);
        }
    }

    public  GameObject GetText()
    {
        if (textPool.Count > 0)
        {
            GameObject textObject = textPool.Dequeue();
            textObject.SetActive(true);
            return textObject;
        }
        else
        {
            GameObject textObject = Instantiate(textPrefab,transform);
            textObject.SetActive(true);
            return textObject;
        }
    }

    public void PutText(GameObject textObject)
    {
        textObject.SetActive(false);
        textPool.Enqueue(textObject);
    }
}