using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fx_Reply : MonoBehaviour
{
    public static Fx_Reply Instance;
[UnityEngine.Serialization.FormerlySerializedAs("FX_Fever")]    public GameObject FX_Befit;
[UnityEngine.Serialization.FormerlySerializedAs("FX_Fire")]    public GameObject FX_Barb;
[UnityEngine.Serialization.FormerlySerializedAs("FX_FireWork")]    public GameObject FX_BarbScat;
[UnityEngine.Serialization.FormerlySerializedAs("FX_Pop")]    public GameObject FX_Tow;

    private void Awake()
    {
        Instance = this;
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
