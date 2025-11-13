using UnityEngine;
using TMPro;
using System.Linq;
using LogicUI.FancyTextRendering;
using UnityEngine.UI;
public class MessageObject : MonoBehaviour
{
    public bool local;
    public string usernameText;
    public string bodyText = "This is a test";
    public Image border;
    public TMP_Text username;
    public MarkdownRenderer body;
    private int tryAttempt = 0;
    public Color localColor;
    public SetPreferredSizeBasedOnContent sizeFitter;
    public bool acked = true;
    public MessageObject init(bool local, string usernameText, string bodyText) {
        this.local = local;
        this.usernameText = usernameText;
        this.bodyText = bodyText;
        sizeFitter.UpdateSizeBasedOnContent();
        body.Source = bodyText;
        username.text = usernameText;

        if (local) {
            username.alignment = TextAlignmentOptions.BottomRight;
            body.TextMesh.alignment = TextAlignmentOptions.TopRight;
            acked = false;
            border.color = localColor;
            sendPrompt();
        }
        return this;
    }

    public void copyToClipboard() {
        GUIUtility.systemCopyBuffer = bodyText;
    }

    void sendPrompt() {
        tryAttempt++;
        if (tryAttempt == 1)
        {
            StatusManager.SetStatus("Sending Prompt");
        }
        else if (tryAttempt <= 3)
        {
            StatusManager.SetStatus("Retrying");
        }
        else
        {
            StatusManager.SetStatus("Failed To Send.");
            MessageManager.FailedToSendMessage(this);
            Destroy(gameObject);
            return;
        }
        ArabellaInteractor.SendPrompt(bodyText, receiveResponse);
        
    }

    void receiveResponse(AIResponse resp) {
        if (resp.response != UnityEngine.Networking.UnityWebRequest.Result.Success) {
            sendPrompt();
            return;
        }
        MessageManager.RecieveMessage(resp.result.ToString());
    }
}
