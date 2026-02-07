using UnityEngine;

namespace MiniGames.Audio
{
    public sealed class SceneAudio : MonoBehaviour
    {
        public SfxLibrary library;
        public AudioClip bgm;
        public bool loop = true;

        [Header("When bgm is null")]
        public bool stopMusicIfNoBgm = true;
        public float stopFadeSeconds = 0.3f;

        void OnEnable()
        {
            if (!AudioService.I) return;

            if (library) AudioService.I.SetLibrary(library);

            if (bgm)
            {
                AudioService.I.PlayMusic(bgm, loop);
            }
            else if (stopMusicIfNoBgm)
            {
                AudioService.I.StopMusic(stopFadeSeconds);
            }
        }
    }
}
