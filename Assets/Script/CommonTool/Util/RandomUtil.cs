using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomUtil
{


    
    /// <summary>
    /// 带权随机
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="objs"></param>
    /// <param name="weights"></param>
    /// <returns></returns>
    public static T GetWeightRandom<T>(T[] objs, int[] weights)
    {
        int randomIndex = GetWeightRandomIndex(objs, weights);
        return objs[randomIndex];
    }

    public static int GetWeightRandomIndex<T>(T[] objs, int[] weights)
    {
   
        List<int> indexes = new List<int>();
        int totalWeight = 0;
        for (int i = 0; i < weights.Length; i++)
        {
            if (i >= objs.Length)
            {
                break;
            }
            int weight = weights[i];
            for (int j = 0; j < weight; j++)
            {
                indexes.Add(i);
            }
            totalWeight += weight;
        }

        if (totalWeight == 0)
        {
            Debug.Log(objs);
            Debug.Log(totalWeight);
        }

        int randomIndex = Random.Range(0, totalWeight);
     
        return indexes[randomIndex];
    }

    public static int GetWeightRandomIndex<T>(Dictionary<T, int> dict)
    {
        T[] keys = new T[dict.Count];
        int[] values = new int[dict.Count];
        dict.Keys.CopyTo(keys, 0);
        dict.Values.CopyTo(values, 0);
        return GetWeightRandomIndex(keys, values);
    }

    public static T GetWeightRandom<T>(Dictionary<T, int> dict)
    {
        T[] keys = new T[dict.Count];
        int[] values = new int[dict.Count];
        dict.Keys.CopyTo(keys, 0);
        dict.Values.CopyTo(values, 0);
        return GetWeightRandom(keys, values);
    }


    public static bool InChance(float chance)
    {
        return Random.Range(0, 100) <= chance * 100;
    }

    public static List<T> RandomSort<T>(List<T> list)
    {
        var random = new System.Random();
        var newList = new List<T>();
        foreach (var item in list)
        {
            newList.Insert(random.Next(newList.Count),item);
        }
        return newList;
    }


}
