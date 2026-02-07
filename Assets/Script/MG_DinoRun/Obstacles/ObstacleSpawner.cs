using MiniGames.Core;
using UnityEngine;
using System.Collections;

namespace MiniGames.MG_DinoRun
{
    public class ObstacleSpawner : MonoBehaviour
    {
        [Header("Refs")]
        public Camera targetCamera;
        public Transform groundY;                 // Ground 윗면 Transform(없으면 자동 탐색)
        public GameObject[] obstaclePrefabs;      // Cactus A/B/C 프리팹들

        [Header("Spacing (world units)")]
        public Vector2 gapDistanceRange = new Vector2(6f, 12f);  // 장애물 간 거리
        public float spawnAhead = 1.5f;                           // 화면 오른쪽 바깥 + 추가 거리

        [Header("Options")]
        public bool debugLogs = false;

        Camera cam; float camHalfWidth;
        Coroutine loop;

        void OnValidate()
        {
            if (gapDistanceRange.x < 0.1f) gapDistanceRange.x = 0.1f;
            if (gapDistanceRange.y < gapDistanceRange.x) gapDistanceRange.y = gapDistanceRange.x;
            if (spawnAhead < 0.1f) spawnAhead = 0.1f;
        }

        void Awake()
        {
            cam = targetCamera ? targetCamera : Camera.main;
        }

        void OnEnable()
        {
            if (loop == null) loop = StartCoroutine(SpawnLoop());
        }

        void OnDisable()
        {
            if (loop != null) { StopCoroutine(loop); loop = null; }
        }

        IEnumerator SpawnLoop()
        {
            while (true)
            {
                // 1) 준비: 카메라/게임모드 확보
                if (!cam) cam = Camera.main;
                if (!cam) { if (debugLogs) Debug.LogWarning("[Spawner] No Camera"); yield return null; continue; }
                camHalfWidth = cam.orthographicSize * cam.aspect;

                var gm = DinoRunGameMode.I;
                if (gm == null || gm.State != GameState.Playing)
                {
                    // Playing 될 때까지 대기
                    yield return null;
                    continue;
                }

                // 2) 스폰
                SpawnOne();

                // 3) 다음 스폰까지 대기(거리/속도 → 시간)
                float spd = Mathf.Max(0.1f, gm.CurrentSpeed);
                float gap = Random.Range(gapDistanceRange.x, gapDistanceRange.y);
                float delay = Mathf.Clamp(gap / spd, 0.35f, 2.5f);
                if (debugLogs) Debug.Log($"[Spawner] next in {delay:0.00}s (gap={gap:0.0}, spd={spd:0.00})");
                yield return new WaitForSeconds(delay);
            }
        }

        void SpawnOne()
        {
            if (obstaclePrefabs == null || obstaclePrefabs.Length == 0) { if (debugLogs) Debug.LogWarning("[Spawner] No Prefabs"); return; }
            if (!cam) cam = Camera.main;
            if (!cam) { if (debugLogs) Debug.LogWarning("[Spawner] No Camera"); return; }

            // 지면 윗면 Y
            float groundTopY = 0f;
            if (groundY) groundTopY = groundY.position.y;
            else
            {
                var gc = GameObject.Find("GroundCollider");
                if (gc && gc.TryGetComponent(out Collider2D c)) groundTopY = c.bounds.max.y;
            }

            var prefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
            var go = Instantiate(prefab, Vector3.zero, Quaternion.identity);

            // 스프라이트 크기 기반으로 X/Y 보정 → 화면 '완전 바깥' + 지면 위에 딱
            float halfW = 0.25f, halfH = 0.25f; // 기본값
            if (go.TryGetComponent(out SpriteRenderer sr))
            {
                halfW = sr.bounds.extents.x;
                halfH = sr.bounds.extents.y;
                sr.sortingLayerName = "Obstacle"; // 보이는 순서 보장(레이어 만들어 둔 값)
            }

            float x = cam.transform.position.x + camHalfWidth + spawnAhead + halfW;
            float y = groundTopY + halfH;
            go.transform.position = new Vector3(x, y, 0f);

            if (debugLogs) Debug.Log($"[Spawner] spawn '{go.name}' at ({x:0.00}, {y:0.00})");
        }

        // 디버그용 강제 스폰
        [ContextMenu("Force Spawn (now)")]
        public void ForceSpawnNow() { if (!cam) cam = Camera.main; SpawnOne(); }

        void OnDrawGizmosSelected()
        {
            var c = targetCamera ? targetCamera : Camera.main;
            if (!c) return;
            float hw = c.orthographicSize * c.aspect;
            float x = c.transform.position.x + hw + spawnAhead;
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(new Vector3(x, -1000, 0), new Vector3(x, 1000, 0));
        }
    }
}
