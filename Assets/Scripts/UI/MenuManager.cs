using NUnit.Framework;
using TMPro;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class MenuManager : MonoBehaviour
{
    [SerializeField] string sceneName;
    [SerializeField] Canvas mainMenu;
    [SerializeField] TMP_Dropdown resolutionDropDown;
    [SerializeField] TMP_Dropdown graphicsDropdown;
    [SerializeField] private GameObject settingsButton;
    [SerializeField] private GameObject playerButton; 
    [SerializeField] Canvas playerCountMenu;
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private UnityEngine.UI.Slider loadingBar;
    private List<Resolution> resolutions = new List<Resolution>();

    void Start()
    {
        ResolutionDropDown();
        resolutionDropDown.onValueChanged.AddListener(SetResolution);

        QualitySettings.SetQualityLevel(PlayerPrefs.GetInt("quality", QualitySettings.GetQualityLevel()), true);

        graphicsDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
        graphicsDropdown.onValueChanged.AddListener(index => QualitySettings.SetQualityLevel(index, true));
    }
    
    void ResolutionDropDown()
    {
        resolutions.Clear();
        List<string> options = new List<string>();

        foreach (Resolution res in Screen.resolutions) 
        {
            if (resolutions.Exists(r => r.width == res.width && r.height == res.height)) continue;

            resolutions.Add(res);
            options.Add(res.width + " x " + res.height);
        }

        resolutionDropDown.ClearOptions();
        resolutionDropDown.AddOptions(options);
    }

    public void SetResolution(int index)
    {
        Resolution res = resolutions[index];
        Screen.SetResolution(res.width, res.height, Screen.fullScreen);
        resolutionDropDown.value = index;

        PlayerPrefs.SetInt("resolution", index);
    }

    public void SetQuality(string levelName)
    {
        int index = System.Array.IndexOf(QualitySettings.names, levelName);
        if (index >= 0)
            QualitySettings.SetQualityLevel(index, true);
        else
            Debug.LogWarning("Balls");
    }

    public void StartGameWithPlayerCount(int playerCount)
    {
        if (ControllerAssignmentManager.Instance == null)
        {
            return;
        }

        if (!ControllerAssignmentManager.Instance.TryPrepareGame(playerCount))
        {
            return;
        }

        StartGame();
    }
    
   public void StartGame()
    {
        if (loadingPanel.activeSelf)
        {
            return;
        }

        StartCoroutine(LoadGame());
    } 

    private System.Collections.IEnumerator LoadGame()
    {
        loadingBar.value = 0f;
        loadingPanel.SetActive(true);
        yield return null; // Let the black panel appear before loading.

        var load = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);

        while (!load.isDone)
        {
            loadingBar.value = load.progress;
            yield return null;
        }
    }

    public void Settings()
    {
        mainMenu.enabled = false;

        int resolutionIndex = PlayerPrefs.GetInt("resolution");

        SetResolution(resolutionIndex);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(resolutionDropDown.gameObject);
    }

    public void Back()
    {
        mainMenu.enabled = true;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(settingsButton);

        PlayerPrefs.SetInt("quality", QualitySettings.GetQualityLevel());
        PlayerPrefs.Save();
    }

    public void PlayerSelection()
    {
        mainMenu.gameObject.SetActive(false);
        playerCountMenu.gameObject.SetActive(true);

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(playerButton);
    }

    public void Quit()
    {
        Application.Quit();
    }

   
}