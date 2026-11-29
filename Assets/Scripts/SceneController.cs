
using UnityEngine;

public class SceneController : MonoBehaviour
{
    // Game Start 버튼
    public void GoToGameScene()
    {
        GameFlow.StartGame();
    }

    // Story 버튼
    public void PlayStory()
    {
        GameFlow.PlayStory();
    }

}
