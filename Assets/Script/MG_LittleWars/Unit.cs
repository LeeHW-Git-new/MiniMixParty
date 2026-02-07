using UnityEngine;

namespace MiniMixParty.LittleWars
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class Unit : MonoBehaviour
    {
        [Header("Runtime")]
        [SerializeField] private UnitType _type;
        [SerializeField] private int _hp;

        [Header("Refs (Optional)")]
        [SerializeField] private Rigidbody2D _rb;
        [SerializeField] private SpriteRenderer _sr;
        [SerializeField] private Animator _anim;

        [Header("Targeting")]
        [SerializeField] private LayerMask _enemyLayer;
        [SerializeField] private Transform _attackPoint;

        [Header("Animation Names (fallback Play)")]
        [SerializeField] private string _stateIdle = "Idle";
        [SerializeField] private string _stateMove = "Move";
        [SerializeField] private string _stateAttack = "Attack";
        [SerializeField] private string _stateHit = "Hit";
        [SerializeField] private string _stateDie = "Die";

        [Header("Animator Parameters (optional)")]
        [SerializeField] private string _paramMovingBool = "Moving";  // 없으면 Play로 대체
        [SerializeField] private string _paramAttackTrigger = "Attack";
        [SerializeField] private string _paramHitTrigger = "Hit";
        [SerializeField] private string _paramDieTrigger = "Die";

        [Header("Debug")]
        [SerializeField] private bool _debugLogAttack = false;

        private float _atkTimer;
        private Unit _target;

        // kill reward
        private static CurrencyBank _playerBankCache;

        // animation state cache (avoid replay every frame)
        private enum AnimState { None, Idle, Move, Attack, Hit, Die }
        private AnimState _animState = AnimState.None;
        private float _lockAnimUntil; // when attack/hit plays, lock briefly

        public UnitType Type => _type;
        public Team Team => _type != null ? _type.Team : Team.Player;

        private void Reset()
        {
            _rb = GetComponent<Rigidbody2D>();
            _sr = GetComponentInChildren<SpriteRenderer>();
            _anim = GetComponentInChildren<Animator>();

            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = false;
        }

        private void Awake()
        {
            if (_rb == null) _rb = GetComponent<Rigidbody2D>();
            if (_sr == null) _sr = GetComponentInChildren<SpriteRenderer>();
            if (_anim == null) _anim = GetComponentInChildren<Animator>();

            if (_playerBankCache == null)
                _playerBankCache = FindFirstObjectByType<CurrencyBank>();
        }

        public void Init(UnitType type, LayerMask enemyLayer)
        {
            _type = type;
            _hp = _type != null ? _type.MaxHp : 1;
            _enemyLayer = enemyLayer;

            Vector3 s = transform.localScale;
            s.x = Mathf.Abs(s.x) * (Team == Team.Player ? 1f : -1f);
            transform.localScale = s;

            _atkTimer = 0f;
            _target = null;

            _animState = AnimState.None;
            _lockAnimUntil = 0f;

            // 시작은 Idle로
            SetAnimIdle();
        }

        private void Update()
        {
            if (_type == null) return;

            _atkTimer -= Time.deltaTime;

            if (_target == null || _target._hp <= 0)
                _target = FindTargetInRange();

            bool hasTarget = _target != null;

            if (hasTarget)
            {
                StopMove();

                // 공격
                if (_atkTimer <= 0f)
                {
                    _atkTimer = _type.AttackInterval;
                    DoAttack(_target);
                }

                // 공격 중이 아니면 Idle 유지
                if (Time.time >= _lockAnimUntil)
                    SetAnimIdle();
            }
            else
            {
                MoveForward();

                if (Time.time >= _lockAnimUntil)
                    SetAnimMove();
            }
        }

        private void MoveForward()
        {
            float dir = (Team == Team.Player) ? 1f : -1f;
            Vector2 vel = new Vector2(dir * _type.MoveSpeed, 0f);

            if (_rb != null)
            {
#if UNITY_2023_1_OR_NEWER
                _rb.linearVelocity = vel;
#else
                _rb.velocity = vel;
#endif
            }
            else
            {
                transform.position += (Vector3)(vel * Time.deltaTime);
            }
        }

        private void StopMove()
        {
            if (_rb != null)
            {
#if UNITY_2023_1_OR_NEWER
                _rb.linearVelocity = Vector2.zero;
#else
                _rb.velocity = Vector2.zero;
#endif
            }
        }

        private Unit FindTargetInRange()
        {
            Vector2 origin = (_attackPoint != null) ? (Vector2)_attackPoint.position : (Vector2)transform.position;
            float r = _type.AttackRange;

            Collider2D[] hits = Physics2D.OverlapCircleAll(origin, r, _enemyLayer);
            if (hits == null || hits.Length == 0) return null;

            float best = float.MaxValue;
            Unit bestUnit = null;

            for (int i = 0; i < hits.Length; i++)
            {
                var u = hits[i].GetComponentInParent<Unit>();
                if (u == null) continue;
                if (u._hp <= 0) continue;

                float d = Vector2.SqrMagnitude((Vector2)u.transform.position - origin);
                if (d < best)
                {
                    best = d;
                    bestUnit = u;
                }
            }

            return bestUnit;
        }

        private void DoAttack(Unit target)
        {
            if (target == null) return;

            if (_debugLogAttack)
                Debug.Log($"{name} ATTACK -> {target.name} dmg={_type.AttackDamage}");

            // 애니: Attack 트리거 있으면 트리거, 없으면 Play
            SetAnimAttack();

            target.TakeDamage(_type.AttackDamage, attackerTeam: this.Team, attackerRewardOnKill: _type.RewardOnKill);
        }

        public void TakeDamage(int dmg, Team attackerTeam, int attackerRewardOnKill)
        {
            if (_hp <= 0) return;

            _hp -= Mathf.Max(0, dmg);

            // 맞았는지 확인용 플래시
            if (_sr != null)
                _sr.color = new Color(1f, 0.6f, 0.6f, 1f);

            // Hit 애니
            SetAnimHit();

            if (_hp <= 0)
            {
                _hp = 0;

                // 킬 보상: Player가 마지막 타격이면 골드 지급
                if (attackerTeam == Team.Player && attackerRewardOnKill > 0 && _playerBankCache != null)
                    _playerBankCache.Add(attackerRewardOnKill);

                Die();
                return;
            }

            if (_sr != null)
                Invoke(nameof(ResetColor), 0.05f);
        }

        private void ResetColor()
        {
            if (_sr != null)
                _sr.color = Color.white;
        }

        private void Die()
        {
            StopMove();
            SetAnimDie();
            // Die 애니가 보이게 잠깐 후 제거(원하면 0.2~0.5로 조정)
            Destroy(gameObject, 0.25f);
        }

        // -------------------------
        // Animation helpers
        // -------------------------
        private void SetAnimIdle()
        {
            if (_anim == null) return;
            if (_animState == AnimState.Idle) return;

            SetMovingBool(false);
            PlayStateFallback(_stateIdle);

            _animState = AnimState.Idle;
        }

        private void SetAnimMove()
        {
            if (_anim == null) return;
            if (_animState == AnimState.Move) return;

            SetMovingBool(true);
            PlayStateFallback(_stateMove);

            _animState = AnimState.Move;
        }

        private void SetAnimAttack()
        {
            if (_anim == null) return;

            // 공격은 잠깐 락
            _lockAnimUntil = Time.time + 0.15f;
            _animState = AnimState.Attack;

            if (HasParamTrigger(_paramAttackTrigger))
                _anim.SetTrigger(_paramAttackTrigger);
            else
                PlayStateFallback(_stateAttack);
        }

        private void SetAnimHit()
        {
            if (_anim == null) return;

            _lockAnimUntil = Time.time + 0.12f;
            _animState = AnimState.Hit;

            if (HasParamTrigger(_paramHitTrigger))
                _anim.SetTrigger(_paramHitTrigger);
            else
                PlayStateFallback(_stateHit);
        }

        private void SetAnimDie()
        {
            if (_anim == null) return;

            _lockAnimUntil = Time.time + 0.25f;
            _animState = AnimState.Die;

            if (HasParamTrigger(_paramDieTrigger))
                _anim.SetTrigger(_paramDieTrigger);
            else
                PlayStateFallback(_stateDie);
        }

        private void PlayStateFallback(string stateName)
        {
            if (string.IsNullOrWhiteSpace(stateName)) return;
            // state가 없으면 그냥 무시(에러 안 나게)
            _anim.Play(stateName, 0, 0f);
        }

        private void SetMovingBool(bool value)
        {
            if (_anim == null) return;
            if (!HasParamBool(_paramMovingBool)) return;
            _anim.SetBool(_paramMovingBool, value);
        }

        private bool HasParamTrigger(string param)
        {
            if (_anim == null || string.IsNullOrEmpty(param)) return false;
            var ps = _anim.parameters;
            for (int i = 0; i < ps.Length; i++)
                if (ps[i].name == param && ps[i].type == AnimatorControllerParameterType.Trigger)
                    return true;
            return false;
        }

        private bool HasParamBool(string param)
        {
            if (_anim == null || string.IsNullOrEmpty(param)) return false;
            var ps = _anim.parameters;
            for (int i = 0; i < ps.Length; i++)
                if (ps[i].name == param && ps[i].type == AnimatorControllerParameterType.Bool)
                    return true;
            return false;
        }
    }
}
