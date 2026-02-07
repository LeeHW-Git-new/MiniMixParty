using System;
using UnityEngine;

namespace MiniMixParty.JellyFarm
{
    /// <summary>
    /// 미니게임 재화(돈) 관리자
    /// </summary>
    public sealed class CurrencyBank : MonoBehaviour
    {
        [Header("Start Currency")]
        [SerializeField] private int _startCurrency = 0;

        public int Current { get; private set; }

        /// <summary>
        /// (현재 금액, 변화량)
        /// </summary>
        public event Action<int, int> OnChanged;

        private void Awake()
        {
            Current = Mathf.Max(0, _startCurrency);
            // 초기 상태도 UI가 그려지도록 0 변화량으로 한번 쏴줌
            OnChanged?.Invoke(Current, 0);
        }

        public void Set(int value)
        {
            int prev = Current;
            Current = Mathf.Max(0, value);
            int delta = Current - prev;
            if (delta != 0)
                OnChanged?.Invoke(Current, delta);
            else
                OnChanged?.Invoke(Current, 0);
        }

        public void Add(int amount)
        {
            if (amount <= 0) return;
            int prev = Current;
            Current += amount;
            OnChanged?.Invoke(Current, Current - prev);
        }

        public bool TrySpend(int amount)
        {
            if (amount <= 0) return true;
            if (Current < amount) return false;

            int prev = Current;
            Current -= amount;
            OnChanged?.Invoke(Current, Current - prev);
            return true;
        }
    }
}
