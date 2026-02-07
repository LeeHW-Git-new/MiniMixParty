using System.Collections.Generic;
using UnityEngine;

namespace MiniMixParty.LittleWars
{
    public sealed class UnitSpawner : MonoBehaviour
    {
        public enum SpawnMode
        {
            Fixed,
            RandomFromPool
        }

        [Header("Mode")]
        [SerializeField] private SpawnMode _mode = SpawnMode.Fixed;

        [Header("Fixed")]
        [SerializeField] private UnitType _unitType;

        [Header("Random Pool")]
        [SerializeField] private List<UnitType> _pool = new List<UnitType>();

        [Min(0.1f)]
        [SerializeField] private float _interval = 1.5f;

        [Header("Auto Spawn")]
        [SerializeField] private bool _autoSpawn = true;

        [Header("Where")]
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private Transform _spawnParent;

        [Header("Targeting Layer")]
        [SerializeField] private LayerMask _enemyLayer;

        private float _t;

        private void Awake()
        {
            if (_spawnPoint == null) _spawnPoint = transform;
            if (_spawnParent == null) _spawnParent = transform;
        }

        private void Update()
        {
            if (!_autoSpawn) return;

            _t += Time.deltaTime;
            if (_t >= _interval)
            {
                _t = 0f;
                SpawnNow();
            }
        }

        public void SetAutoSpawn(bool enabled)
        {
            _autoSpawn = enabled;
            _t = 0f;
        }

        public void ResetTimer() => _t = 0f;

        public void SetType(UnitType t)
        {
            _unitType = t;
            _mode = SpawnMode.Fixed;
            ResetTimer();
        }

        public void SpawnNow()
        {
            UnitType chosen = ChooseType();
            if (chosen == null || chosen.Prefab == null) return;

            Vector3 pos = _spawnPoint.position;
            GameObject go = Instantiate(chosen.Prefab, pos, Quaternion.identity, _spawnParent);

            var unit = go.GetComponent<Unit>();
            if (unit != null)
                unit.Init(chosen, _enemyLayer);
        }

        private UnitType ChooseType()
        {
            if (_mode == SpawnMode.Fixed)
                return _unitType;

            if (_pool == null || _pool.Count == 0)
                return _unitType;

            //가중치 합산
            int total = 0;
            for (int i = 0; i < _pool.Count; i++)
            {
                var t = _pool[i];
                if (t == null || t.Prefab == null) continue;
                total += Mathf.Max(0, t.SpawnWeight);
            }

            // 가중치가 전부 0이면: 균등 랜덤
            if (total <= 0)
            {
                List<UnitType> valid = null;
                for (int i = 0; i < _pool.Count; i++)
                {
                    var t = _pool[i];
                    if (t == null || t.Prefab == null) continue;
                    valid ??= new List<UnitType>();
                    valid.Add(t);
                }
                if (valid == null || valid.Count == 0) return _unitType;
                return valid[Random.Range(0, valid.Count)];
            }

            //룰렛 선택
            int r = Random.Range(0, total);
            for (int i = 0; i < _pool.Count; i++)
            {
                var t = _pool[i];
                if (t == null || t.Prefab == null) continue;

                int w = Mathf.Max(0, t.SpawnWeight);
                if (w <= 0) continue;

                r -= w;
                if (r < 0)
                    return t;
            }

            return _unitType;
        }
    }
}
