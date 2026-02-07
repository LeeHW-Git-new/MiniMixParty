using MiniGames.Core;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MiniGames.MG_DinoRun
{
    public class DinoRunHUD : MonoBehaviour
    {
        [Header("Texts")]
        public TextMeshProUGUI scoreText;
        public TextMeshProUGUI bestText; // 선택

        [Header("Panels")]
        public GameObject readyPanel;
        public GameObject gameOverPanel;

        [Header("Buttons")]
        public Button btnStart;
        public Button btnRetry;
        public Button btnBackToHub;

        [Header("Best Save Key")]
        public string bestKey = "BEST_DINO_RUN";

        void Start()
        {
            var gm = DinoRunGameMode.I;

            if (btnStart) btnStart.onClick.AddListener(() => gm.StartGame());
            if (btnRetry) btnRetry.onClick.AddListener(() => gm.StartGame());

            if (btnBackToHub) btnBackToHub.onClick.AddListener(() =>
            {
                // 부팅 안 타고 직접 실행해도 안전하게
                var scene = "01_Hub";
                if (MiniGames.App.App.I != null) MiniGames.App.App.I.Scenes.LoadHub();
                else UnityEngine.SceneManagement.SceneManager.LoadScene(scene);
            });

            gm.OnStateChanged += HandleState;
            gm.OnScoreChanged += HandleScore;
            gm.OnGameOver += HandleGameOver;

            // 초기 반영
            HandleState(gm.State);
            HandleScore(0);
            if (bestText) bestText.text = $"BEST {PlayerPrefs.GetInt(bestKey, 0)}";
        }

        void OnDestroy()
        {
            var gm = DinoRunGameMode.I;
            if (!gm) return;
            gm.OnStateChanged -= HandleState;
            gm.OnScoreChanged -= HandleScore;
            gm.OnGameOver -= HandleGameOver;
        }

        void HandleState(GameState s)
        {
            if (readyPanel) readyPanel.SetActive(s == GameState.Ready);
            if (gameOverPanel) gameOverPanel.SetActive(s == GameState.GameOver);
        }

        void HandleScore(int v)
        {
            if (scoreText) scoreText.text = v.ToString();
        }

        void HandleGameOver(GameResult r)
        {
            // 베스트 저장
            int best = PlayerPrefs.GetInt(bestKey, 0);
            if (r.Score > best)
            {
                PlayerPrefs.SetInt(bestKey, r.Score);
                PlayerPrefs.Save();
            }
            if (bestText) bestText.text = $"BEST {PlayerPrefs.GetInt(bestKey, 0)}";
        }
    }
}
