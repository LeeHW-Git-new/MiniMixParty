using UnityEngine;
using UnityEngine.SceneManagement;
using MiniGames.Audio;

namespace MiniMixParty.JellyFarm
{
    public sealed class JellyFarmResultButtons : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private JellyFarmGameMode _gameMode;

        [Header("Exit")]
        [Tooltip("비워두면 현재 씬을 리로드합니다. 로비/상위 씬이 있으면 여기에 이름을 넣으세요.")]
        [SerializeField] private string _exitSceneName = "";

        private void Awake()
        {
            if (_gameMode == null)
                _gameMode = FindFirstObjectByType<JellyFarmGameMode>();
        }

        public void OnClickRestart()
        {
            if (AudioService.I != null) AudioService.I.PlaySfx(SfxId.UiClick);
            _gameMode?.RestartGame();
        }

        public void OnClickExit()
        {
            if (AudioService.I != null) AudioService.I.PlaySfx(SfxId.UiClick);

            if (!string.IsNullOrWhiteSpace(_exitSceneName))
            {
                SceneManager.LoadScene(_exitSceneName);
                return;
            }

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
