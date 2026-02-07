using UnityEngine.SceneManagement;

namespace MiniGames.App
{
    public class SceneService
    {
        const string HUB_SCENE = "01_Hub";

        public void LoadHub() => SceneManager.LoadScene(HUB_SCENE);

        // 예: 미니게임 씬 이름을 그대로 넘겨 사용
        public void LoadMiniGame(string sceneName) => SceneManager.LoadScene(sceneName);
    }
}
