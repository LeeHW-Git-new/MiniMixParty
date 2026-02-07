using UnityEngine;
using System;

namespace MiniGames.Audio
{
    public enum SfxId
    {
        UiClick, UiBack,
        Start, GameOver,
        Jump, Land, Hit, Spawn,

        // ===== JellyFarm =====
        JellySell,
        JellyGrow,
        JellyStageClear,
        JellyWin,
        JellyLose
    }

    [Serializable]
    public sealed class SfxEntry
    {
        public SfxId id;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
        [Range(0f, 1f)] public float pitchJitter = 0.05f;
    }

    [CreateAssetMenu(fileName = "SfxLibrary", menuName = "Audio/SFX Library")]
    public sealed class SfxLibrary : ScriptableObject
    {
        public SfxEntry[] entries;

        public SfxEntry Find(SfxId id)
        {
            if (entries == null) return null;
            for (int i = 0; i < entries.Length; i++)
                if (entries[i] != null && entries[i].id == id)
                    return entries[i];
            return null;
        }
    }
}
