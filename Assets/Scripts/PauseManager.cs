
using UnityEngine;
using UnityEngine.SceneManagement;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PauseManager : MonoBehaviour
{
    [Header("패널 연결")]
    public GameObject PausePanel;
    public GameObject SettingPanel;

    private bool isPaused = false;
    private bool isSettingOpen = false;

    private void Start()
    {
        // 게임 시작 시 정상 진행 상태
        Time.timeScale = 1f;

        PausePanel.SetActive(false);
        SettingPanel.SetActive(false);
    }

    private void Update()
    {
        // ESC 키
        if (GetEscapeDown())
        {
            if (!isPaused)
            {
                // 게임 일시정지
                PauseGame();
            }
            else if (isSettingOpen)
            {
                // 설정창이 열려 있으면 설정창 닫기
                CloseSetting();
            }
            else
            {
                // 일시정지 메뉴에서 게임 재개
                ResumeGame();
            }
        }

        // 일시정지 메뉴가 열려 있을 때만 단축키 작동
        if (isPaused && !isSettingOpen)
        {
            // SPACE : 설정창 열기
            if (GetSpaceDown())
            {
                OpenSetting();
            }

            // Q : 시작 화면으로 이동
            if (GetQDown())
            {
                ExitToStartScene();
            }
        }
    }

    // ESC 입력 확인
    private bool GetEscapeDown()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &&
               Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    // SPACE 입력 확인
    private bool GetSpaceDown()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &&
               Keyboard.current.spaceKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Space);
#endif
    }

    // Q 입력 확인
    private bool GetQDown()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &&
               Keyboard.current.qKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Q);
#endif
    }

    // 게임 일시정지
    public void PauseGame()
    {
        isPaused = true;

        Time.timeScale = 0f;

        PausePanel.SetActive(true);
        SettingPanel.SetActive(false);
    }

    // 게임 계속하기
    public void ResumeGame()
    {
        isPaused = false;
        isSettingOpen = false;

        PausePanel.SetActive(false);
        SettingPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    // 설정창 열기
    public void OpenSetting()
    {
        isSettingOpen = true;

        PausePanel.SetActive(false);
        SettingPanel.SetActive(true);
    }

    // 설정창 닫기
    public void CloseSetting()
    {
        isSettingOpen = false;

        SettingPanel.SetActive(false);
        PausePanel.SetActive(true);
    }

    // 시작 화면으로 돌아가기
    public void ExitToStartScene()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("StartScene");
    }
}
