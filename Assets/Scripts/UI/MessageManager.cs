using JimmysUnityUtilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;



public class MessageManager : Singleton<MessageManager>
{

    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private Button submit;


    [SerializeField] private MessageObject messageObject;
    [SerializeField] private Transform content;
    [SerializeField] private ScrollRect vp;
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


    public static void RecieveMessage(string s) {
        Instantiate(instance.messageObject, instance.content).init(false, "Arabella", s);
        localTurn = true;
        StatusManager.ResetStatus();
        instance.vp.ScrollToBottom(); 
    }

    public static void SendMessage() {
        if (!localTurn || instance.inputField.text == "") {
            return;
        }
        Instantiate(instance.messageObject,instance.content).init(true,"You",instance.inputField.text);
        instance.inputField.text = string.Empty;
        localTurn = false;

    }

    public static void FailedToSendMessage() { 
        localTurn = true;
    }
}
