using TMPro;
using UnityEngine;

namespace MiniMixParty.LittleWars
{
    public sealed class GoldHUD : MonoBehaviour
    {
        [SerializeField] private CurrencyBank _bank;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private string _format = "Gold: {0:n0}";

        private void Awake()
        {
            if (_bank == null) _bank = FindFirstObjectByType<CurrencyBank>();
            if (_text == null) _text = GetComponent<TMP_Text>();
        }

        private void OnEnable()
        {
            if (_bank != null) _bank.OnChanged += HandleChanged;
            Refresh();
        }

        private void OnDisable()
        {
            if (_bank != null) _bank.OnChanged -= HandleChanged;
        }

        private void HandleChanged(int current, int delta) => Refresh();

        private void Refresh()
        {
            if (_bank == null || _text == null) return;
            _text.text = string.Format(_format, _bank.Current);
        }
    }
}
