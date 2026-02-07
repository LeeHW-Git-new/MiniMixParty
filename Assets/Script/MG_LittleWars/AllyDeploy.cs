using UnityEngine;

namespace MiniMixParty.LittleWars
{
    public sealed class AllyDeploy : MonoBehaviour
    {
        [Header("Refs (set in Inspector)")]
        [SerializeField] private CurrencyBank _bank;
        [SerializeField] private UnitSpawner _allySpawner;

        [Header("Base Types (Blue)")]
        [SerializeField] private UnitType _ba;
        [SerializeField] private UnitType _bg;
        [SerializeField] private UnitType _bs;
        [SerializeField] private UnitType _bw;

        [Header("Upgraded Types (Blue U)")]
        [SerializeField] private UnitType _bau;
        [SerializeField] private UnitType _bgu;
        [SerializeField] private UnitType _bsu;
        [SerializeField] private UnitType _bwu;

        [Header("Upgrade State")]
        [SerializeField] private bool _useUpgraded = false;

        public bool UseUpgraded => _useUpgraded;

        public void SetUpgraded(bool value)
        {
            _useUpgraded = value;
        }

        public void ToggleUpgraded()
        {
            _useUpgraded = !_useUpgraded;
        }

        // 4 buttons
        public void DeployBA() => Deploy(Pick(_ba, _bau));
        public void DeployBG() => Deploy(Pick(_bg, _bgu));
        public void DeployBS() => Deploy(Pick(_bs, _bsu));
        public void DeployBW() => Deploy(Pick(_bw, _bwu));

        private UnitType Pick(UnitType baseType, UnitType upgradedType)
        {
            if (!_useUpgraded) return baseType;
            return upgradedType != null ? upgradedType : baseType;
        }

        private void Deploy(UnitType type)
        {
            if (_bank == null || _allySpawner == null || type == null) return;

            int cost = Mathf.Max(0, type.Cost);
            if (!_bank.TrySpend(cost)) return;

            _allySpawner.SetType(type);
            _allySpawner.SpawnNow();
        }
    }
}
