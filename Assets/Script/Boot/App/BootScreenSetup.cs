using UnityEngine;

namespace MiniGames.App
{
    public class BootScreenSetup : MonoBehaviour
    {
        void Awake()
        {
            // 가로 게임 기준 (세로면 Portrait로 바꿔도 됨)
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;

            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
        }
    }
}
