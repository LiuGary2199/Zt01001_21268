using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JoinerMine
{


    
    /// <summary>
    /// 带权随机
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="objs"></param>
    /// <param name="weights"></param>
    /// <returns></returns>
    public static T UseResistJoiner<T>(T[] objs, int[] weights)
    {
        int randomIndex = UseResistJoinerLipid(objs, weights);
        return objs[randomIndex];
    }

    public static int UseResistJoinerLipid<T>(T[] objs, int[] weights)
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

    public static int UseResistJoinerLipid<T>(Dictionary<T, int> dict)
    {
        T[] keys = new T[dict.Count];
        int[] values = new int[dict.Count];
        dict.Keys.CopyTo(keys, 0);
        dict.Values.CopyTo(values, 0);
        return UseResistJoinerLipid(keys, values);
    }

    public static T UseResistJoiner<T>(Dictionary<T, int> dict)
    {
        T[] keys = new T[dict.Count];
        int[] values = new int[dict.Count];
        dict.Keys.CopyTo(keys, 0);
        dict.Values.CopyTo(values, 0);
        return UseResistJoiner(keys, values);
    }


    public static bool InFlavin(float chance)
    {
        return Random.Range(0, 100) <= chance * 100;
    }

    public static List<T> JoinerPart<T>(List<T> list)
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
