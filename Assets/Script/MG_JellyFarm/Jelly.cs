using System;
using UnityEngine;
using MiniGames.Audio;

namespace MiniMixParty.JellyFarm
{
    public sealed class Jelly : MonoBehaviour
    {
        [Header("Runtime (Read Only)")]
        [SerializeField] private JellyType _type;
        [SerializeField] private int _stage = 1;

        [Header("Visual (Optional)")]
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField, Range(0f, 0.5f)] private float _scalePerStage = 0.12f;

        private float _growTimer;

        public JellyType Type => _type;
        public int Stage => _stage;

        public event Action<int, int> OnStageChanged;

        private void Reset()
        {
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        private void Awake()
        {
            if (_spriteRenderer == null)
                _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        private void Update()
        {
            if (_type == null) return;

            if (_stage >= _type.MaxStage)
                return;

            _growTimer += Time.deltaTime;
            if (_growTimer >= _type.GrowIntervalSeconds)
            {
                _growTimer = 0f;
                SetStage(_stage + 1, playSfx: true);
            }
        }

        public void Init(JellyType type)
        {
            _type = type;
            _growTimer = 0f;

            if (_spriteRenderer != null && _type != null && _type.Sprite != null)
                _spriteRenderer.sprite = _type.Sprite;

            SetStage(1, playSfx: false);

            if (_type != null)
                gameObject.name = $"Jelly_{_type.DisplayName}";
        }

        public int GetSellValue()
        {
            if (_type == null) return 0;
            int extra = Mathf.Max(0, _stage - 1) * _type.ValuePerStage;
            return _type.BaseValue + extra;
        }

        private void SetStage(int newStage, bool playSfx)
        {
            if (_type == null) return;

            int clamped = Mathf.Clamp(newStage, 1, _type.MaxStage);
            if (clamped == _stage) return;

            _stage = clamped;
            ApplyVisual();
            OnStageChanged?.Invoke(_stage, _type.MaxStage);

            //SFX: Grow (Stage 2 이상으로 올라갈 때만)
            if (playSfx && AudioService.I != null)
                AudioService.I.PlaySfx(SfxId.JellyGrow);
        }

        private void ApplyVisual()
        {
            float s = 1f + (_stage - 1) * _scalePerStage;
            transform.localScale = new Vector3(s, s, 1f);
        }
    }
}
