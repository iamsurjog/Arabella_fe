using TMPro;
using UnityEngine;

public class StatusManager : Singleton<StatusManager>
{
    [SerializeField] private TMP_Text status;
    private void Awake()
    {
        InitSingleton();
    }
    public static void SetStatus(string s) {
        instance.status.text = s;
    }

    public static void ResetStatus() {
        SetStatus("Ready");
    }
}
