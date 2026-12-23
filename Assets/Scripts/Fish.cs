using UnityEngine;

public class Fish : MonoBehaviour
{
    [SerializeField] private string fishName = "흰동가리";
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float destroyX = -12f;

    [Header("위아래 이동")]
    [SerializeField] private float verticalSpeed = 1f;
    [SerializeField] private float minY = -2f;
    [SerializeField] private float maxY = 2f;
    [SerializeField] private float changeInterval = 1.5f;

    private float targetY;
    private float timer;
    private bool collected = false;
    private bool stayInPlace = false;

    [Header("돌 위 둥둥")]
    [SerializeField] private float hoverHeight = 0.1f;  // 위아래로 움직이는 폭
    [SerializeField] private float hoverSpeed = 2f;     // 움직이는 속도

    [Tooltip("제자리 모드에서 지형 기준으로 왼쪽(주인공 쪽)으로 헤엄치는 속도. 0이면 제자리에 떠 있음")]
    [SerializeField, Min(0f)] private float stayInPlaceSwimSpeed = 0f;
    [Tooltip("화면 오른쪽 끝에서 이만큼 더 오른쪽에 왔을 때부터 헤엄치기 시작")]
    [SerializeField, Min(0f)] private float swimStartMargin = 1f;

    private Vector3 hoverBase;
    private float hoverPhase;
    private bool isSwimming = false;

    // 마커별 위아래 범위 (월드 Y). FishSpawner가 넘겨줄 때만 사용, 안 넘기면 기존 동작 그대로
    private bool hasVerticalRange = false;
    private float rangeMinY;
    private float rangeMaxY;

    public void SetVerticalRange(float min, float max)
    {
        hasVerticalRange = true;
        rangeMinY = Mathf.Min(min, max);
        rangeMaxY = Mathf.Max(min, max);
        ChooseTargetHeight();
    }

    public void StayInPlace()
    {
        stayInPlace = true;
        hoverBase = transform.localPosition;
        hoverPhase = Random.Range(0f, Mathf.PI * 2f);  // 아이템마다 타이밍 다르게
    }

    private void Start()
    {
        ChooseTargetHeight();
    }

    private void Update()
    {
        if (stayInPlace)
        {
            // 화면 가까이 왔을 때부터 주인공 쪽으로 헤엄침 (속도 0이면 기존처럼 제자리)
            if (stayInPlaceSwimSpeed > 0f)
            {
                if (!isSwimming)
                {
                    Camera cam = Camera.main;
                    if (cam != null)
                    {
                        float cameraRight = cam.transform.position.x + cam.orthographicSize * cam.aspect;
                        isSwimming = transform.position.x <= cameraRight + swimStartMargin;
                    }
                }

                if (isSwimming)
                {
                    hoverBase.x -= stayInPlaceSwimSpeed * Time.deltaTime;
                }
            }

            // 범위를 받았으면 그 안에서 일정 시간마다 높이를 바꿔 위아래로 헤엄침
            if (hasVerticalRange)
            {
                timer += Time.deltaTime;
                if (timer >= changeInterval)
                {
                    ChooseTargetHeight();
                }

                Transform parent = transform.parent;
                float localTargetY = targetY;
                if (parent != null && !Mathf.Approximately(parent.lossyScale.y, 0f))
                {
                    localTargetY = (targetY - parent.position.y) / parent.lossyScale.y;
                }

                hoverBase.y = Mathf.MoveTowards(hoverBase.y, localTargetY, verticalSpeed * Time.deltaTime);
            }

            float offset = Mathf.Sin(Time.time * hoverSpeed + hoverPhase) * hoverHeight;
            transform.localPosition = hoverBase + Vector3.up * offset;

            if (transform.position.x < destroyX)
            {
                Destroy(gameObject);
            }
            return;
        }

        // 일정 시간마다 새로운 목표 높이 선택
        timer += Time.deltaTime;

        if (timer >= changeInterval)
        {
            ChooseTargetHeight();
        }

        Vector3 position = transform.position;

        // 왼쪽으로 이동
        position.x -= moveSpeed * Time.deltaTime;

        // 목표 높이를 향해 부드럽게 이동
        position.y = Mathf.MoveTowards(
            position.y,
            targetY,
            verticalSpeed * Time.deltaTime
        );

        transform.position = position;

        // 화면 밖으로 나가면 삭제
        if (position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }

    private void ChooseTargetHeight()
    {
        targetY = hasVerticalRange
            ? Random.Range(rangeMinY, rangeMaxY)
            : Random.Range(minY, maxY);
        timer = 0f;
    }

    private void OnTriggerEnter2D(Collider2D other)
{
    bool isPlayer = other.CompareTag("Player");

    if (!isPlayer && other.attachedRigidbody != null)
    {
        isPlayer = other.attachedRigidbody.CompareTag("Player");
    }

    if (!isPlayer || collected)
    {
        return;
    }

    collected = true;

    Debug.Log($"{fishName} 획득!");

    GameFlow.SaveCollectedFish(fishName, GameFlow.CurrentStage);

    FishPickupPopup popup = FindFirstObjectByType<FishPickupPopup>();
    SpriteRenderer fishRenderer = GetComponentInChildren<SpriteRenderer>();

    if (popup != null)
    {
        popup.Show(fishName, fishRenderer != null ? fishRenderer.sprite : null);
    }

    FishCollectionHud collectionHud = FindFirstObjectByType<FishCollectionHud>();
    collectionHud?.RevealFish(fishName);
    Destroy(gameObject);
}
}