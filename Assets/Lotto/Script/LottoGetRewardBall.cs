// Project: Plinko
// FileName: LottoGetRewardBall.cs
// Author: AX
// CreateDate: 20230523
// CreateTime: 15:46
// Description:

using UnityEngine;

public class LottoGetRewardBall : MonoBehaviour
{

    public LottoGroup lottoGroup;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        StopMusic();
        Invoke(nameof(DownMusic), 0.15f);
        Invoke(nameof(GetReward), 3f);
    }
    private void DownMusic()
    {
        MusicMgr.GetInstance().PlayEffect(MusicType.UIMusic.sound_lotto_reward);
    }
    private void StopMusic()
    {
        lottoGroup.StopMusic();
    }
    private void GetReward()
    {
        lottoGroup.GetReward();
        lottoGroup.LightGroup.GetComponent<LightGroup>().FX_Fire.SetActive(false);
    }

}