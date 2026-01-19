// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.UI;
//
// public class DietFactIndus : DietUIMovie
// {
//     public Button SettingButton;
//     public Button LevelCompleteButton;
// #if SOHOShop
//     public Button SOHOShopButton;
//     public Button GoldButton;
//     public Button AmazonButton;
//     public Button PuzzleShopButton;
// #endif
//
//     public Image GoldImage;
//     public Text GoldNumberText;
//     public Image TokenImage;
//     public Text TokenNumberText;
//     public Image AmazonImage;
//     public Text AmazonNumberText;
//
//     public Button AdTestButton;
//     public Button AdjustTestButton;
//
//     public Button AddCashPreConditionButton;
//     public Button AddCashTaskValueButton;
//
//
//     // Start is called before the first frame update
//     void Start()
//     {
//         SettingButton.onClick.AddListener(() =>
//         {
//             UIManger.GetInstance().ShowUIForms("OverseeIndus");
//         });
//
//         LevelCompleteButton.onClick.AddListener(() =>
//         {
//             UIManger.GetInstance().ShowUIForms("WheelStamfordIndus");
//         });
//
// #if SOHOShop
//         SOHOShopButton.onClick.AddListener(() => {
//             SOHOShopManager.instance.ShowRedeemPanel();
//         });
//
//         GoldButton.onClick.AddListener(() => {
//             if (!EndingMine.IsApple())
//             {
//                 SOHOShopManager.instance.ShowGoldAmazonRedeemPanel();
//             }
//         });
//         AmazonButton.onClick.AddListener(() => {
//             if (!EndingMine.IsApple())
//             {
//                 SOHOShopManager.instance.ShowGoldAmazonRedeemPanel();
//             }
//         });
//         PuzzleShopButton.onClick.AddListener(() => {
//             SOHOShopManager.instance.ShowRedeemGiftPanel();
//         });
// #endif
//
//         AdTestButton.onClick.AddListener(() => {
//             UIManger.GetInstance().ShowUIForms("MyTrafficPainIndus");
//         });
//
//         AdjustTestButton.onClick.AddListener(() => {
//             UIManger.GetInstance().ShowUIForms("PhylumPainIndus");
//         });
//
//         // 处理消息
//         AntennaBreastForty.GetInstance().Register(CFeeble.mg_ui_addgold, (messageData) =>
//         {
//             goldAddAnimation(messageData.valueTransform, messageData.valueDouble);
//         });
//         AntennaBreastForty.GetInstance().Register(CFeeble.mg_ui_addtoken, (messageData) =>
//         {
//             tokenAddAnimation(messageData.valueTransform, messageData.valueDouble);
//         });
//         AntennaBreastForty.GetInstance().Register(CFeeble.mg_ui_addamazon, (messageData) =>
//         {
//             amazonAddAnimation(messageData.valueTransform, messageData.valueDouble);
//         });
//
//         AddCashPreConditionButton.onClick.AddListener(() => {
//             SOHOShopManager.instance.AddCashoutPreCondition("condition1", 1);
//         });
//
//         AddCashTaskValueButton.onClick.AddListener(() => {
//             SOHOShopManager.instance.AddTaskValue("customTask1", 1);
//         });
//
//     }
//
//     public override void Display()
//     {
//         base.Display();
//
//         GoldNumberText.text = AgencyMine.DoubleToStr(FactYarnTraffic.GetInstance().getGold());
//         TokenNumberText.text = AgencyMine.DoubleToStr(FactYarnTraffic.GetInstance().getToken());
//         AmazonNumberText.text = AgencyMine.DoubleToStr(FactYarnTraffic.GetInstance().getAmazon());
//     }
//
//     public void goldAddAnimation(Transform startTransform, double num)
//     {
//         Transform endTransform = UIManger.GetInstance().MainCanvas.GetComponent<RectTransform>().Find("Normal/DietFactIndus/TopBar/GoldBar/GoldImage");
//         addAnimation(startTransform, endTransform, GoldImage.gameObject, GoldNumberText, FactYarnTraffic.GetInstance().getGold(), num);
//     }
//     public void tokenAddAnimation(Transform startTransform, double num)
//     {
//         Transform endTransform = UIManger.GetInstance().MainCanvas.GetComponent<RectTransform>().Find("Normal/DietFactIndus/TopBar/TokenBar/TokenImage");
//         addAnimation(startTransform, endTransform, TokenImage.gameObject, TokenNumberText, FactYarnTraffic.GetInstance().getToken(), num);
//     }
//     public void amazonAddAnimation(Transform startTransform, double num)
//     {
//         Transform endTransform = UIManger.GetInstance().MainCanvas.GetComponent<RectTransform>().Find("Normal/DietFactIndus/TopBar/AmazonBar/AmazonImage");
//         addAnimation(startTransform, endTransform, AmazonImage.gameObject, AmazonNumberText, FactYarnTraffic.GetInstance().getAmazon(), num);
//     }
//     private void addAnimation(Transform startTransform, Transform endTransform, GameObject icon, Text text, double textValue, double num)
//     {
//         if (startTransform != null)
//         {
//             GoldsmithTyrannical.GoldMoveBest(icon, Mathf.Max((int)num, 1), startTransform, endTransform, () =>
//             {
//                 GoldsmithTyrannical.ChangeNumber(double.Parse(text.text), textValue, 0.1f, text, () =>
//                 {
//                     text.text = AgencyMine.DoubleToStr(textValue);
//                 });
//             });
//         }
//         else
//         {
//             GoldsmithTyrannical.ChangeNumber(double.Parse(text.text), textValue, 0.1f, text, () => {
//                 text.text = AgencyMine.DoubleToStr(textValue);
//             });
//         }
//     }
// }
