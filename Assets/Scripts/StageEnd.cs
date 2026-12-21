using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class StageEnd : MonoBehaviour
{
    [SerializeField]
    private Background background;

    [SerializeField]
    private Slider ProgressSlider;

    [SerializeField]
    private Transform player;

    [SerializeField]
    private PlayerHealth playerHealth;

    [SerializeField]
    private GameObject gameOverPanel;

    [SerializeField]
    private Slider GameOverProgressSlider;

    [SerializeField]
    private TMP_Text GameOverProgressText;

    [SerializeField]
    private float gameOverDisplayTime = 3f;

    private RectTransform GameOverProgressTextRect;

    private bool isEnded = false;
    private float startDistance;
    private BoxCollider2D wallCollider;
    private Collider2D playerCollider;

    private void Start()
    {   
        wallCollider = GetComponent<BoxCollider2D>();
        playerCollider = player.GetComponent<BoxCollider2D>();
        startDistance = wallCollider.bounds.min.x - playerCollider.bounds.max.x;
        ProgressSlider.value = 0f;
        GameOverProgressTextRect = GameOverProgressText.rectTransform;
        gameOverPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDead += GameOver;
        }
    }
    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDead -= GameOver;
        }        
    }

    private void Update()
    {
        if (isEnded) return;
        
        float remainingDistance = wallCollider.bounds.min.x - playerCollider.bounds.max.x;
        float progress = 1f - (remainingDistance / startDistance);
        ProgressSlider.value = Mathf.Clamp01(progress);

        GameFlow.UpdateMaxProgress(ProgressSlider.value);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Player와 충돌했는지 확인
        if (!other.CompareTag("Player") || isEnded)
        {
            return;
        }

        ProgressSlider.value = 1f;
        GameFlow.UpdateMaxProgress(1f);

        // 게임 오버 패널 표시 디자인 추가 된 경우 활성화
        EndGame();

    }
    private void GameOver()
    {
        EndGame();
    }

    private void MoveGameOverProgressText()
    {
        Vector3 worldPosition = GameOverProgressSlider.handleRect.position;
        Vector3 localPosition = GameOverProgressTextRect.parent.InverseTransformPoint(worldPosition);
        GameOverProgressTextRect.localPosition = new Vector3(localPosition.x + 10f, localPosition.y + 50f, 0f);
    }
    private void EndGame()
    {
        if(isEnded) return;
        isEnded = true;

        // 배경 이동 정지
        background.StopMoving();
        GameOverProgressSlider.value = ProgressSlider.value;
        GameOverProgressText.text = Mathf.RoundToInt(ProgressSlider.value * 100f) + "%";
        MoveGameOverProgressText();
        gameOverPanel.SetActive(true);

        // 게임 정지
        Time.timeScale = 0f;

        StartCoroutine(LoadSSScene());

        Debug.Log("스테이지 종료!");

    }

    private IEnumerator LoadSSScene()
    {
        yield return new WaitForSecondsRealtime(gameOverDisplayTime);
        Time.timeScale = 1f;
        SceneManager.LoadScene("StageSelectScene");
    }
}
