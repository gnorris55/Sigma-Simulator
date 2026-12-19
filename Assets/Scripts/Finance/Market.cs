using System;
using System.Collections.Generic;
using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>
    /// Live prices for every <see cref="MarketAsset"/>. Every in-game hour (<see cref="GameClock.HourPassed"/>) each
    /// price moves; the last 24 hourly prices are kept for charts and the 24 h change. Lives next to the GameClock in
    /// the Gameplay prefab; its state travels through doors and into saves via <see cref="GameSession"/>.
    /// </summary>
    public class Market : MonoBehaviour
    {
        public const int HistoryHours = 24;

        [SerializeField] MarketAsset[] assets;

        class Quote { public float price; public readonly List<float> history = new List<float>(); }
        readonly Dictionary<MarketAsset, Quote> quotes = new Dictionary<MarketAsset, Quote>();
        GameClock clock;

        public static Market Current { get; private set; }
        public IReadOnlyList<MarketAsset> Assets => assets;
        /// <summary>Raised after every hourly price move.</summary>
        public event Action Ticked;

        void Awake()
        {
            Current = this;
            foreach (var a in assets) quotes[a] = NewQuote(a);
            clock = GetComponent<GameClock>();
        }

        void OnEnable() { if (clock != null) clock.HourPassed += Tick; }
        void OnDisable() { if (clock != null) clock.HourPassed -= Tick; }
        void OnDestroy() { if (Current == this) Current = null; }

        // A new game starts with a day of made-up history so the charts aren't empty.
        static Quote NewQuote(MarketAsset a)
        {
            var q = new Quote();
            float p = a.startPrice;
            var back = new List<float> { p };
            for (int i = 1; i < HistoryHours; i++) { p = a.PreviousPrice(p); back.Add(p); }
            back.Reverse();
            q.history.AddRange(back);
            q.price = a.startPrice;
            return q;
        }

        /// <summary>Move every price by one hour.</summary>
        public void Tick()
        {
            foreach (var pair in quotes)
            {
                var q = pair.Value;
                q.price = pair.Key.NextPrice(q.price);
                q.history.Add(q.price);
                while (q.history.Count > HistoryHours) q.history.RemoveAt(0);
            }
            Ticked?.Invoke();
        }

        public float Price(MarketAsset a) => quotes.TryGetValue(a, out var q) ? q.price : 0f;
        public IReadOnlyList<float> History(MarketAsset a) => quotes[a].history;

        /// <summary>Change since one hour ago, as a fraction (0.02 = +2%).</summary>
        public float Change1h(MarketAsset a) => Change(a, 2);
        /// <summary>Change across the stored history (about 24 hours).</summary>
        public float Change24h(MarketAsset a) => Change(a, quotes[a].history.Count);

        float Change(MarketAsset a, int back)
        {
            var h = quotes[a].history;
            if (h.Count < 2) return 0f;
            float then = h[Mathf.Max(0, h.Count - back)];
            return then > 0f ? quotes[a].price / then - 1f : 0f;
        }

        public MarketAsset Find(string ticker) => Array.Find(assets, a => a.ticker == ticker);

        // ---------- saving ----------
        public void Capture(List<SaveData.AssetPrice> into)
        {
            foreach (var pair in quotes)
                into.Add(new SaveData.AssetPrice { ticker = pair.Key.ticker, price = pair.Value.price, history = new List<float>(pair.Value.history) });
        }

        public void Restore(List<SaveData.AssetPrice> from)
        {
            foreach (var saved in from)
            {
                var a = Find(saved.ticker);
                if (a == null || saved.price <= 0f) continue;
                var q = quotes[a];
                q.price = saved.price;
                q.history.Clear();
                q.history.AddRange(saved.history);
                if (q.history.Count == 0) q.history.Add(saved.price);
            }
            Ticked?.Invoke();
        }

        // ---------- formatting ----------
        public static string FormatPrice(float p) =>
            p >= 1000f ? "$" + p.ToString("N0")
            : p >= 1f ? "$" + p.ToString("N2")
            : p >= 0.01f ? "$" + p.ToString("0.0000")
            : "$" + p.ToString("0.000000");

        public static string FormatChange(float c) => (c >= 0f ? "+" : "") + (c * 100f).ToString("0.00") + "%";
        public static readonly Color Up = new Color(0.35f, 0.88f, 0.54f);
        public static readonly Color Down = new Color(1f, 0.38f, 0.42f);
        public static Color ChangeColor(float c) => c >= 0f ? Up : Down;
    }
}
