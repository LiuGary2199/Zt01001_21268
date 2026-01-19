// Project: Plinko
// FileName: RulerTyrannical.cs
// Author: AX
// CreateDate: 20230427
// CreateTime: 16:27
// Description:

using UnityEngine;

public class RulerTyrannical : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D ballObj)
    {
        Destroy(ballObj.gameObject);
    }
}