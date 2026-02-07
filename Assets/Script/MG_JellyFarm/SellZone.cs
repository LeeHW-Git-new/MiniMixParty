using UnityEngine;
using MiniGames.Audio;

namespace MiniMixParty.JellyFarm
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class SellZone : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private CurrencyBank _currencyBank;

        [Header("Popup (World Space)")]
        [SerializeField] private FloatingText _popupPrefab;
        [SerializeField] private Vector3 _popupOffset = new Vector3(0f, 0.4f, 0f);

        [Header("Options")]
        [SerializeField] private bool _destroySoldJelly = true;
        [SerializeField] private string _popupFormat = "+{0:n0}";

        private void Reset()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
        }

        private void Awake()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var jelly = other.GetComponentInParent<Jelly>();
            if (jelly == null) return;

            int value = jelly.GetSellValue();

            if (_currencyBank != null && value > 0)
                _currencyBank.Add(value);

            //SFX: Sell
            if (value > 0 && AudioService.I != null)
                AudioService.I.PlaySfx(SfxId.JellySell);

            //Popup
            if (_popupPrefab != null && value > 0)
            {
                Vector3 spawnPos = jelly.transform.position + _popupOffset;
                var popup = Instantiate(_popupPrefab, spawnPos, Quaternion.identity);
                popup.SetText(string.Format(_popupFormat, value));
            }

            if (_destroySoldJelly)
                Destroy(jelly.gameObject);
        }
    }
}
