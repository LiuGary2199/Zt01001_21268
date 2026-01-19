using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    public bool dorotate = false;
    public float rotateSpeed = 1; // 旋转速度
    public float rotateAngle = 15f;  // 旋转角度
    public GameObject Boom2;
    public GameObject Red;
    public GameObject zha1;
    public GameObject zha2;

    public bool isRotatePositive = true; // 是否正向旋转，初值为 true

    void Update()
    {
        if (dorotate == true)
        {
            float rotateDelta = rotateSpeed * Time.deltaTime;

            // 根据正向或反向旋转转动物体
            if (isRotatePositive)
            {
                transform.Rotate(0f, 0f, rotateDelta);
                if (CommonUtil.IsApple())
                {
                    zha2.SetActive(true);
                }
            }
            else
            {
                transform.Rotate(0f, 0f, -rotateDelta);
                if (CommonUtil.IsApple())
                {
                    zha2.SetActive(false);
                }
            }

            // Debug.Log("localEulerAngles.z =====" + transform.localEulerAngles.z);
            // 如果旋转角度达到了指定值，改变旋转方向
            if (transform.localEulerAngles.z<300  && transform.localEulerAngles.z > rotateAngle && isRotatePositive == true)
            {
                isRotatePositive = false;
            }
            else if (transform.localEulerAngles.z > 300 && transform.localEulerAngles.z - 360 < -rotateAngle && isRotatePositive == false)
            {
                isRotatePositive = true;
            }


            
        }
    }
}
