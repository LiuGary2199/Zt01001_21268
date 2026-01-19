using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LottoRewardOnTrigger : MonoBehaviour
{
    public LottoGroup lottoGroup;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        lottoGroup.stopRotate();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
