using UnityEngine;

namespace MiniMixParty.JellyFarm
{
    [CreateAssetMenu(menuName = "MiniMixParty/JellyFarm/Jelly Type", fileName = "JT_")]
    public sealed class JellyType : ScriptableObject
    {
        [Header("Identity")]
        public string DisplayName = "Jelly";

        [Header("Prefab (공통 프리팹 1개를 써도 됨)")]
        public GameObject Prefab;

        [Header("Visual (타입별 이미지)")]
        public Sprite Sprite;

        [Header("Growth")]
        [Min(0.1f)] public float GrowIntervalSeconds = 2.0f;
        [Range(1, 10)] public int MaxStage = 3;

        [Header("Value")]
        [Min(0)] public int BaseValue = 10;
        [Min(0)] public int ValuePerStage = 5;

        [Header("Spawn")]
        [Min(0)] public int SpawnWeight = 10;
    }
}
