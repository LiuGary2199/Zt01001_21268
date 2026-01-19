using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BardTraffic : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("pool")]    public List<GameObject> Levy;
[UnityEngine.Serialization.FormerlySerializedAs("prefab")]    public GameObject Packer;
    private Transform PackerComedy;
    private string TankerMute;

    public void SizeBardTraffic(GameObject obj, Transform parent, int count, string _objectName)
    {
        Packer = obj;
        TankerMute = _objectName;
        Levy = new List<GameObject>(count);
        PackerComedy = parent;
        for (int i = 0; i < count; i++)
        {
            GameObject objClone = GameObject.Instantiate(Packer, PackerComedy) as GameObject;
            //objClone.transform.parent = prefabParent;//为克隆出来的子弹指定父物体
            objClone.name = TankerMute + i.ToString();
            objClone.SetActive(false);
            Levy.Add(objClone);
        }
    }
    public void DevoteBardSitHale(GameObject obj)
    {
        Levy.Add(obj);
    }

    public GameObject UseFrisky()
    {
        //遍历缓存池 找空闲的物体
        foreach (GameObject iter in Levy)
        {
            if (!iter.activeSelf)
            {
                iter.transform.SetParent(PackerComedy);
                iter.SetActive(true);
                return iter;
            }
        }
        GameObject newPrefab = GameObject.Instantiate(Packer) as GameObject;
        newPrefab.transform.SetParent(PackerComedy);
        newPrefab.name = TankerMute + Levy.Count.ToString();
        newPrefab.SetActive(true);
        Levy.Add(newPrefab);
        return newPrefab;
    }

    public void TodayMat()
    {
        foreach (GameObject iter in Levy)
        {
            if (iter.activeSelf)
            {
                iter.SetActive(false);
            }
        }
    }
    public void FederalMat()
    {
        foreach (GameObject iter in Levy)
        {
            Destroy(iter);
        }
        Destroy(PackerComedy);
        Destroy(this.gameObject);
    }
}
