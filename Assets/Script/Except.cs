using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Except : MonoBehaviour
{
[UnityEngine.Serialization.FormerlySerializedAs("dorotate")]    public bool Variance= false;
[UnityEngine.Serialization.FormerlySerializedAs("rotateSpeed")]    public float BelongStout= 1; // 旋转速度
[UnityEngine.Serialization.FormerlySerializedAs("rotateAngle")]    public float BelongRelay= 15f;  // 旋转角度
[UnityEngine.Serialization.FormerlySerializedAs("Boom2")]    public GameObject Leaf2;
[UnityEngine.Serialization.FormerlySerializedAs("Red")]    public GameObject Fly;
[UnityEngine.Serialization.FormerlySerializedAs("zha1")]    public GameObject Bow1;
[UnityEngine.Serialization.FormerlySerializedAs("zha2")]    public GameObject Bow2;
[UnityEngine.Serialization.FormerlySerializedAs("isRotatePositive")]
    public bool WeExceptConclude= true; // 是否正向旋转，初值为 true

    void Update()
    {
        if (Variance == true)
        {
            float rotateDelta = BelongStout * Time.deltaTime;

            // 根据正向或反向旋转转动物体
            if (WeExceptConclude)
            {
                transform.Rotate(0f, 0f, rotateDelta);
                if (EndingMine.SoAlong())
                {
                    Bow2.SetActive(true);
                }
            }
            else
            {
                transform.Rotate(0f, 0f, -rotateDelta);
                if (EndingMine.SoAlong())
                {
                    Bow2.SetActive(false);
                }
            }

            // Debug.Log("localEulerAngles.z =====" + transform.localEulerAngles.z);
            // 如果旋转角度达到了指定值，改变旋转方向
            if (transform.localEulerAngles.z<300  && transform.localEulerAngles.z > BelongRelay && WeExceptConclude == true)
            {
                WeExceptConclude = false;
            }
            else if (transform.localEulerAngles.z > 300 && transform.localEulerAngles.z - 360 < -BelongRelay && WeExceptConclude == false)
            {
                WeExceptConclude = true;
            }


            
        }
    }
}
