using UnityEngine;

public class AppManager : Singleton<AppManager>
{
    private void Awake()
    {
        InitSingleton();
    }
    
    public static void newSession() {
        ArabellaInteractor.newSession = true;
        GraphManager.instance.purge();
        MessageManager.clear();    
    }
}
