using TMPro;
using UnityEngine;

namespace MiniMixParty.JellyFarm
{
    public sealed class FloatingText : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private TMP_Text _tmpText;

        [Header("Motion")]
        [SerializeField] private Vector3 _movePerSecond = new Vector3(0f, 1.2f, 0f);
        [SerializeField] private float _lifetime = 0.8f;

        [Header("Scale Punch (Optional)")]
        [SerializeField] private float _startScale = 1.0f;
        [SerializeField] private float _endScale = 1.15f;

        private float _t;

        private void Reset()
        {
            _tmpText = GetComponentInChildren<TMP_Text>();
        }

        private void Awake()
        {
            if (_tmpText == null)
                _tmpText = GetComponentInChildren<TMP_Text>();

            transform.localScale = Vector3.one * _startScale;
        }

        public void SetText(string value)
        {
            if (_tmpText != null)
                _tmpText.text = value;
        }

        private void Update()
        {
            _t += Time.deltaTime;

            transform.position += _movePerSecond * Time.deltaTime;

            float u = Mathf.Clamp01(_t / Mathf.Max(0.0001f, _lifetime));
            float s = Mathf.Lerp(_startScale, _endScale, u);
            transform.localScale = new Vector3(s, s, 1f);

            if (_t >= _lifetime)
                Destroy(gameObject);
        }
    }
}
