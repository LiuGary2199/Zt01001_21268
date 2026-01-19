using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public List<GameObject> pool;
    public GameObject prefab;
    private Transform prefabParent;
    private string objectName;

    public void InitPoolManager(GameObject obj, Transform parent, int count, string _objectName)
    {
        prefab = obj;
        objectName = _objectName;
        pool = new List<GameObject>(count);
        prefabParent = parent;
        for (int i = 0; i < count; i++)
        {
            GameObject objClone = GameObject.Instantiate(prefab, prefabParent) as GameObject;
            //objClone.transform.parent = prefabParent;//为克隆出来的子弹指定父物体
            objClone.name = objectName + i.ToString();
            objClone.SetActive(false);
            pool.Add(objClone);
        }
    }
    public void BufferPoolAddItem(GameObject obj)
    {
        pool.Add(obj);
    }

    public GameObject GetObject()
    {
        //遍历缓存池 找空闲的物体
        foreach (GameObject iter in pool)
        {
            if (!iter.activeSelf)
            {
                iter.transform.SetParent(prefabParent);
                iter.SetActive(true);
                return iter;
            }
        }
        GameObject newPrefab = GameObject.Instantiate(prefab) as GameObject;
        newPrefab.transform.SetParent(prefabParent);
        newPrefab.name = objectName + pool.Count.ToString();
        newPrefab.SetActive(true);
        pool.Add(newPrefab);
        return newPrefab;
    }

    public void CloseAll()
    {
        foreach (GameObject iter in pool)
        {
            if (iter.activeSelf)
            {
                iter.SetActive(false);
            }
        }
    }
    public void DestroyAll()
    {
        foreach (GameObject iter in pool)
        {
            Destroy(iter);
        }
        Destroy(prefabParent);
        Destroy(this.gameObject);
    }
}
