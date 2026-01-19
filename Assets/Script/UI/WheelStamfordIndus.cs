// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.UI;
//
// public class WheelStamfordIndus : DietUIMovie
// {
//     [Header("按钮")]
//     public Button ADButton;
//     public Button NextLevelButton;
//     public GameObject ADText;
//     [Header("转盘组")]
//     public SellReply SlotBG;
//
//     public GameObject RewardCashImage;
//     public GameObject RewardGoldImage;
//     public Text RewardText;
//
//     private double rewardValue;
//     private bool hasClickedAdBtn;
//
//     // Start is called before the first frame update
//     void Start()
//     {
//         ADButton.onClick.AddListener(() => {
//             if (isNewUser())
//             {
//                 playSlot();
//             }
//             else
//             {
//                 ADTraffic.Instance.playRewardVideo((success) =>
//                 {
//                     if (success)
//                     {
//                         playSlot();
//                     }
//                 }, "101");
//             }
//         });
//
//         NextLevelButton.onClick.AddListener(() =>
//         {
//             NextLevelButton.enabled = false;
//             if (EndingMine.IsApple())
//             {
//                 // FactYarnTraffic.GetInstance().addGold(rewardValue, transform);
//             }
//             else
//             {
//                 // FactYarnTraffic.GetInstance().addToken(rewardValue, transform);
//             }
//             CloseUIForm(GetType().Name);
//             if (!hasClickedAdBtn)
//             {
//                 ADTraffic.Instance.NoThanksAddCount();
//             }
//         });
//
//     }
//
//     public override void Display()
//     {
//         base.Display();
//
//         if (isNewUser())
//         {
//             ADText.SetActive(false);
//             NextLevelButton.gameObject.SetActive(false);
//         }
//         else
//         {
//             ADText.SetActive(true);
//             NextLevelButton.gameObject.SetActive(true);
//         }
//         NextLevelButton.enabled = true;
//
//         ADButton.gameObject.SetActive(true);
//         hasClickedAdBtn = false;
//
//         // 根据实际项目计算奖励
//         //rewardValue = EndingMine.IsApple() ? LagFlowDon.instance.InitData.box_gold_price * GameUtil.GetGoldMulti() : LagFlowDon.instance.InitData.passlevel_cash_price * GameUtil.GetCashMulti();
//         rewardValue = 1 * GameUtil.GetCashMulti();
//         RewardCashImage.SetActive(!EndingMine.IsApple());
//         RewardGoldImage.SetActive(EndingMine.IsApple());
//         RewardText.text = "+" + AgencyMine.DoubleToStr(rewardValue);
//
//         SlotBG.initMulti();
//     }
//
//     private bool isNewUser()
//     {
//         return !PlayerPrefs.HasKey(CFeeble.sv_FirstSlot + "Bool") || CardYarnTraffic.GetBool(CFeeble.sv_FirstSlot);
//     }
//     // 计算本次slot应该获得的奖励
//     private int getSlotMultiIndex()
//     {
//         // 新用户，第一次固定翻5倍
//         if (isNewUser())
//         {
//             int index = 0;
//             foreach (SlotItem wg in LagFlowDon.instance.InitData.slot_group)
//             {
//                 if (wg.multi == 5)
//                 {
//                     return index;
//                 }
//                 index++;
//             }
//         }
//         else
//         {
//             int sumWeight = 0;
//             foreach (SlotItem wg in LagFlowDon.instance.InitData.slot_group)
//             {
//                 sumWeight += wg.weight;
//             }
//             int r = Random.Range(0, sumWeight);
//             int nowWeight = 0;
//             int index = 0;
//             foreach (SlotItem wg in LagFlowDon.instance.InitData.slot_group)
//             {
//                 nowWeight += wg.weight;
//                 if (nowWeight > r)
//                 {
//                     return index;
//                 }
//                 index++;
//             }
//
//         }
//         return 0;
//     }
//
//
//     private void playSlot()
//     {
//         NextLevelButton.gameObject.SetActive(false);
//         ADButton.gameObject.SetActive(false);
//         int index = getSlotMultiIndex();
//         SlotBG.slot(index, (multi) => {
//             // slot结束后的回调
//             
//             GoldsmithTyrannical.ChangeNumber(rewardValue, rewardValue * multi, 0, RewardText, "+", () =>
//             {
//                 rewardValue = rewardValue * multi;
//                 RewardText.text = "+" + AgencyMine.DoubleToStr(rewardValue);
//                 hasClickedAdBtn = true;
//                 NextLevelButton.gameObject.SetActive(true);
//             });
//         });
//
//         CardYarnTraffic.SetBool(CFeeble.sv_FirstSlot, false);
//     }
// }
