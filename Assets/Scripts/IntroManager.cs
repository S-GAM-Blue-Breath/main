using System;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

public class IntroManager : MonoBehaviour
{
    [Header("도입 화면")]
    [SerializeField]
    private GameObject IntroPanel;

    [Header("일시정지 관리자")]
    [SerializeField]
    private PauseManager pauseManager;

    [Header("도입 화면 표시 시간")]
    [SerializeField]
    private float introDuration = 2.5f;

    private void Awake()
    {
        // 게임 진행 일시정지
        Time.timeScale = 0f;

        // 도입 화면 중 일시정지 단축키 방지
        if (pauseManager != null)
        {
            pauseManager.enabled = false;
        }
    }

    private void Start()
    {
        IntroPanel.SetActive(true);

        StartCoroutine(StartGameAfterIntro());
    }

    private IEnumerator StartGameAfterIntro()
    {
        // 실제 시간 기준으로 대기
        yield return new WaitForSecondsRealtime(introDuration);

        // 도입 화면 제거
        IntroPanel.SetActive(false);

        // 게임 진행 시작
        Time.timeScale = 1f;

        // 일시정지 기능 활성화
        if (pauseManager != null)
        {
            pauseManager.enabled = true;
        }
    }
}