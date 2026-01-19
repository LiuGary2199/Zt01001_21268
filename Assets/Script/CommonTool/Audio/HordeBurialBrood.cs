/***
 * 
 * AudioSource组件管理(音效，背景音乐除外)
 * 
 * **/
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HordeBurialBrood 
{
    //音乐的管理者
    private GameObject HordeDon;
    //音乐组件管理队列
    private List<AudioSource> HordeInnovatorBrood;
    //音乐组件默认容器最大值  
    private int HutHobby= 25;
    public HordeBurialBrood(SuiteDon audioMgr)
    {
        HordeDon = audioMgr.gameObject;
        SizeHordeBurialBrood();
    }
  
    /// <summary>
    /// 初始化队列
    /// </summary>
    private void SizeHordeBurialBrood()
    {
        HordeInnovatorBrood = new List<AudioSource>();
        for(int i = 0; i < HutHobby; i++)
        {
            SitHordeBurialViaPearDon();
        }
    }
    /// <summary>
    /// 给音乐的管理者添加音频组件，同时组件加入队列
    /// </summary>
    private AudioSource SitHordeBurialViaPearDon()
    {
        AudioSource audio = HordeDon.AddComponent<AudioSource>();
        HordeInnovatorBrood.Add(audio);
        return audio;
    }
    /// <summary>
    /// 获取一个音频组件
    /// </summary>
    /// <param name="audioMgr"></param>
    /// <returns></returns>
    public AudioSource UseHordeInnovator()
    {
        if (HordeInnovatorBrood.Count > 0)
        {
            AudioSource audio = HordeInnovatorBrood.Find(t => !t.isPlaying);
            if (audio)
            {
                HordeInnovatorBrood.Remove(audio);
                return audio;
            }
            //队列中没有了，需额外添加
            return SitHordeBurialViaPearDon();
            //直接返回队列中存在的组件
            //return AudioComponentQueue.Dequeue();
        }
        else
        {
            //队列中没有了，需额外添加
            return  SitHordeBurialViaPearDon();
        }
    }
    /// <summary>
    /// 没有被使用的音频组件返回给队列
    /// </summary>
    /// <param name="audio"></param>
    public void ItUseHordeInnovator(AudioSource audio)
    {
        if (HordeInnovatorBrood.Contains(audio)) return;
        if (HordeInnovatorBrood.Count >= HutHobby)
        {
            GameObject.Destroy(audio);
            //Debug.Log("删除组件");
        }
        else
        {
            audio.clip = null;
            HordeInnovatorBrood.Add(audio);
        }

        //Debug.Log("队列长度是" + AudioComponentQueue.Count);
    }
    
}
