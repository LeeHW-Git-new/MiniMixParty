using UnityEngine;

namespace MiniGames.Core
{
    public abstract class BaseGameMode : MonoBehaviour
    {
        [SerializeField] string gameId = "UNSET";
        public string GameId => gameId;

        public GameState State { get; protected set; } = GameState.Ready;
        protected float elapsed;
        protected int score;

        // 외부에서 = 로 덮어쓰지 못하도록 event로 공개
        public event System.Action<GameState> OnStateChanged;
        public event System.Action<GameResult> OnGameOver;
        public event System.Action<int> OnScoreChanged;

        // 자식 훅
        protected virtual void OnInit() { }

        // 부모가 라이프사이클 소유
        private void Awake()
        {
            OnInit();
        }

        protected virtual void OnDestroy()
        {
            // 필요시 정리 로직
        }

        protected virtual void Update()
        {
            if (State == GameState.Playing)
                elapsed += Time.deltaTime;
        }

        // 중복 시작 가드(원하면 제거 가능)
        public virtual void StartGame()
        {
            if (State == GameState.Playing) return;

            State = GameState.Playing;
            elapsed = 0f;
            score = 0;

            OnStateChanged?.Invoke(State);
            OnScoreChanged?.Invoke(score);
        }

        public virtual void Pause()
        {
            if (State != GameState.Playing) return;
            State = GameState.Paused;
            OnStateChanged?.Invoke(State);
        }

        public virtual void Resume()
        {
            if (State != GameState.Paused) return;
            State = GameState.Playing;
            OnStateChanged?.Invoke(State);
        }

        public virtual void Quit() => Finish(false);

        // 선택: Ready로 복귀할 때 쓰기 좋음
        public virtual void BackToReady()
        {
            State = GameState.Ready;
            elapsed = 0f;
            score = 0;
            OnStateChanged?.Invoke(State);
            OnScoreChanged?.Invoke(score);
        }

        protected void AddScore(int add)
        {
            if (add == 0) return;
            score += add;
            OnScoreChanged?.Invoke(score);
        }

        // 중복 종료 가드
        protected void Finish(bool success)
        {
            if (State == GameState.GameOver) return;

            State = GameState.GameOver;
            OnStateChanged?.Invoke(State);

            OnGameOver?.Invoke(new GameResult
            {
                GameId = GameId,
                Score = score,
                PlayTime = elapsed,
                Success = success,
                Metrics = null
            });
        }
    }
}
