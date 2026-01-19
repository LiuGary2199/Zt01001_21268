using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Random = UnityEngine.Random;

public class LottoGroup : MonoBehaviour
{
    /// <summary>
    /// 摇臂最大速度
    /// </summary>
    float speed_max;

    /// <summary>
    /// 摇臂正反旋转交换间隔
    /// </summary>
    float switch_time;

    /// <summary>
    /// 力场施力大小
    /// </summary>
    public float force = -100;

    /// <summary>
    /// 摇臂
    /// </summary>
    public GameObject rotateParent;

    /// <summary>
    /// 摇臂力场
    /// </summary>
    public List<AreaEffector2D> areaEffectorList;

    /// <summary>
    /// 奖励List
    /// </summary>
    public List<GameObject> RewardList;

    /// <summary>
    /// 旋转方向
    /// </summary>
    int direction;

    /// <summary>
    /// 开始转动开关
    /// </summary>
    bool startPlayRotate = false;

    /// <summary>
    /// 旋转速度
    /// </summary>
    float speed;

    /// <summary>
    /// 奖励球
    /// </summary>
    LottoObjData rewardObj;

    /// <summary>
    /// 上拉杆
    /// </summary>
    public GameObject UpButton;

    /// <summary>
    /// 下拉杆
    /// </summary>
    public GameObject DownButton;

    /// <summary>
    /// 灯带
    /// </summary>
    public GameObject RoyalReply;

    public Sprite small_gold_icon;
    public Sprite big_gold_icon;
    public Sprite small_cash_icon;
    public Sprite big_cash_icon;
    public Sprite small_amazon_icon;
    public Sprite big_amazon_icon;

    private List<LottoDataItem> lottoDataList;

    public GameObject baseLottoObj;
    public GameObject rewardGroup;
    public GameObject Exit;
    public GameObject wall;
    private bool musicFlag;

    private void OnEnable()
    {
        Invoke(nameof(InitRigidbody), 0.3f);
    }
    private void OnDisable()
    {

    }
    public void Init()
    {

        musicFlag = false;
        animationOnBegin();
        refreshRewardBall();
        UpButton.SetActive(true);
        DownButton.SetActive(false);
        direction = 0;
        speed_max = 200;
        switch_time = 2;
        switchRotate();
        startPlayRotate = true;
    }

    void InitRigidbody()
    {
        wall.GetComponent<EdgeCollider2D>().enabled = true;
        foreach (GameObject obj in RewardList)
        {
            //obj.GetComponent<CircleCollider2D>().enabled = true;
            obj.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            obj.GetComponent<Rigidbody2D>().simulated = true;
        }
        Exit.SetActive(true);
    }
    public void OnHide()
    {
        foreach (GameObject obj in RewardList)
        {
            obj.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
            obj.GetComponent<Rigidbody2D>().simulated = false;
            //obj.GetComponent<CircleCollider2D>().enabled = false;
            //obj.GetComponent<CircleCollider2D>().isTrigger = true;
        }
        foreach (AreaEffector2D area in areaEffectorList)
        {
            area.forceMagnitude = 0;
        }
        Exit.SetActive(false);
        wall.GetComponent<EdgeCollider2D>().enabled = false;
    }

    /// <summary>
    /// 切换方向
    /// </summary>
    void switchRotate(bool isStartLotto = false)
    {
        foreach (GameObject rewardItem in RewardList)
        {
            rewardItem.GetComponent<Rigidbody2D>().mass = 3f;
        }

        direction = direction >= 0 ? -1 : 1;
        if (speed == 0 && !isStartLotto)
        {
            foreach (AreaEffector2D area in areaEffectorList)
            {
                DOTween.To(() => area.forceMagnitude, x => area.forceMagnitude = x, force * direction, 1)
                    .OnComplete(() => { });
            }

            DOTween.To(() => speed, x => speed = x, direction * speed_max, 2).OnComplete(() =>
            {
                if (gameObject.activeInHierarchy)
                {
                    StartCoroutine(nameof(switchWaitTime));
                }
            });
        }
        else
        {
            foreach (AreaEffector2D area in areaEffectorList)
            {
                DOTween.To(() => area.forceMagnitude, x => area.forceMagnitude = x, 0, isStartLotto ? 0.3f : 1.5f)
                    .OnComplete(() =>
                    {
                        if (isStartLotto)
                        {
                            StartMusic();
                        }
                    });
            }

            DOTween.To(() => speed, x => speed = x, 0, isStartLotto ? 0.5f : 2).OnComplete(() =>
            {
                foreach (AreaEffector2D area in areaEffectorList)
                {
                    DOTween.To(() => area.forceMagnitude, x => area.forceMagnitude = x, force * direction, 1.5f)
                        .OnComplete(() => { });
                }

                DOTween.To(() => speed, x => speed = x, direction * speed_max, 2).OnComplete(() =>
                {
                    if (gameObject.activeInHierarchy)
                    {
                        StartCoroutine(nameof(switchWaitTime));
                    }
                });
            });
        }
    }

    /// <summary>
    /// 开始抽奖
    /// </summary>
    public void startLotto()
    {
        animationOnRotate();
        UpButton.SetActive(false);
        DownButton.SetActive(true);
        direction = 0;
        speed_max = 400;
        switch_time = 10000;
        StopCoroutine(nameof(switchWaitTime));
        switchRotate(true);
        dropReward();
    }

    public void stopRotate()
    {
        StopCoroutine(nameof(switchWaitTime));
        animationOnReward();
        DOTween.To(() => speed, x => speed = x, 0, 2).OnComplete(() =>
        {
            UpButton.SetActive(true);
            DownButton.SetActive(false);
            // getReward();
        });
        foreach (AreaEffector2D area in areaEffectorList)
        {
            DOTween.To(() => area.forceMagnitude, x => area.forceMagnitude = x, 0, 1.5f).OnComplete(() => { });
        }
    }

    /// <summary>
    /// 延时掉球
    /// </summary>
    /// <param name="rewardItem"></param>
    /// <returns></returns>
    IEnumerator dropRewardWaitTime(GameObject rewardItem)
    {
        yield return new WaitForSeconds(4f);
        rewardItem.gameObject.layer = 6;
    }

    /// <summary>
    /// 切换转向延时
    /// </summary>
    /// <returns></returns>
    IEnumerator switchWaitTime()
    {
        yield return new WaitForSeconds(switch_time);
        switchRotate();
    }

    // Start is called before the first frame update


    void Update()
    {
        if (startPlayRotate)
        {
            rotateParent.transform.eulerAngles += new Vector3(0, 0, speed * Time.deltaTime);
        }


        if (Input.GetKeyDown(KeyCode.S))
        {
            startLotto();
        }
    }


    /*********************************需要后续开发******************************************/
    /// <summary>
    /// 机器初始动画效果
    /// </summary>
    void animationOnBegin()
    {
    }

    /// <summary>
    /// 机器旋转动画效果
    /// </summary>
    void animationOnRotate()
    {
        RoyalReply.GetComponent<RoyalReply>().OnRotate();
    }

    /// <summary>
    /// 机器中奖动画效果
    /// </summary>
    void animationOnReward()
    {
        RoyalReply.GetComponent<RoyalReply>().UseStint();
        RoyalReply.GetComponent<RoyalReply>().RoyalReply_3.SetActive(false);
    }


    /// <summary>
    /// 刷新小球奖励
    /// </summary>
    void refreshRewardBall()
    {
        lottoDataList = LagFlowDon.instance.FactYarn.lotto_data_list;
        for (int i = 0; i < lottoDataList.Count; i++)
        {
            GameObject lottoObj = RewardList[i].gameObject;
            LottoDataItem objItem = lottoDataList[i];
            LottoObjData objData = new LottoObjData();
            objData.RewardNum = objItem.reward_num;
            objData.LottoObjType = (LottoObjType)Enum.Parse(typeof(LottoObjType), objItem.type);
            lottoObj.GetComponent<BaseLottoBallController>().ShowReward(objData);
        }
    }

    /// <summary>
    /// 计算哪颗球中奖
    /// </summary>
    void dropReward()
    {
        rewardObj = GameUtil.GetLottoObjData();
        print("idnex :" + rewardObj.ObjIndex);
        int index = rewardObj.ObjIndex;
        StartCoroutine(dropRewardWaitTime(RewardList[index]));
    }

    /// <summary>
    /// 旋转结束发奖
    /// </summary>
    public void GetReward()
    {
        StintIndus.Instance.LaneStintGoods(rewardObj);
    }

    public void StartMusic()
    {
        musicFlag = true;
        StartCoroutine(nameof(PlayLottoMusic));
    }

    public void StopMusic()
    {
        musicFlag = false;
        StopCoroutine(nameof(PlayLottoMusic));
    }


    IEnumerator PlayLottoMusic()
    {
        while (musicFlag)
        {
            SuiteDon.UseCustomer().HissRatify(SuiteSill.UIMusic.sound_lotto_rotate, 0.3f);
            yield return new WaitForSeconds(0.1f);
        }
    }
}