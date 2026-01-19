using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using Spine.Unity;

public class Interrelationship : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<SkeletonGraphic>().AnimationState.Complete += GoldsmithStamford;
    }
    public void GoldsmithStamford(Spine.TrackEntry trackEntry)
    {
        Destroy(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
