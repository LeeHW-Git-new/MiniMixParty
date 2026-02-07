using System;
using UnityEngine;

namespace MiniMixParty.LittleWars
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class BaseCore : MonoBehaviour
    {
        [Header("Identity")]
        [SerializeField] private Team _team = Team.Player;

        [Header("HP")]
        [Min(1)]
        [SerializeField] private int _maxHp = 20;

        [SerializeField] private int _hp;

        public Team Team => _team;
        public int MaxHp => _maxHp;
        public int Hp => _hp;

        public event Action<BaseCore, int, int> OnHpChanged; // (base, hp, max)
        public event Action<BaseCore> OnDestroyed;

        private void Reset()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
        }

        private void Awake()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;

            _hp = _maxHp;
        }

        public void ResetHp()
        {
            _hp = _maxHp;
            OnHpChanged?.Invoke(this, _hp, _maxHp);
        }

        public void TakeDamage(int dmg)
        {
            if (_hp <= 0) return;

            _hp -= Mathf.Max(0, dmg);
            if (_hp < 0) _hp = 0;

            OnHpChanged?.Invoke(this, _hp, _maxHp);

            if (_hp == 0)
                OnDestroyed?.Invoke(this);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // 상대 유닛이 들어오면 데미지 1 주고 유닛 제거
            var unit = other.GetComponentInParent<Unit>();
            if (unit == null) return;

            // 같은 팀 유닛은 무시
            if (unit.Team == _team) return;

            TakeDamage(1);
            Destroy(unit.gameObject);
        }
    }
}
