using System.Collections.Generic;
using UnityEngine;

namespace MiniMixParty.JellyFarm
{
    public sealed class JellySpawner : MonoBehaviour
    {
        [Header("Types")]
        [SerializeField] private List<JellyType> _types = new();

        [Header("Spawn Timing")]
        [Min(0.1f)]
        [SerializeField] private float _spawnIntervalSeconds = 1.5f;

        [Header("Spawn Points (Optional)")]
        [Tooltip("비워두면 Spawn Area(Rect) 범위에서 랜덤 위치로 스폰합니다.")]
        [SerializeField] private Transform[] _spawnPoints;

        [Header("Spawn Area (Used when no Spawn Points)")]
        [SerializeField] private Vector2 _areaCenter = Vector2.zero;
        [SerializeField] private Vector2 _areaSize = new Vector2(6f, 3f);

        [Header("Limit")]
        [Min(1)]
        [SerializeField] private int _maxAlive = 20;

        [Header("Parent (Optional)")]
        [SerializeField] private Transform _spawnedParent;

        private float _timer;
        private int _aliveCount;

        //스포너가 생성한 젤리들을 추적 (정리/카운트 정확도 up)
        private readonly List<Jelly> _aliveJellies = new();

        private void Awake()
        {
            if (_spawnedParent == null)
                _spawnedParent = transform;
        }

        private void Update()
        {
            if (_types == null || _types.Count == 0) return;
            if (_aliveCount >= _maxAlive) return;

            _timer += Time.deltaTime;
            if (_timer >= _spawnIntervalSeconds)
            {
                _timer = 0f;
                SpawnOne();
            }
        }

        private void SpawnOne()
        {
            JellyType type = PickWeighted(_types);
            if (type == null || type.Prefab == null) return;

            Vector3 pos = GetSpawnPosition();
            GameObject go = Instantiate(type.Prefab, pos, Quaternion.identity, _spawnedParent);

            var jelly = go.GetComponent<Jelly>();
            if (jelly != null)
            {
                jelly.Init(type);
                _aliveJellies.Add(jelly);
            }

            _aliveCount++;

            // Destroy되면 카운트/리스트 정리
            var life = go.GetComponent<SpawnedLifeCounter>();
            if (life == null) life = go.AddComponent<SpawnedLifeCounter>();
            life.Bind(this, jelly);
        }

        private Vector3 GetSpawnPosition()
        {
            if (_spawnPoints != null && _spawnPoints.Length > 0)
            {
                int idx = Random.Range(0, _spawnPoints.Length);
                return _spawnPoints[idx].position;
            }

            float x = _areaCenter.x + Random.Range(-_areaSize.x * 0.5f, _areaSize.x * 0.5f);
            float y = _areaCenter.y + Random.Range(-_areaSize.y * 0.5f, _areaSize.y * 0.5f);
            return new Vector3(x, y, 0f);
        }

        // ✅ 외부(GameMode)에서 호출: 스폰 타이머만 리셋
        public void ResetSpawnTimer()
        {
            _timer = 0f;
        }

        //외부(GameMode)에서 호출: 현재 씬에 남아있는 젤리들 전부 정리 + 카운트/타이머 리셋
        public void ClearAllSpawnedJellies(bool resetTimer = true)
        {
            // 1) 추적 리스트 기반으로 먼저 제거 (안전하게 복사해서 순회)
            if (_aliveJellies.Count > 0)
            {
                var copy = new List<Jelly>(_aliveJellies);
                for (int i = 0; i < copy.Count; i++)
                {
                    if (copy[i] != null)
                        Destroy(copy[i].gameObject);
                }
            }

            // 2) 혹시 리스트에 안 잡힌 젤리까지 싹 정리(부모 아래 탐색)
            //    (프리팹 변경/오브젝트 복제 등으로 추적이 누락될 수 있으니 안전장치)
            if (_spawnedParent != null)
            {
                // 자식들 중 Jelly를 가진 오브젝트 제거
                var jellies = _spawnedParent.GetComponentsInChildren<Jelly>(true);
                for (int i = 0; i < jellies.Length; i++)
                {
                    if (jellies[i] != null)
                        Destroy(jellies[i].gameObject);
                }
            }

            _aliveJellies.Clear();
            _aliveCount = 0;

            if (resetTimer)
                _timer = 0f;
        }

        private void NotifyJellyDestroyed(Jelly jelly)
        {
            _aliveCount = Mathf.Max(0, _aliveCount - 1);

            if (jelly != null)
                _aliveJellies.Remove(jelly);
            else
            {
                // jelly 참조가 없을 때도 안전하게 null 제거
                for (int i = _aliveJellies.Count - 1; i >= 0; i--)
                {
                    if (_aliveJellies[i] == null)
                        _aliveJellies.RemoveAt(i);
                }
            }
        }

        private static JellyType PickWeighted(List<JellyType> types)
        {
            int total = 0;
            for (int i = 0; i < types.Count; i++)
            {
                if (types[i] == null) continue;
                total += Mathf.Max(0, types[i].SpawnWeight);
            }

            if (total <= 0)
            {
                List<JellyType> nonNull = new();
                for (int i = 0; i < types.Count; i++)
                    if (types[i] != null) nonNull.Add(types[i]);

                if (nonNull.Count == 0) return null;
                return nonNull[Random.Range(0, nonNull.Count)];
            }

            int roll = Random.Range(1, total + 1);
            int acc = 0;

            for (int i = 0; i < types.Count; i++)
            {
                JellyType t = types[i];
                if (t == null) continue;

                acc += Mathf.Max(0, t.SpawnWeight);
                if (roll <= acc)
                    return t;
            }

            return types[0];
        }

        // ---- internal helper ----
        private sealed class SpawnedLifeCounter : MonoBehaviour
        {
            private JellySpawner _owner;
            private Jelly _jelly;

            public void Bind(JellySpawner owner, Jelly jelly)
            {
                _owner = owner;
                _jelly = jelly;
            }

            private void OnDestroy()
            {
                if (_owner != null)
                    _owner.NotifyJellyDestroyed(_jelly);
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (_spawnPoints != null && _spawnPoints.Length > 0) return;

            Gizmos.matrix = Matrix4x4.identity;
            Gizmos.DrawWireCube(_areaCenter, _areaSize);
        }
#endif
    }
}
