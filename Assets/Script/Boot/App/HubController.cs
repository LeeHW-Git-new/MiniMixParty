using UnityEngine;
using UnityEngine.UI;

namespace MiniGames.App
{
    public class HubController : MonoBehaviour
    {
        [Header("Buttons")]
        public Button btnStartDinoRun;
        public Button btnStartDJellyFarm;
        public Button btnStartWarGame;
        public Button btnQuit; // 선택

        [Header("Scene Names")]
        public string dinoRunScene = "MG_DinoRun";
        public string jellyFarmScene = "MG_JellyFarm";
        public string warGameScene = "MG_LittleWars";

        void Start()
        {
            if (btnStartDinoRun) btnStartDinoRun.onClick.AddListener(() =>
            {
                var scene = dinoRunScene;
                if (MiniGames.App.App.I != null) MiniGames.App.App.I.Scenes.LoadMiniGame(scene);
                else UnityEngine.SceneManagement.SceneManager.LoadScene(scene); // Boot 안 타고 Hub만 재생해도 작동
            });

            if (btnStartDJellyFarm) btnStartDJellyFarm.onClick.AddListener(() =>
            {
                var scene = jellyFarmScene;
                if (MiniGames.App.App.I != null) MiniGames.App.App.I.Scenes.LoadMiniGame(scene);
                else UnityEngine.SceneManagement.SceneManager.LoadScene(scene); // Boot 안 타고 Hub만 재생해도 작동
            });

            if (btnStartWarGame) btnStartWarGame.onClick.AddListener(() =>
            {
                var scene = warGameScene;
                if (MiniGames.App.App.I != null) MiniGames.App.App.I.Scenes.LoadMiniGame(scene);
                else UnityEngine.SceneManagement.SceneManager.LoadScene(scene); // Boot 안 타고 Hub만 재생해도 작동
            });


            if (btnQuit) btnQuit.onClick.AddListener(() =>
            {
                // 에디터에서는 재생 종료, 기기에서는 앱 종료
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            });
        }
    }
}
