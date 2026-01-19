/**
 * 
 * 音乐类型管理的枚举列表
 * 
 * **/

//所有音乐名称的枚举列表

public class SuiteSill
{
    //ui使用的音乐音效
    public enum UIMusic
    {
        None,
        sound_fever_bgm,
        sound_smallgame_enter,
        sound_scratch_reward,
        sound_lotto_reward,
        sound_lotto_rotate,
        sound_bigwin1_open,
        sound_bigwin1_wheel,
        sound_bigwin2_open,
        sound_bgm,
        sound_getreward,
        Sound_OneArmBandit,
        Sound_PopShow,
        Sound_UIButton
    }

    //场景中的音效，包括场景中所有音效，包括背景音效
    public enum SceneMusic
    {
        None,
        sound_drop_ball,
        sound_column_normal,
        sound_column_bomb,
        sound_column_division,
        sound_enter_box,
        sound_enter_allbox,
        sound_slotwheel_rotate,
        sound_slotwheel_stop,
        sound_slot_reward,
        sound_slot_777,
        sound_slot_setcolumn
    }

}

