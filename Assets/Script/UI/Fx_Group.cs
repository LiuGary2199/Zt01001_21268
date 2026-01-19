using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fx_Group : MonoBehaviour
{
    public static Fx_Group Instance;
    public GameObject FX_Fever;
    public GameObject FX_Fire;
    public GameObject FX_FireWork;
    public GameObject FX_Pop;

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
