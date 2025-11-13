using TMPro;
using UnityEngine;

public class Source : MonoBehaviour
{
    public TMP_Text disp;
    public string url;

    public void init(string s) {
        url = s;
        disp.text = s;
    }

    public void goToLink() { 
        Application.OpenURL(url);
    }
}
