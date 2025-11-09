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

    public Color localColor;
    public SetPreferredSizeBasedOnContent sizeFitter;
    public bool acked = true;
    void init(bool local, string usernameText, string bodyText) {
        this.local = local;
        this.usernameText = usernameText;   
        this.bodyText = bodyText;
        sizeFitter.UpdateSizeBasedOnContent();
        
        if (local) {
            username.alignment = TextAlignmentOptions.BottomLeft;
            body.TextMesh.alignment = TextAlignmentOptions.TopLeft;
            acked = false;
            border.color = localColor;
            sendPrompt();
        }
    }

    public void copyToClipboard() {
        GUIUtility.systemCopyBuffer = bodyText;
    }

    void sendPrompt() { 
    
    }
}
