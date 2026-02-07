using UnityEngine;

namespace MiniMixParty.LittleWars
{
    public enum Team
    {
        Player,
        Enemy
    }

    [CreateAssetMenu(menuName = "MiniMixParty/LittleWars/Unit Type", fileName = "UT_")]
    public sealed class UnitType : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string _displayName = "Unit";
        [SerializeField] private Team _team = Team.Player;

        [Header("Prefab")]
        [SerializeField] private GameObject _prefab;

        [Header("Stats")]
        [Min(1)][SerializeField] private int _maxHp = 10;
        [Min(0)][SerializeField] private int _attackDamage = 2;
        [Min(0.05f)][SerializeField] private float _attackInterval = 1.0f;
        [Min(0f)][SerializeField] private float _moveSpeed = 1.5f;
        [Min(0f)][SerializeField] private float _attackRange = 0.8f;

        [Header("Economy (later)")]
        [Min(0)][SerializeField] private int _cost = 10;
        [Min(0)][SerializeField] private int _rewardOnKill = 2;

        [Header("Spawn (Enemy AI)")]
        [Min(0)][SerializeField] private int _spawnWeight = 10;

        public string DisplayName => _displayName;
        public Team Team => _team;
        public GameObject Prefab => _prefab;

        public int MaxHp => _maxHp;
        public int AttackDamage => _attackDamage;
        public float AttackInterval => _attackInterval;
        public float MoveSpeed => _moveSpeed;
        public float AttackRange => _attackRange;

        public int Cost => _cost;
        public int RewardOnKill => _rewardOnKill;

        public int SpawnWeight => _spawnWeight;
    }
}
