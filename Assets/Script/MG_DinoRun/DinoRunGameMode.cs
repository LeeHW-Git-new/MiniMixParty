using MiniGames.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MiniGames.MG_DinoRun
{
    public class DinoRunGameMode : BaseGameMode
    {
        public static DinoRunGameMode I { get; private set; }

        [Header("Speed")]
        public float startSpeed = 6f;
        public float maxSpeed = 14f;
        public float speedRampPerSec = 0.35f;   // 초당 속도 상승
        public float CurrentSpeed { get; private set; }

        [Header("Scoring")]
        public float scorePerSecond = 10f;      // 초당 점수
        private float scoreAcc;
        private const string BestKey = "DR_BEST";
        public int BestScore { get; private set; }

        [Header("Boot/Debug")]
        public bool autoStartOnSceneLoad = true;  // 씬 로드시 자동 시작

        protected override void OnInit()        // Awake 쓰지 말고 OnInit만!
        {
            // 중복 방지(씬/허브 전환 시 2개 생기는 케이스)
            if (I != null && I != this) { Destroy(gameObject); return; }

            I = this;
            State = GameState.Ready;
            CurrentSpeed = 0f;
            scoreAcc = 0f;
            BestScore = PlayerPrefs.GetInt(BestKey, 0);
        }

        protected override void Update()
        {
            base.Update();
            if (State != GameState.Playing) return;

            // 속도 램프
            CurrentSpeed = Mathf.Min(maxSpeed, startSpeed + speedRampPerSec * elapsed);

            // 점수(정수 단위로만 이벤트 발행)
            scoreAcc += scorePerSecond * Time.deltaTime;
            if (scoreAcc >= 1f)
            {
                int add = Mathf.FloorToInt(scoreAcc);
                scoreAcc -= add;
                AddScore(add);
            }
        }

        void Start()
        {
            if (autoStartOnSceneLoad && State == GameState.Ready)
                StartGame();                 // 씬 들어오면 자동으로 Playing 전환
        }

        public override void StartGame()
        {
            base.StartGame();
            Time.timeScale = 1f;             // 혹시 0으로 멈춰있을 때 대비
            CurrentSpeed = startSpeed;
        }

        public void OnPlayerDied()
        {
            if (State == GameState.GameOver) return;
            Finish(false);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (I == this) I = null;
        }

        // 게임오버 후 재시작/허브이동 유틸 (HUD 버튼에서 호출)
        public void RestartScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void GoToHub(string hubSceneName = "00_Hub")
        {
            SceneManager.LoadScene(hubSceneName);
        }

        // BaseGameMode.Finish 호출 후에 베스트 저장
        public new void Finish(bool success)
        {
            base.Finish(success);
            if (score > BestScore)
            {
                BestScore = score;
                PlayerPrefs.SetInt(BestKey, BestScore);
                PlayerPrefs.Save();
            }
        }
    }
}
