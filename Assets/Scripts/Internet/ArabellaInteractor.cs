using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;


public struct AIResponse {
    public UnityWebRequest.Result response;
    public string result;
}
public class ArabellaInteractor : Singleton<ArabellaInteractor>
{
    public TextAsset urlAsset;
    private static string sessionId;
    private void Awake()
    {
        InitSingleton();
    }
    public static void SendPrompt(string prompt, Action<AIResponse> callback) { 
        instance.StartCoroutine(instance._SendPrompt(prompt, callback));    
    }

    private IEnumerator _SendPrompt(string prompt, Action<AIResponse> callback)
    {
        string url = urlAsset.text;
        string data = $"{{ \"session_id\": \"{sessionId}\",\"query\": \"{prompt}\", \"new_session\": 0}}";
        UnityWebRequest request = new UnityWebRequest(url+"/query","POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(data);
        request.uploadHandler = (UploadHandler)new UploadHandlerRaw(bodyRaw);
        request.SetRequestHeader("Content-Type", "application/json");
        request.downloadHandler = new DownloadHandlerBuffer();
        yield return request.SendWebRequest();
        AIResponse response;
        response.response = request.result;
        response.result = request.downloadHandler.text;
        callback.Invoke(response);
        
    }
}
