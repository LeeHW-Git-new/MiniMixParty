using MiniGames.Audio;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace MiniMixParty.JellyFarm
{
    public sealed class JellyFarmGameMode : MonoBehaviour
    {
        public enum State
        {
            Waiting,
            Running,
            StageClearing,
            Ended
        }

        [Serializable]
        public sealed class StageRule
        {
            [Min(5f)] public float RoundSeconds = 60f;
            [Min(0)] public int TargetScore = 1000;
        }

        [Header("Refs")]
        [SerializeField] private CurrencyBank _currencyBank;
        [SerializeField] private JellySpawner _spawner;

        [Header("Stages (비워두면 Single Stage로 동작)")]
        [SerializeField] private List<StageRule> _stages = new();

        [Header("Single Stage Fallback")]
        [Min(5f)]
        [SerializeField] private float _roundSeconds = 60f;
        [Min(0)]
        [SerializeField] private int _targetScore = 1000;

        [Header("Stage Clear Flow (B 방식)")]
        [Min(0f)]
        [SerializeField] private float _stageClearDelaySeconds = 1.0f; // ✅ Stage Clear 보여주는 시간

        [Header("Options")]
        [SerializeField] private bool _stopSpawningOnEnd = true;
        [SerializeField] private bool _clearJelliesOnStageChange = true;
        [SerializeField] private bool _clearJelliesOnRestart = true;

        public State CurrentState { get; private set; } = State.Waiting;

        public float RemainingSeconds { get; private set; }
        public int TargetScore { get; private set; }
        public int CurrentStageIndex { get; private set; } = 0; // 0-based
        public int StageCount => (_stages != null && _stages.Count > 0) ? _stages.Count : 1;

        public event Action OnGameStarted;
        public event Action<float> OnTimeChanged;

        /// <summary>(win, finalScore, target)</summary>
        public event Action<bool, int, int> OnGameEnded;

        /// <summary>(stageNumber1Based, stageCount, targetScore, roundSeconds)</summary>
        public event Action<int, int, int, float> OnStageChanged;

        /// <summary>(stageNumber1Based, stageCount, isFinalStage)</summary>
        public event Action<int, int, bool> OnStageClearStarted;

        private float _timeTickAccumulator;
        private Coroutine _stageClearRoutine;

        private void Awake()
        {
            if (_currencyBank == null) _currencyBank = FindFirstObjectByType<CurrencyBank>();
            if (_spawner == null) _spawner = FindFirstObjectByType<JellySpawner>();
        }

        private void Start()
        {
            StartGame();
        }

        private void Update()
        {
            if (CurrentState != State.Running)
                return;

            //목표 달성 시: 즉시 다음 단계로 넘어가지 말고 StageClear 연출로 전환
            if (_currencyBank != null && _currencyBank.Current >= TargetScore)
            {
                BeginStageClear();
                return;
            }

            RemainingSeconds -= Time.deltaTime;

            _timeTickAccumulator += Time.deltaTime;
            if (_timeTickAccumulator >= 0.1f)
            {
                _timeTickAccumulator = 0f;
                OnTimeChanged?.Invoke(RemainingSeconds);
            }

            if (RemainingSeconds <= 0f)
            {
                RemainingSeconds = 0f;
                OnTimeChanged?.Invoke(RemainingSeconds);
                EndGame(win: false);
            }
        }

        public void StartGame()
        {
            StopStageClearRoutineIfAny();

            CurrentState = State.Running;
            _timeTickAccumulator = 999f;

            OnGameStarted?.Invoke();

            StartStage(0);

            if (_spawner != null)
            {
                _spawner.enabled = true;
                _spawner.ResetSpawnTimer();
            }
        }

        public void RestartGame()
        {
            StopStageClearRoutineIfAny();

            if (_spawner != null)
            {
                if (_clearJelliesOnRestart)
                    _spawner.ClearAllSpawnedJellies(resetTimer: true);
                else
                    _spawner.ResetSpawnTimer();

                _spawner.enabled = true;
            }

            CurrentState = State.Running;
            _timeTickAccumulator = 999f;

            OnGameStarted?.Invoke();
            StartStage(0);
        }

        private void StartStage(int stageIndex)
        {
            CurrentStageIndex = Mathf.Clamp(stageIndex, 0, StageCount - 1);

            // 스테이지마다 점수 리셋(원하면 누적 방식으로 바꿀 수 있음)
            _currencyBank?.Set(0);

            (float secs, int target) = GetStageRule(CurrentStageIndex);
            RemainingSeconds = secs;
            TargetScore = target;

            OnStageChanged?.Invoke(CurrentStageIndex + 1, StageCount, TargetScore, RemainingSeconds);
            OnTimeChanged?.Invoke(RemainingSeconds);

            _spawner?.ResetSpawnTimer();
            if (_spawner != null) _spawner.enabled = true;

            CurrentState = State.Running;
        }

        private void BeginStageClear()
        {
            if (CurrentState != State.Running)
                return;

            CurrentState = State.StageClearing;

            // Stage Clear 시작 이벤트 (UI에 "Stage Clear!" 띄우기)
            bool isFinal = (CurrentStageIndex >= StageCount - 1);
            OnStageClearStarted?.Invoke(CurrentStageIndex + 1, StageCount, isFinal);

            // 스테이지 넘어갈 때 젤리 정리(선택)
            if (_spawner != null && _clearJelliesOnStageChange)
                _spawner.ClearAllSpawnedJellies(resetTimer: true);
            else
                _spawner?.ResetSpawnTimer();

            // StageClear 동안엔 스폰 잠시 멈춰도 좋음(연출 안정)
            if (_spawner != null) _spawner.enabled = false;

            StopStageClearRoutineIfAny();
            _stageClearRoutine = StartCoroutine(CoStageClearThenAdvance());

            if (AudioService.I != null)
                AudioService.I.PlaySfx(SfxId.JellyStageClear);
        }

        private System.Collections.IEnumerator CoStageClearThenAdvance()
        {
            float t = Mathf.Max(0f, _stageClearDelaySeconds);
            if (t > 0f)
                yield return new WaitForSeconds(t);

            int next = CurrentStageIndex + 1;
            if (next < StageCount)
            {
                StartStage(next);
                yield break;
            }

            // 마지막 스테이지까지 클리어
            EndGame(win: true);
        }

        private (float, int) GetStageRule(int index)
        {
            if (_stages != null && _stages.Count > 0)
            {
                var s = _stages[Mathf.Clamp(index, 0, _stages.Count - 1)];
                return (Mathf.Max(5f, s.RoundSeconds), Mathf.Max(0, s.TargetScore));
            }

            return (Mathf.Max(5f, _roundSeconds), Mathf.Max(0, _targetScore));
        }

        private void EndGame(bool win)
        {
            if (CurrentState == State.Ended)
                return;

            StopStageClearRoutineIfAny();

            CurrentState = State.Ended;

            if (_stopSpawningOnEnd && _spawner != null)
                _spawner.enabled = false;

            int finalScore = _currencyBank != null ? _currencyBank.Current : 0;
            OnGameEnded?.Invoke(win, finalScore, TargetScore);

            if (AudioService.I != null)
                AudioService.I.PlaySfx(win ? SfxId.JellyWin : SfxId.JellyLose);
        }

        private void StopStageClearRoutineIfAny()
        {
            if (_stageClearRoutine != null)
            {
                StopCoroutine(_stageClearRoutine);
                _stageClearRoutine = null;
            }
        }
    }
}
