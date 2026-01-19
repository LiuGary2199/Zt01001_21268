using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using Spine.Unity;

public class Animationcomplete : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<SkeletonGraphic>().AnimationState.Complete += AnimationComplete;
    }
    public void AnimationComplete(Spine.TrackEntry trackEntry)
    {
        Destroy(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
