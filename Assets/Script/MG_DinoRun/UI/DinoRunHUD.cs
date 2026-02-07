using MiniGames.Audio;
using MiniGames.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MiniGames.MG_DinoRun.UI
{
    public class DinoRunHUD : MonoBehaviour
    {
        [Header("HUD")]
        public TextMeshProUGUI txtScore;
        public TextMeshProUGUI txtBest;

        [Header("GameOver Panel")]
        public GameObject panelGameOver;
        public TextMeshProUGUI txtFinalScore;
        public TextMeshProUGUI txtFinalBest;
        public Button btnRetry;
        public Button btnHome;

        [Header("Options")]
        public string hubSceneName = "00_Hub";

        void Start()
        {
            var gm = MiniGames.MG_DinoRun.DinoRunGameMode.I;
            if (!gm)
            {
                Debug.LogError("[HUD] DinoRunGameMode not found in scene.");
                return;
            }

            // 초기 표시
            txtScore.text = "0";
            if (txtBest) txtBest.text = $"BEST {gm.BestScore}";
            if (panelGameOver) panelGameOver.SetActive(false);

            // 이벤트 구독
            gm.OnScoreChanged += HandleScore;
            gm.OnStateChanged += HandleState;
            gm.OnGameOver += HandleGameOver;

            // 버튼
            if (btnRetry)
            {
                AudioService.I.PlaySfx(SfxId.UiClick);
                btnRetry.onClick.AddListener(() => gm.RestartScene());
            }
            if (btnHome)
            {
                AudioService.I.PlaySfx(SfxId.UiClick);
                btnHome.onClick.AddListener(() => gm.GoToHub(hubSceneName));
            }
        }

        void OnDestroy()
        {
            var gm = MiniGames.MG_DinoRun.DinoRunGameMode.I;
            if (!gm) return;
            gm.OnScoreChanged -= HandleScore;
            gm.OnStateChanged -= HandleState;
            gm.OnGameOver -= HandleGameOver;
        }

        void HandleScore(int newScore)
        {
            if (txtScore) txtScore.text = newScore.ToString();
        }

        void HandleState(GameState s)
        {
            // 필요시 상태별 UI 토글 가능
        }

        void HandleGameOver(GameResult r)
        {
            if (panelGameOver) panelGameOver.SetActive(true);
            if (txtFinalScore) txtFinalScore.text = $"Score:{r.Score}";
            if (txtFinalBest) txtFinalBest.text = $"BEST: {DinoRunGameMode.I.BestScore}";
        }
    }
}
