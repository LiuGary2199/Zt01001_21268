using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// 消息传递的参数
/// </summary>
public class AntennaYarn
{
    /*
     *  1.创建独立的消息传递数据结构，而不使用object，是为了避免数据传递时的类型强转
     *  2.制作过程中遇到实际需要传递的数据类型，在这里定义即可
     *  3.实际项目中需要传递参数的类型其实并没有很多种，这种方式基本可以满足需求
     */
    public bool FloodTame;
    public bool FloodTame2;
    public int FloodInt;
    public int FloodInt2;
    public int FloodInt3;
    public float FloodWidow;
    public float FloodWidow2;
    public double FloodBoomer;
    public double FloodBoomer2;
    public string FloodMakeup;
    public string FloodMakeup2;
    public GameObject FloodFactFrisky;
    public GameObject FloodFactFrisky2;
    public GameObject FloodFactFrisky3;
    public GameObject FloodFactFrisky4;
    public Transform FloodUnadorned;
    public List<string> FloodMakeupDirt;
    public List<Vector2> FloodEye2Dirt;
    public List<int> FloodBowDirt;
    public System.Action IgneousLungBulb;
    public Vector2 Rye2_1;
    public Vector2 Rye2_2;
    public AntennaYarn()
    {
    }
    public AntennaYarn(Vector2 v2_1)
    {
        Rye2_1 = v2_1;
    }
    public AntennaYarn(Vector2 v2_1, Vector2 v2_2)
    {
        Rye2_1 = v2_1;
        Rye2_2 = v2_2;
    }
    /// <summary>
    /// 创建一个带bool类型的数据
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public AntennaYarn(bool value)
    {
        FloodTame = value;
    }
    public AntennaYarn(bool value, bool value2)
    {
        FloodTame = value;
        FloodTame2 = value2;
    }
    /// <summary>
    /// 创建一个带int类型的数据
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public AntennaYarn(int value)
    {
        FloodInt = value;
    }
    public AntennaYarn(int value, int value2)
    {
        FloodInt = value;
        FloodInt2 = value2;
    }
    public AntennaYarn(int value, int value2, int value3)
    {
        FloodInt = value;
        FloodInt2 = value2;
        FloodInt3 = value3;
    }
    public AntennaYarn(List<int> value,List<Vector2> value2)
    {
        FloodBowDirt = value;
        FloodEye2Dirt = value2;
    }
    /// <summary>
    /// 创建一个带float类型的数据
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public AntennaYarn(float value)
    {
        FloodWidow = value;
    }
    public AntennaYarn(float value,float value2)
    {
        FloodWidow = value;
        FloodWidow = value2;
    }
    /// <summary>
    /// 创建一个带double类型的数据
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public AntennaYarn(double value)
    {
        FloodBoomer = value;
    }
    public AntennaYarn(double value, double value2)
    {
        FloodBoomer = value;
        FloodBoomer = value2;
    }
    /// <summary>
    /// 创建一个带string类型的数据
    /// </summary>
    /// <param name="value"></param>
    public AntennaYarn(string value)
    {
        FloodMakeup = value;
    }
    /// <summary>
    /// 创建两个带string类型的数据
    /// </summary>
    /// <param name="value1"></param>
    /// <param name="value2"></param>
    public AntennaYarn(string value1,string value2)
    {
        FloodMakeup = value1;
        FloodMakeup2 = value2;
    }
    public AntennaYarn(GameObject value1)
    {
        FloodFactFrisky = value1;
    }

    public AntennaYarn(Transform transform)
    {
        FloodUnadorned = transform;
    }
}

