using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OasisTraffic : LobeFoodstuff<OasisTraffic>
{
    public string Flow;

    public void LaneOasis(string info)
    {
        Flow = info;
        UITraffic.UseCustomer().LaneUIMovie("Oasis");
    }
}
