using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StartSceneManager : MonoBehaviour
{
    //설정창
    public GameObject SettingPanel;

    //GameStart 버튼
    public void GoToGameScene()
    {
        GameFlow.StartGame();
    }

    // Story 버튼
    public void PlayStory()
    {
        GameFlow.PlayStory();
    }

    // Setting 버튼
    public void OpenSetting()
    {
        SettingPanel.SetActive(true);
    }    

    public void CloseSetting()
    {
        SettingPanel.SetActive(false);
    }

}
