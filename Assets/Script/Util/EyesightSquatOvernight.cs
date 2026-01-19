using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 事件渗透
/// </summary>
public class EyesightSquatOvernight : MonoBehaviour, ICanvasRaycastFilter
{
    private Image AbsorbLocal;
    public void YewEntailLocal(Image target)
    {
        AbsorbLocal = target;
    }
    public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
    {
        if (AbsorbLocal == null)
        {
            return true;
        }
        return !RectTransformUtility.RectangleContainsScreenPoint(AbsorbLocal.rectTransform, sp, eventCamera);
    }
}