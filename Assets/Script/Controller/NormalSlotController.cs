// Project: Plinko
// FileName: NormalSlotController.cs
// Author: AX
// CreateDate: 20230515
// CreateTime: 16:03
// Description:

using UnityEngine;
using System;
using UnityEngine.UI;


public class NormalSlotController : MonoBehaviour
{
    public GameObject InitGroup;

    private GameObject templateMultiObject;
    private float itemWidth = 130f; // 两个item的position.x之差

    void Start()
    {
        templateMultiObject = InitGroup.transform.Find("SlotCard_1").gameObject;
        float x = itemWidth * 3;
        int multiCount = NetInfoMgr.instance.InitData.slot_group.Count;
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < multiCount; j++)
            {
                GameObject fangkuai = Instantiate(templateMultiObject, InitGroup.transform);
                fangkuai.transform.localPosition = new Vector3(x + itemWidth * multiCount * i + itemWidth * j,
                    templateMultiObject.transform.localPosition.y, 0);
                fangkuai.transform.Find("Text").GetComponent<Text>().text =
                    "×" + NetInfoMgr.instance.InitData.slot_group[j].multi;
            }
        }
    }

    public void InitMulti()
    {
        InitGroup.GetComponent<RectTransform>().localPosition = new Vector3(0, 6.6f, 0);
    }

    public void TakeSlot(int index, Action<int> finish)
    {
        MusicMgr.GetInstance().PlayEffect(MusicType.UIMusic.sound_bigwin1_wheel);
        AnimationController.HorizontalScroll(InitGroup,
            -(itemWidth * 2 + itemWidth * NetInfoMgr.instance.InitData.slot_group.Count * 3 + itemWidth * (index + 1)),
            () => { finish?.Invoke(NetInfoMgr.instance.InitData.slot_group[index].multi); });
    }

}