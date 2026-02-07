using System;
using UnityEngine;

namespace MiniMixParty.LittleWars
{
    public sealed class CurrencyBank : MonoBehaviour
    {
        [Header("Start")]
        [SerializeField] private int _startGold = 100;

        public int Current { get; private set; }

        /// <summary>(current, delta)</summary>
        public event Action<int, int> OnChanged;

        private void Awake()
        {
            Current = Mathf.Max(0, _startGold);
            OnChanged?.Invoke(Current, 0);
        }

        public void Set(int value)
        {
            value = Mathf.Max(0, value);
            int delta = value - Current;
            Current = value;
            OnChanged?.Invoke(Current, delta);
        }

        public void Add(int delta)
        {
            if (delta == 0) return;
            int next = Mathf.Max(0, Current + delta);
            int realDelta = next - Current;
            Current = next;
            OnChanged?.Invoke(Current, realDelta);
        }

        public bool TrySpend(int cost)
        {
            cost = Mathf.Max(0, cost);
            if (Current < cost) return false;
            Add(-cost);
            return true;
        }
    }
}
