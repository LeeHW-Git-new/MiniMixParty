using UnityEngine;

namespace MiniMixParty.LittleWars
{
    public sealed class LittleWarsGameMode : MonoBehaviour
    {
        public enum State
        {
            Playing,
            Cleared,
            Failed
        }

        [Header("Refs")]
        [SerializeField] private BaseCore _playerBase;
        [SerializeField] private BaseCore _enemyBase;

        [Header("Spawners (MVP)")]
        [SerializeField] private UnitSpawner _allySpawner;
        [SerializeField] private UnitSpawner _enemySpawner;

        public State CurrentState { get; private set; } = State.Playing;

        private void Awake()
        {
            if (_playerBase == null)
                _playerBase = FindBase(Team.Player);

            if (_enemyBase == null)
                _enemyBase = FindBase(Team.Enemy);

            if (_allySpawner == null)
                _allySpawner = FindFirstObjectByType<UnitSpawner>(FindObjectsInactive.Exclude);

            // EnemySpawner도 수동 연결 추천이라 자동은 안 과감히 걸어둠
        }

        private void OnEnable()
        {
            if (_playerBase != null) _playerBase.OnDestroyed += HandleBaseDestroyed;
            if (_enemyBase != null) _enemyBase.OnDestroyed += HandleBaseDestroyed;
        }

        private void OnDisable()
        {
            if (_playerBase != null) _playerBase.OnDestroyed -= HandleBaseDestroyed;
            if (_enemyBase != null) _enemyBase.OnDestroyed -= HandleBaseDestroyed;
        }

        private void Start()
        {
            StartMatch();
        }

        public void StartMatch()
        {
            CurrentState = State.Playing;

            _playerBase?.ResetHp();
            _enemyBase?.ResetHp();

            if (_allySpawner != null) { _allySpawner.enabled = true; _allySpawner.ResetTimer(); }
            if (_enemySpawner != null) { _enemySpawner.enabled = true; _enemySpawner.ResetTimer(); }
        }

        private void HandleBaseDestroyed(BaseCore destroyedBase)
        {
            if (CurrentState != State.Playing)
                return;

            if (destroyedBase.Team == Team.Player)
            {
                CurrentState = State.Failed;
            }
            else
            {
                CurrentState = State.Cleared;
            }

            // 스폰 중지
            if (_allySpawner != null) _allySpawner.enabled = false;
            if (_enemySpawner != null) _enemySpawner.enabled = false;

            // MVP: 일단 로그로 확인
            Debug.Log($"[LittleWars] Match End: {CurrentState}");
        }

        private static BaseCore FindBase(Team team)
        {
            var bases = FindObjectsByType<BaseCore>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            for (int i = 0; i < bases.Length; i++)
                if (bases[i] != null && bases[i].Team == team)
                    return bases[i];
            return null;
        }
    }
}
