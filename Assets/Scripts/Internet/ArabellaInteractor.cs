using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

using Newtonsoft;
using Newtonsoft.Json;
public struct AIResponse {
    public UnityWebRequest.Result response;
    public ArabellaAnswerFormat result;
}
public struct ArabellaAnswerFormat {
    public string session_id;
    public string query;
    public string search_query;
    public string answer;
    public int documents_indexed;
    public int relationships;

    public override string ToString()
    {
        return answer;
    }
}

public struct ArabellaGraphFormat
{
    public string session_id;
    public string[] nodes;
    public string[][] edges;
    public int node_count;
}
public class ArabellaInteractor : Singleton<ArabellaInteractor>
{
    public TextAsset urlAsset;
    private static string sessionId;
    public static bool newSession = true;
    private void Awake()
    {
        InitSingleton();
    }

    public string NewLineToString(string s) {
        string output = s.Replace("\n", "\\n");
        return output;
    }
    public string StringToNewLine(string s)
    {
        string output = s.Replace("\\n", "\n");
        return output;
    }
    public static void SendPrompt(string prompt, Action<AIResponse> callback) {
        if (newSession)
        {
            instance.StartCoroutine(instance._SendPromptNS(prompt, callback));
        }
        else
        {
            instance.StartCoroutine(instance._SendPrompt(prompt, callback));
        }
    }

    private IEnumerator _SendPrompt(string prompt, Action<AIResponse> callback)
    {
        string url = urlAsset.text;
        string data = $"{{ \"session_id\": \"{sessionId}\",\"query\": \"{NewLineToString(prompt)}\", \"new_session\": 0}}";
        UnityWebRequest request = new UnityWebRequest(url+"/query","POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(data);
        request.uploadHandler = (UploadHandler)new UploadHandlerRaw(bodyRaw);
        request.SetRequestHeader("Content-Type", "application/json");
        request.downloadHandler = new DownloadHandlerBuffer();
        yield return request.SendWebRequest();
        AIResponse response;
        response.response = request.result;
        response.result = JsonConvert.DeserializeObject<ArabellaAnswerFormat>( request.downloadHandler.text);
        callback.Invoke(response);
        RefreshGraphData();
    }




    private IEnumerator _SendPromptNS(string prompt, Action<AIResponse> callback)
    {
        string url = urlAsset.text;
 
        string data = $"{{ \"session_id\": \"\",\"query\": \"{NewLineToString(prompt)}\", \"new_session\": 1}}";
        UnityWebRequest request = new UnityWebRequest(url + "/query", "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(data);
        request.uploadHandler = (UploadHandler)new UploadHandlerRaw(bodyRaw);
        request.SetRequestHeader("Content-Type", "application/json");
        request.downloadHandler = new DownloadHandlerBuffer();
        yield return request.SendWebRequest();
        AIResponse response;
        response.response = request.result;
        response.result = JsonConvert.DeserializeObject<ArabellaAnswerFormat>(request.downloadHandler.text);
        callback.Invoke(response);
        sessionId = response.result.session_id;
        newSession = false;
        RefreshGraphData();
    }

    public static void RefreshGraphData() {
        instance.StartCoroutine(instance._GetGraphData());
    }

    private IEnumerator _GetGraphData() {
        string url = urlAsset.text;
        string data = $"{{ \"session_id\": \"{sessionId}\"}}";
        UnityWebRequest request = new UnityWebRequest(url + "/graph", "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(data);
        request.uploadHandler = (UploadHandler)new UploadHandlerRaw(bodyRaw);
        request.SetRequestHeader("Content-Type", "application/json");
        request.downloadHandler = new DownloadHandlerBuffer();
        yield return request.SendWebRequest();
        ArabellaGraphFormat response;

        print(request.downloadHandler.text);

        response = JsonConvert.DeserializeObject<ArabellaGraphFormat>(request.downloadHandler.text);
        GraphManager.instance.UpdateData(response);
    }
}
