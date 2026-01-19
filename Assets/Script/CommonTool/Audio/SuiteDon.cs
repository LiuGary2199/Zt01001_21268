/***
 * 
 * 音乐管理器
 * 
 * **/
using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SuiteDon : LobeFoodstuff<SuiteDon>
{
    //音频组件管理队列的对象
    private HordeBurialBrood HordeBrood;
    // 用于播放背景音乐的音乐源
    private AudioSource m_OrSuite= null;
    //播放音效的音频组件管理列表
    private List<AudioSource> HissHordeBurialDirt;
    //检查已经播放的音频组件列表中没有播放的组件的更新频率
    private float StonyMystique= 2f;
    //背景音乐开关
    private bool _OxSuiteForbid;
    //音效开关
    private bool _RatifySuiteForbid;
    //音乐音量
    private float _OxBrutal= 1f;
    //音效音量
    private float _RatifyBrutal= 1f;
    string BGM_Mute= "";

    public Dictionary<string, AudioModel> HordeOverseeAero;
    public Dictionary<string, AudioClip> HordeMarkAero;

    public List<string> RenameMuteReply;
    // 控制背景音乐音量大小
    public float OxBrutal    {
        get
        {
            return OxSuiteForbid ? GasBrutal(BGM_Mute) : 0f;
        }
        set
        {
            _OxBrutal = value;
            //背景音乐开的状态下，声音随控制调节
        }
    }

    //控制音效音量的大小
    public float RatifyBemoan    {
        get { return _RatifyBrutal; }
        set
        {
            _RatifyBrutal = value;
            YewMatRatifyBrutal();
        }
    }
    //控制背景音乐开关
    public bool OxSuiteForbid    {
        get
        {

            _OxSuiteForbid = CardYarnTraffic.UseTame("_BgMusicSwitch");
            return _OxSuiteForbid;
        }
        set
        {
            if (m_OrSuite)
            {
                _OxSuiteForbid = value;
                CardYarnTraffic.YewTame("_BgMusicSwitch", _OxSuiteForbid);
                m_OrSuite.volume = OxBrutal;
            }
        }
    }
    public void setJayTodayKeaRace()
    {
        m_OrSuite.volume = 0;
    }
    public void AshJayFurnaceKeaRace()
    {
        m_OrSuite.volume = OxBrutal;
    }
    //控制音效开关
    public bool RatifySuiteForbid    {
        get
        {
            _RatifySuiteForbid = CardYarnTraffic.UseTame("_EffectMusicSwitch");
            return _RatifySuiteForbid;
        }
        set
        {
            _RatifySuiteForbid = value;
            CardYarnTraffic.YewTame("_EffectMusicSwitch", _RatifySuiteForbid);

        }
    }
    public SuiteDon()
    {
        HissHordeBurialDirt = new List<AudioSource>();
    }
    protected override void Awake()
    {
        RenameMuteReply = new List<string>();
        if (!PlayerPrefs.HasKey("first_music_setBool") || !CardYarnTraffic.UseTame("first_music_set"))
        {
            CardYarnTraffic.YewTame("first_music_set", true);
            CardYarnTraffic.YewTame("_BgMusicSwitch", true);
            CardYarnTraffic.YewTame("_EffectMusicSwitch", true);
        }
        HordeBrood = new HordeBurialBrood(this);

        TextAsset json = Resources.Load<TextAsset>("Audio/AudioInfo");
        HordeOverseeAero = JsonMapper.ToObject<Dictionary<string, AudioModel>>(json.text);
    }
    private void Start()
    {
        StartCoroutine(nameof(StonyItFenHordeInnovator));
    }
    public void SizeSuiteDon()
    {
        HordeMarkAero = new Dictionary<string, AudioClip>();
        foreach (string key in HordeOverseeAero.Keys)
        {
            HordeMarkAero.Add(key, Resources.Load<AudioClip>(HordeOverseeAero[key].filePath));
        }

    }
    /// <summary>
    /// 定时检查没有使用的音频组件并回收
    /// </summary>
    /// <returns></returns>
    IEnumerator StonyItFenHordeInnovator()
    {
        while (true)
        {
            //定时更新
            yield return new WaitForSeconds(StonyMystique);
            for (int i = 0; i < HissHordeBurialDirt.Count; i++)
            {
                //防止数据越界
                if (i < HissHordeBurialDirt.Count)
                {
                    //确保物体存在
                    if (HissHordeBurialDirt[i])
                    {
                        //音频为空或者没有播放为返回队列条件
                        if ((HissHordeBurialDirt[i].clip == null || !HissHordeBurialDirt[i].isPlaying))
                        {
                            //返回队列
                            HordeBrood.ItUseHordeInnovator(HissHordeBurialDirt[i]);
                            //从播放列表中删除
                            HissHordeBurialDirt.Remove(HissHordeBurialDirt[i]);
                        }
                    }
                    else
                    {
                        //移除在队列中被销毁但是是在list中存在的垃圾数据
                        HissHordeBurialDirt.Remove(HissHordeBurialDirt[i]);
                    }
                }

            }
        }
    }
    /// <summary>
    /// 设置当前播放的所有音效的音量
    /// </summary>
    private void YewMatRatifyBrutal()
    {
        for (int i = 0; i < HissHordeBurialDirt.Count; i++)
        {
            if (HissHordeBurialDirt[i] && HissHordeBurialDirt[i].isPlaying)
            {
                HissHordeBurialDirt[i].volume = _RatifySuiteForbid ? _RatifyBrutal : 0f;
            }
        }
    }
    /// <summary>
    /// 播放背景音乐，传进一个音频剪辑的name
    /// </summary>
    /// <param name="bgName"></param>
    /// <param name="restart"></param>
    private void HissOxDiet(object bgName, bool restart = false)
    {

        BGM_Mute = bgName.ToString();
        if (m_OrSuite == null)
        {
            //拿到一个音频组件  背景音乐组件在某一时间段唯一存在
            m_OrSuite = HordeBrood.UseHordeInnovator();
            //开启循环
            m_OrSuite.loop = true;
            //开始播放
            m_OrSuite.playOnAwake = false;
            //加入播放列表
            //PlayAudioSourceList.Add(m_bgMusic);
        }

        if (!OxSuiteForbid)
        {
            m_OrSuite.volume = 0;
        }

        //定义一个空的字符串
        string curBgName = string.Empty;
        //如果这个音乐源的音频剪辑不为空的话
        if (m_OrSuite.clip != null)
        {
            //得到这个音频剪辑的name
            curBgName = m_OrSuite.clip.name;
        }

        // 根据用户的音频片段名称, 找到AuioClip, 然后播放,
        //ResourcesMgr是提前定义好的查找音频剪辑对应路径的单例脚本，并动态加载出来
        //AudioClip clip = Resources.Load<AudioClip>(AudioSettingDict[BGM_Name].filePath);
        AudioClip clip = HordeMarkAero[BGM_Mute];

        //如果找到了，不为空
        if (clip != null)
        {
            //如果这个音频剪辑已经复制给类音频源，切正在播放，那么直接跳出
            if (clip.name == curBgName && !restart)
            {
                return;
            }
            //否则，把改音频剪辑赋值给音频源，然后播放
            m_OrSuite.clip = clip;
            m_OrSuite.volume = OxBrutal;
            m_OrSuite.Play();
        }
        else
        {
            //没找到直接报错
            // 异常, 调用写日志的工具类.
            //UnityEngine.Debug.Log("没有找到音频片段");
            if (m_OrSuite.isPlaying)
            {
                m_OrSuite.Stop();
            }
            m_OrSuite.clip = null;
        }
    }
    /// <summary>
    /// 播放音效
    /// </summary>
    /// <param name="effectName"></param>
    /// <param name="defAudio"></param>
    /// <param name="volume"></param>
    private void HissRatifyDiet(object effectName, bool defAudio = true, float volume = 1f)
    {
        if (!RatifySuiteForbid)
        {
            return;
        }
        //获取音频组件
        AudioSource m_effectMusic = HordeBrood.UseHordeInnovator();
        if (m_effectMusic.isPlaying)
        {
            //Debug.Log("-------------------------------当前音效正在播放,直接返回");
            return;
        };
        m_effectMusic.loop = false;
        m_effectMusic.playOnAwake = false;
        m_effectMusic.volume = GasBrutal(effectName.ToString());
        //Debug.Log(m_effectMusic.volume);
        //根据查找路径加载对应的音频剪辑
        //Debug.Log(AudioSettingDict[effectName.ToString()].filePath);
        //AudioClip clip = Resources.Load<AudioClip>(AudioSettingDict[effectName.ToString()].filePath);
        AudioClip clip = HordeMarkAero[effectName.ToString()];
        //如果为空的话，直接报错，然后跳出
        if (clip == null)
        {
            UnityEngine.Debug.Log("没有找到音效片段");
            //没加入播放列表直接返回给队列
            HordeBrood.ItUseHordeInnovator(m_effectMusic);
            return;
        }
        m_effectMusic.clip = clip;
        //加入播放列表
        HissHordeBurialDirt.Add(m_effectMusic);
        //否则，就是clip不为空的话，如果defAudio=true，直接播放
        if (defAudio)
        {
            //Debug.Log("音效播放");
            m_effectMusic.PlayOneShot(clip, volume);
        }
        else
        {
            //指定点播放
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
        }
    }
    private void HissRatifyDiet(object effectName, float start, float end)
    {
        bool defAudio = true;
        float volume = 1f;
        if (!RatifySuiteForbid)
        {
            return;
        }
        //获取音频组件
        AudioSource m_effectMusic = HordeBrood.UseHordeInnovator();
        if (m_effectMusic.isPlaying)
        {
            Debug.Log("-------------------------------当前音效正在播放,直接返回");
            return;
        };
        m_effectMusic.loop = false;
        m_effectMusic.playOnAwake = false;
        m_effectMusic.volume = GasBrutal(effectName.ToString());
        //Debug.Log(m_effectMusic.volume);
        //根据查找路径加载对应的音频剪辑
        //AudioClip clip = Resources.Load<AudioClip>(AudioSettingDict[effectName.ToString()].filePath);
        AudioClip clip = HordeMarkAero[effectName.ToString()];
        //如果为空的话，直接报错，然后跳出
        if (clip == null)
        {
            UnityEngine.Debug.Log("没有找到音效片段");
            //没加入播放列表直接返回给队列
            HordeBrood.ItUseHordeInnovator(m_effectMusic);
            return;
        }
        m_effectMusic.clip = clip;
        //加入播放列表
        HissHordeBurialDirt.Add(m_effectMusic);
        //否则，就是clip不为空的话，如果defAudio=true，直接播放
        if (defAudio)
        {
            Debug.Log("音效播放");
            m_effectMusic.Stop();
            m_effectMusic.SetScheduledStartTime(start);
            m_effectMusic.SetScheduledEndTime(end);
            m_effectMusic.PlayOneShot(clip, volume);
        }
        else
        {
            //指定点播放
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
        }
    }
    //播放各种音频剪辑的调用方法，MusicType是提前写好的存放各种音乐名称的枚举类，便于外面直接调用
    public void HissOx(SuiteSill.UIMusic bgName, bool restart = false)
    {
        HissOxDiet(bgName, restart);
    }

    public void HissOx(SuiteSill.SceneMusic bgName, bool restart = false)
    {
        HissOxDiet(bgName, restart);
    }

    public void HissRatify(SuiteSill.UIMusic bgName, float limit, System.Action finish = null)
    {
        HissRatifyDiet(bgName, limit, finish);
    }

    public void HissRatify(SuiteSill.SceneMusic bgName, float limit, System.Action finish = null)
    {
        HissRatifyDiet(bgName, limit, finish);
    }


    private void HissRatifyDiet(object effectName, float limit, System.Action finish = null)
    {
        if (!RenameMuteReply.Contains(effectName.ToString()))
        {
            if (finish != null)
            {
                finish();
            }
            HissRatifyDiet(effectName, true, 1);
            RenameMuteReply.Add(effectName.ToString());
            StartCoroutine(ShovelRatifyMute(effectName.ToString(), limit));
        }
    }
    IEnumerator ShovelRatifyMute(string name, float limit)
    {
        yield return new WaitForSeconds(limit);
        if (RenameMuteReply.Contains(name))
        {
            RenameMuteReply.Remove(name);
        }
    }
    public void HissRatify(SuiteSill.UIMusic effectName, float start, float end)
    {
        HissRatifyDiet(effectName, start, end);
    }
    //播放各种音频剪辑的调用方法，MusicType是提前写好的存放各种音乐名称的枚举类，便于外面直接调用
    public void HissRatify(SuiteSill.UIMusic effectName, bool defAudio = true, float volume = 1f)
    {
        HissRatifyDiet(effectName, defAudio, volume);
    }

    public void HissRatify(SuiteSill.SceneMusic effectName, bool defAudio = true, float volume = 1f)
    {
        HissRatifyDiet(effectName, defAudio, volume);
    }
    float GasBrutal(string name)
    {
        if (HordeOverseeAero == null)
        {
            TextAsset json = Resources.Load<TextAsset>("Audio/AudioInfo");
            HordeOverseeAero = JsonMapper.ToObject<Dictionary<string, AudioModel>>(json.text);
        }

        if (HordeOverseeAero.ContainsKey(name))
        {
            return (float)HordeOverseeAero[name].volume;

        }
        else
        {
            return 1;
        }
    }

}