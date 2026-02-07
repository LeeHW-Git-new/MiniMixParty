using UnityEngine;

namespace MiniGames.MG_DinoRun
{
    /// 자식 타일을 왼쪽으로 스크롤하고, 화면 밖으로 나가면 오른쪽 화면 밖으로 재배치한다.
    /// - Align 메뉴가 언제 실행돼도 안전하도록 자식 캐시를 매번 재빌드한다.
    public class RepeatingScroller : MonoBehaviour
    {
        [Tooltip("DinoRunGameMode.CurrentSpeed * 이 값")]
        public float speedMultiplier = 1f;

        [Tooltip("비워두면 Main Camera 사용")]
        public Camera targetCamera;

        [Tooltip("0이면 SpriteRenderer.bounds 로 자동 측정(스케일 반영)")]
        public float tileWidthOverride = 0f;

        [Tooltip("0이면 타일폭과 동일. >0이면 그 값을 간격으로 사용(구름 등 듬성 배치)")]
        public float layoutStepOverride = 0f;

        [Tooltip("재활용 여유(타일간격 배수)")]
        public float recycleMargin = 0.2f;

        Transform[] tiles = System.Array.Empty<Transform>();
        float tileWidth;     // 한 타일의 월드 폭
        float step;          // 배치 간격
        float camHalfWidth;  // 카메라 반가로폭

        void Start()
        {
            if (!targetCamera) targetCamera = Camera.main;
            RebuildTiles();      // ▷ 자식/폭/간격/카메라폭 계산
            AlignTilesInternal(); // ▷ 시작 시 정렬 1회
        }

        // --- 안전한 재빌드 ---
        void RebuildTiles()
        {
            // 자식 수 0이면 빈 배열로
            int n = transform.childCount;
            if (n <= 0)
            {
                tiles = System.Array.Empty<Transform>();
                tileWidth = step = 0f;
                camHalfWidth = (targetCamera ? targetCamera.orthographicSize * targetCamera.aspect : 0f);
                return;
            }

            // 자식 캐시 + X순 정렬
            tiles = new Transform[n];
            for (int i = 0; i < n; i++) tiles[i] = transform.GetChild(i);
            System.Array.Sort(tiles, (a, b) => a.position.x.CompareTo(b.position.x));

            // 타일 폭/간격 계산
            tileWidth = (tileWidthOverride > 0f) ? tileWidthOverride : MeasureWidth(tiles[0]);
            step = (layoutStepOverride > 0f) ? layoutStepOverride : tileWidth;

            if (!targetCamera) targetCamera = Camera.main;
            camHalfWidth = targetCamera ? targetCamera.orthographicSize * targetCamera.aspect : 0f;

            // 방어: 잘못된 값 교정
            if (step <= 0f) step = (tileWidth > 0f) ? tileWidth : 1f;
        }

        float MeasureWidth(Transform t)
        {
            if (t && t.TryGetComponent(out SpriteRenderer sr)) return sr.bounds.size.x; // 스케일 반영
            if (t && t.TryGetComponent(out Collider2D col)) return col.bounds.size.x;
            return 1f;
        }

        [ContextMenu("Align Tiles")]
        void AlignTilesContext() => AlignTilesInternal();

        [ContextMenu("Rebuild & Align (safe)")]
        void RebuildAndAlignContext()
        {
            RebuildTiles();
            AlignTilesInternal();
        }

        void AlignTilesInternal()
        {
            // 항상 최신 상태로 재빌드(에디터에서 실행돼도 안전)
            if (tiles == null || tiles.Length == 0) RebuildTiles();
            if (tiles.Length == 0) { Debug.LogWarning($"[RepeatingScroller] '{name}' has no child tiles."); return; }

            // 첫 타일 x를 기준으로 step 간격으로 재배치
            float baseX = tiles[0].position.x;
            for (int i = 0; i < tiles.Length; i++)
            {
                var p = tiles[i].position;
                tiles[i].position = new Vector3(baseX + i * step, p.y, p.z);
            }
        }

        void Update()
        {
            var gm = DinoRunGameMode.I;
            float baseSpeed = (gm != null && gm.State == MiniGames.Core.GameState.Playing)
                              ? gm.CurrentSpeed : 0f;
            float speed = baseSpeed * speedMultiplier;
            if (speed <= 0f || tiles.Length == 0) return;

            float dx = speed * Time.deltaTime;
            for (int i = 0; i < tiles.Length; i++)
                tiles[i].position += Vector3.left * dx;

            float camX = targetCamera ? targetCamera.transform.position.x : 0f;
            float leftBound = camX - camHalfWidth - step * (0.5f + recycleMargin);
            float rightSpawn = camX + camHalfWidth + step * (0.5f + recycleMargin);

            // 현재 가장 오른쪽 X
            float rightMostX = tiles[0].position.x;
            for (int k = 1; k < tiles.Length; k++)
                if (tiles[k].position.x > rightMostX) rightMostX = tiles[k].position.x;

            // 화면 왼쪽 밖으로 나간 타일을 오른쪽 화면 밖으로 보냄
            for (int i = 0; i < tiles.Length; i++)
            {
                if (tiles[i].position.x < leftBound)
                {
                    float spawnX = Mathf.Max(rightMostX + step, rightSpawn);
                    var p = tiles[i].position;
                    tiles[i].position = new Vector3(spawnX, p.y, p.z);
                    rightMostX = spawnX; // 연속 스폰 대비
                }
            }
        }
    }
}
