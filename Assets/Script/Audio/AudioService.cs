using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace MiniGames.Audio
{
    public sealed class AudioService : MonoBehaviour
    {
        public static AudioService I { get; private set; }

        [Header("Mixer")]
        public AudioMixer mixer;                 // Exposed: MasterVol, MusicVol, SFXVol, Duck
        public AudioMixerGroup musicGroup;
        public AudioMixerGroup sfxGroup;

        [Header("Libraries")]
        [SerializeField] SfxLibrary currentLibrary;

        [Header("Music")]
        public float musicFadeSeconds = 0.6f;

        [Header("SFX Pool")]
        [Min(4)] public int initialSfxSources = 8;

        AudioSource musicA, musicB;
        readonly List<AudioSource> sfxPool = new();
        int sfxCursor;
        Coroutine musicFadeCo;

        void Awake()
        {
            if (I != null && I != this) { Destroy(gameObject); return; }
            I = this;
            DontDestroyOnLoad(gameObject);

            // Music dual sources
            musicA = gameObject.AddComponent<AudioSource>();
            musicB = gameObject.AddComponent<AudioSource>();
            foreach (var m in new[] { musicA, musicB })
            {
                m.playOnAwake = false; m.loop = true; m.spatialBlend = 0f;
                if (musicGroup) m.outputAudioMixerGroup = musicGroup;
            }

            // SFX pool
            for (int i = 0; i < initialSfxSources; i++) sfxPool.Add(NewSfx());
        }

        AudioSource NewSfx()
        {
            var go = new GameObject("SFX");
            go.transform.SetParent(transform);
            var a = go.AddComponent<AudioSource>();
            a.playOnAwake = false; a.loop = false; a.spatialBlend = 0f;
            if (sfxGroup) a.outputAudioMixerGroup = sfxGroup;
            return a;
        }

        AudioSource GetSfx()
        {
            for (int i = 0; i < sfxPool.Count; i++)
            {
                sfxCursor = (sfxCursor + 1) % sfxPool.Count;
                if (!sfxPool[sfxCursor].isPlaying) return sfxPool[sfxCursor];
            }
            var extra = NewSfx(); sfxPool.Add(extra); return extra;
        }

        // ====== API ======

        public void SetLibrary(SfxLibrary lib) => currentLibrary = lib;

        public void PlaySfx(SfxId id, float volMul = 1f, float pitchMul = 1f)
        {
            if (!currentLibrary) return;
            var e = currentLibrary.Find(id);
            if (e == null || !e.clip) return;

            var src = GetSfx();
            var jitter = 1f + Random.Range(-e.pitchJitter, e.pitchJitter);
            src.pitch = Mathf.Clamp(pitchMul * jitter, 0.5f, 2f);
            src.volume = Mathf.Clamp01(e.volume * volMul);
            src.clip = e.clip;
            src.Play();
        }

        public void PlayMusic(AudioClip clip, bool loop = true)
        {
            if (!clip) return;
            var from = musicA.isPlaying ? musicA : musicB;
            var to = musicA.isPlaying ? musicB : musicA;

            to.clip = clip; to.loop = loop; to.volume = 0f; to.Play();

            if (musicFadeCo != null) StopCoroutine(musicFadeCo);
            musicFadeCo = StartCoroutine(FadeAB(from, to, musicFadeSeconds));
        }

        //추가: 음악 정지(페이드아웃)
        public void StopMusic(float fadeSeconds = 0.3f)
        {
            if (musicFadeCo != null) StopCoroutine(musicFadeCo);
            musicFadeCo = StartCoroutine(FadeOutAndStop(fadeSeconds));
        }

        IEnumerator FadeAB(AudioSource a, AudioSource b, float sec)
        {
            float t = 0f, a0 = a ? a.volume : 0f;
            while (t < sec)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / sec);
                if (b) b.volume = k;
                if (a) a.volume = (1f - k) * a0;
                yield return null;
            }
            if (a) { a.Stop(); a.volume = 1f; }
            if (b) b.volume = 1f;
        }

        IEnumerator FadeOutAndStop(float sec)
        {
            float t = 0f;
            float a0 = musicA ? musicA.volume : 0f;
            float b0 = musicB ? musicB.volume : 0f;

            sec = Mathf.Max(0f, sec);

            while (t < sec)
            {
                t += Time.unscaledDeltaTime;
                float k = sec <= 0f ? 1f : Mathf.Clamp01(t / sec);
                if (musicA) musicA.volume = Mathf.Lerp(a0, 0f, k);
                if (musicB) musicB.volume = Mathf.Lerp(b0, 0f, k);
                yield return null;
            }

            if (musicA) { musicA.Stop(); musicA.clip = null; musicA.volume = 1f; }
            if (musicB) { musicB.Stop(); musicB.clip = null; musicB.volume = 1f; }
        }

        // Music ducking (dB up)
        public void DuckMusic(float duckDb = 10f, float hold = 0.15f, float back = 0.15f)
            => StartCoroutine(CoDuck(duckDb, hold, back));

        IEnumerator CoDuck(float duckDb, float hold, float back)
        {
            if (!mixer) yield break;
            mixer.SetFloat("Duck", duckDb);
            yield return new WaitForSecondsRealtime(hold);
            float t = 0f;
            while (t < back)
            {
                t += Time.unscaledDeltaTime;
                mixer.SetFloat("Duck", Mathf.Lerp(duckDb, 0f, t / back));
                yield return null;
            }
            mixer.SetFloat("Duck", 0f);
        }

        // Volumes (linear 0-1 -> dB)
        public void SetMaster(float v) { if (mixer) mixer.SetFloat("MasterVol", ToDb(v)); }
        public void SetMusic(float v) { if (mixer) mixer.SetFloat("MusicVol", ToDb(v)); }
        public void SetSfx(float v) { if (mixer) mixer.SetFloat("SFXVol", ToDb(v)); }

        static float ToDb(float linear) => linear <= 0.0001f ? -80f : 20f * Mathf.Log10(linear);
    }
}
