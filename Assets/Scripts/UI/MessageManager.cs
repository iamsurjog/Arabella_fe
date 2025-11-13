using JimmysUnityUtilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using System.Collections.Generic;

public class MessageManager : Singleton<MessageManager>
{

    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private Button submit;


    [SerializeField] private MessageObject messageObject;
    [SerializeField] private Transform content;
    [SerializeField] private ScrollRect vp;

    private static List<MessageObject> messages = new List<MessageObject>();
    public static bool localTurn;
    private void Awake()
    {
        InitSingleton();
        localTurn = true;
    }
    private void Start()
    {
        submit.onClick.AddListener(SendMessage);
    }

    public static void clear() { 
        var v = messages.ToArray();
        foreach(var c in v) { 
            messages.Remove(c);
            Destroy(c.gameObject);
        }
    }
    public static void RecieveMessage(string s) {
        messages.Add(Instantiate(instance.messageObject, instance.content).init(false, "Arabella", s));
        localTurn = true;
        StatusManager.ResetStatus();
        instance.vp.ScrollToBottom(); 
    }

    public static void SendMessage() {
        if (!localTurn || instance.inputField.text == "") {
            return;
        }
        messages.Add(Instantiate(instance.messageObject,instance.content).init(true,"You",instance.inputField.text));
        instance.inputField.text = string.Empty;
        localTurn = false;

    }

    public static void FailedToSendMessage(MessageObject obj) { 
        messages.Remove(obj);
        localTurn = true;
    }
}
