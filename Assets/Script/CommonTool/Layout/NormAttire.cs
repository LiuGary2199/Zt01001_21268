using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public enum TargetType
{
    Scene,
    UGUI
}
public enum LayoutType
{
    Sprite_First_Weight,
    Sprite_First_Height,
    Screen_First_Weight,
    Screen_First_Height,
    Bottom,
    Top,
    Left,
    Right
}
public enum RunTime
{
    Awake,
    Start,
    None
}
public class NormAttire : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("Target_Type")]    public TargetType Entail_Sill;
[UnityEngine.Serialization.FormerlySerializedAs("Layout_Type")]    public LayoutType Attire_Sill;
[UnityEngine.Serialization.FormerlySerializedAs("Run_Time")]    public RunTime Kit_Race;
[UnityEngine.Serialization.FormerlySerializedAs("Layout_Number")]    public float Attire_Agency;
    private void Awake()
    {
        if (Kit_Race == RunTime.Awake)
        {
            GrowthTimely();
        }
    }
    private void Start()
    {
        if (Kit_Race == RunTime.Start)
        {
            GrowthTimely();
        }
    }

    public void GrowthTimely()
    {
        if (Attire_Sill == LayoutType.Sprite_First_Weight)
        {
            if (Entail_Sill == TargetType.UGUI)
            {

                float scale = Screen.width / Attire_Agency;
                //GetComponent<RectTransform>().sizeDelta = new Vector2(Screen.width, Screen.width / w * h);
                transform.localScale = new Vector3(scale, scale, scale);
            }
        }
        if (Attire_Sill == LayoutType.Screen_First_Weight)
        {
            if (Entail_Sill == TargetType.Scene)
            {
                float scale = UseSeawayYarn.UseCustomer().GasGannetRecur() / Attire_Agency;
                transform.localScale = transform.localScale * scale;
            }
        }
        
        if (Attire_Sill == LayoutType.Bottom)
        {
            if (Entail_Sill == TargetType.Scene)
            {
                float screen_bottom_y = UseSeawayYarn.UseCustomer().GasGannetTannin() / -2;
                screen_bottom_y += (Attire_Agency + (UseSeawayYarn.UseCustomer().GasGenderMain(gameObject).y / 2f));
                transform.position = new Vector3(transform.position.x, screen_bottom_y, transform.position.y);
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
