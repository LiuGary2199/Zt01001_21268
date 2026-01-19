using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System;
public class ComeSquatHunger : LobeFoodstuff<ComeSquatHunger>
{
    public string Flutter= "1.2";
    public string FactSome= LagFlowDon.instance.FactSome;
    //channel
#if UNITY_IOS
    private string Diagram= "AppStore";
#elif UNITY_ANDROID
    private string Channel = "GooglePlay";
#else
    private string Channel = "GooglePlay";
#endif


    private void OnApplicationPause(bool pause)
    {
        ComeSquatHunger.UseCustomer().SpewFactHardwood();
    }

    public Text Bind;

    protected override void Awake()
    {
        base.Awake();

        Flutter = Application.version;
        StartCoroutine(nameof(PrayAntenna));
    }
    IEnumerator PrayAntenna()
    {
        while (true)
        {
            yield return new WaitForSeconds(120f);
            ComeSquatHunger.UseCustomer().SpewFactHardwood();
        }
    }
    private void Start()
    {
        if (CardYarnTraffic.UseBow("event_day") != DateTime.Now.Day && CardYarnTraffic.UseMakeup("user_servers_id").Length != 0)
        {
            CardYarnTraffic.YewBow("event_day", DateTime.Now.Day);
        }
    }
    public void UrgeSoParaSquat(string event_id)
    {
        UrgeSquat(event_id);
    }
    public void SpewFactHardwood(List<string> valueList = null)
    {
        if (CardYarnTraffic.UseBoomer(CFeeble.By_CompetencePreySpit) == 0)
        {
            CardYarnTraffic.YewBoomer(CFeeble.By_CompetencePreySpit, CardYarnTraffic.UseBoomer(CFeeble.By_PreySpit));
        }
        if (CardYarnTraffic.UseBoomer(CFeeble.By_CompetenceFolk) == 0)
        {
            CardYarnTraffic.YewBoomer(CFeeble.By_CompetenceFolk, CardYarnTraffic.UseBoomer(CFeeble.By_Folk));
        }
        if (valueList == null)
        {
            valueList = new List<string>() {
                FactYarnTraffic.UseCustomer().UsePrey().ToString(),
                FactYarnTraffic.UseCustomer().UseFolk().ToString(),
                FactYarnTraffic.UseCustomer().UseCompetencePreySpit().ToString(),
                FactYarnTraffic.UseCustomer().UseCompetenceFolk().ToString(),
                FactYarnTraffic.UseCustomer().UseCompetenceColony().ToString(),
                CardYarnTraffic.UseBow(CFeeble.By_CompetenceWall).ToString(),

            };
        }

        if (CardYarnTraffic.UseMakeup(CFeeble.By_BrawlKernelHe) == null)
        {
            return;
        }
        WWWForm wwwForm = new WWWForm();
        wwwForm.AddField("gameCode", FactSome);
        wwwForm.AddField("userId", CardYarnTraffic.UseMakeup(CFeeble.By_BrawlKernelHe));

        wwwForm.AddField("gameVersion", Flutter);

        wwwForm.AddField("channel", Diagram);

        for (int i = 0; i < valueList.Count; i++)
        {
            wwwForm.AddField("resource" + (i + 1), valueList[i]);
        }



        StartCoroutine(UrgeCome(LagFlowDon.instance.DietHay + "/api/client/game_progress", wwwForm,
        (error) =>
        {
            Debug.Log(error);
        },
        (message) =>
        {
            Debug.Log(message);
        }));
    }
    public void UrgeSquat(string event_id, string p1 = null, string p2 = null, string p3 = null)
    {
        if (Bind != null)
        {
            if (int.Parse(event_id) < 9100 && int.Parse(event_id) >= 9000)
            {
                if (p1 == null)
                {
                    p1 = "";
                }
                Bind.text += "\n" + DateTime.Now.ToString() + "id:" + event_id + "  p1:" + p1;
            }
        }
        if (CardYarnTraffic.UseMakeup(CFeeble.By_BrawlKernelHe) == null)
        {
            LagFlowDon.instance.Knead();
            return;
        }
        WWWForm wwwForm = new WWWForm();
        wwwForm.AddField("gameCode", FactSome);
        wwwForm.AddField("userId", CardYarnTraffic.UseMakeup(CFeeble.By_BrawlKernelHe));
        //Debug.Log("userId:" + CardYarnTraffic.GetString(CFeeble.sv_LocalServerId));
        wwwForm.AddField("version", Flutter);
        //Debug.Log("version:" + version);
        wwwForm.AddField("channel", Diagram);
        //Debug.Log("channel:" + channal);
        wwwForm.AddField("operateId", event_id);
        Debug.Log("operateId:" + event_id);


        if (p1 != null)
        {
            wwwForm.AddField("params1", p1);
        }
        if (p2 != null)
        {
            wwwForm.AddField("params2", p2);
        }
        if (p3 != null)
        {
            wwwForm.AddField("params3", p3);
        }
        StartCoroutine(UrgeCome(LagFlowDon.instance.DietHay + "/api/client/log", wwwForm,
        (error) =>
        {
            Debug.Log(error);
        },
        (message) =>
        {
            Debug.Log(message);
        }));
    }
    IEnumerator UrgeCome(string _url, WWWForm wwwForm, Action<string> fail, Action<string> success)
    {
        //Debug.Log(SerializeDictionaryToJsonString(dic));
        using UnityWebRequest request = UnityWebRequest.Post(_url, wwwForm);
        yield return request.SendWebRequest();
        if (request.isNetworkError || request.isNetworkError)
        {
            fail(request.error);
            DewLivable();
            request.Dispose();
        }
        else
        {
            success(request.downloadHandler.text);
            DewLivable();
            request.Dispose();
        }
    }
    private void DewLivable()
    {
        StopCoroutine(nameof(UrgeCome));
    }


}