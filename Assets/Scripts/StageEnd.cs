using UnityEngine;
using UnityEngine.UI;

public class StageEnd : MonoBehaviour
{
    [SerializeField]
    private Background background;

    [SerializeField]
    private Slider ProgressSlider;

    [SerializeField]
    private Transform player;

    // [SerializeField]
    // private GameObject gameOverPanel;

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

        isEnded = true;

        // 배경 이동 정지
        background.StopMoving();

        ProgressSlider.value = 1f;
        GameFlow.UpdateMaxProgress(1f);

        // 게임 오버 패널 표시 디자인 추가 된 경우 활성화
        // gameOverPanel.SetActive(true);

        // 게임 정지
        Time.timeScale = 0f;

        Debug.Log("스테이지 종료!");
    }
}
