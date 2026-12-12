

using UnityEngine;
using UnityEngine.UI;

public class GameSettingsManager : MonoBehaviour
{
    
    public GameObject settingFrame;
    public Button resume;
    public Button quit;


    public void onQuit()
    {
        

    }

    public void onResume()
    {
        
        GameManager.manager.shouldResume();
    }

    public void showFrame()
    {
        settingFrame.SetActive(true);
    }

    public void closeFrame()
    {
        
        settingFrame.SetActive(false);
    }
}