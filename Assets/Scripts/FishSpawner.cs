using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class FishSpawner : MonoBehaviour
{
    [Serializable]
    private class SpawnEntry
    {
        public string memo;                 // 예: "3번 화면 흰동가리"
        public Transform marker;            // Stage1_Midground 안의 위치 표시
        public GameObject prefab;           // 등장할 물고기
        [Range(0, 100)] public int chance = 100;
        public bool placeOnMarker; //체크하면 마커 위치(돌 위)에 놓임

        [Tooltip("체크하면 이 항목의 물고기는 아래 범위(월드 Y) 안에서만 위아래로 헤엄침. 끄면 기존 동작")]
        public bool limitVertical;
        public float minY;
        public float maxY;

        [NonSerialized] public bool rolled; // 이미 확률 굴렸는지
    }

    [SerializeField] private SpawnEntry[] entries;
    [SerializeField] private Transform spawnPoint;

    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;

        // 돌 위 아이템은 스테이지 시작할 때 미리 확률을 굴려서 놓아둠
        foreach (SpawnEntry entry in entries)
        {
            if (entry.placeOnMarker && entry.marker != null)
            {
                entry.rolled = true;
                TrySpawn(entry);
            }
        }
    }

    private void Update()
    {
        float cameraRight = mainCamera.transform.position.x
            + mainCamera.orthographicSize * mainCamera.aspect;

        foreach (SpawnEntry entry in entries)
        {
            // 이미 굴렸거나, 마커가 아직 화면 오른쪽 밖이면 넘어감
            if (entry.rolled || entry.marker == null || entry.marker.position.x > cameraRight)
            {
                continue;
            }

            entry.rolled = true;   // 마커당 딱 한 번만
            TrySpawn(entry);
        }
    }

    private void TrySpawn(SpawnEntry entry)
    {
        if (entry.prefab == null || spawnPoint == null)
        {
            Debug.LogWarning($"[{entry.memo}] 프리팹 또는 생성 위치 연결 필요");
            return;
        }

        int roll = Random.Range(0, 100);   // 0~99

        if (roll < entry.chance)
        {
                    if (roll < entry.chance)
        {
            if (entry.placeOnMarker)
            {
                // 마커의 자식으로 생성 → 돌이랑 같이 움직임
                GameObject item = Instantiate(
                    entry.prefab, entry.marker.position, Quaternion.identity, entry.marker);

                if (item.TryGetComponent(out Fish fish))
                {
                    fish.StayInPlace();
                }

                ApplyVerticalRange(entry, item);
            }
            else
            {
                GameObject spawned = Instantiate(entry.prefab, spawnPoint.position, Quaternion.identity);
                ApplyVerticalRange(entry, spawned);
            }

            Debug.Log($"[{entry.memo}] 등장! (주사위 {roll} < {entry.chance})");
        }
            Debug.Log($"[{entry.memo}] 등장! (주사위 {roll} < {entry.chance})");
        }
        else
        {
            Debug.Log($"[{entry.memo}] 등장 안 함 (주사위 {roll} ≥ {entry.chance})");
        }
    }

    // 항목에 위아래 범위가 정해져 있으면 물고기에게 넘겨줌
    private static void ApplyVerticalRange(SpawnEntry entry, GameObject spawned)
    {
        if (!entry.limitVertical || spawned == null)
        {
            return;
        }

        if (spawned.TryGetComponent(out Fish fish))
        {
            fish.SetVerticalRange(entry.minY, entry.maxY);
        }
    }
}