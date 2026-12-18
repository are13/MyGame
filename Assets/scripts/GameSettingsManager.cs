

using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSettingsManager : MonoBehaviour
{

    public GameObject settingFrame;
    public Button resume;
    public Button quit;
    public Slider volumnSlider;
    public TextMeshProUGUI volumnText;
    public string volumnTextFormat = "{0}%";

    void Start()
    {

        volumnSlider.onValueChanged.AddListener(onVolumnChanged);
    }

    public void onQuit()
    {

        //save
        GameManager.manager.onGameInQuit();
    }

    void onVolumnChanged(float current)
    {
        volumnText.text = String.Format(volumnTextFormat, (int)(100 * current));

        GameManager.manager.musicManager.setMasterVolume(current);
    }

    public void onResume()
    {

        GameManager.manager.shouldResume();
    }

    public void showFrame()
    {
        settingFrame.SetActive(true);
        quit.gameObject.SetActive(SceneManager.GetActiveScene().name != "MainMenu");
    }

    public void closeFrame()
    {

        settingFrame.SetActive(false);
    }
}