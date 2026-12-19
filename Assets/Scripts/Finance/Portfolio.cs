using System;
using System.Collections.Generic;
using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>
    /// What the player owns on the <see cref="Market"/>. Assets with <see cref="MarketAsset.wholeShares"/> (stocks)
    /// are bought and sold in whole shares at the listed price; the rest (crypto) by any amount in cents. Money moves
    /// to and from the <see cref="Wallet"/>. Lives on the Player and is saved.
    /// </summary>
    [RequireComponent(typeof(Wallet))]
    public class Portfolio : MonoBehaviour
    {
        readonly Dictionary<string, double> shares = new Dictionary<string, double>();
        Wallet wallet;

        public Wallet Wallet => wallet != null ? wallet : wallet = GetComponent<Wallet>();
        public event Action Changed;

        public double Shares(MarketAsset a) => shares.TryGetValue(a.ticker, out var s) ? s : 0d;
        /// <summary>Whole shares owned (stocks).</summary>
        public long WholeShares(MarketAsset a) => (long)Math.Floor(Shares(a) + 1e-9);
        public float Value(MarketAsset a, Market m) => (float)(Shares(a) * m.Price(a));

        public float InvestedValue(Market m)
        {
            float total = 0f;
            foreach (var a in m.Assets) total += Value(a, m);
            return total;
        }

        /// <summary>The cost of one share in cents, exactly as listed.</summary>
        public static long ShareCents(MarketAsset a, Market m) => Wallet.ToCents(m.Price(a));

        /// <summary>How many whole shares the cash in the wallet can buy.</summary>
        public long AffordableShares(MarketAsset a, Market m)
        {
            long each = ShareCents(a, m);
            return each > 0 ? Wallet.Cents / each : 0;
        }

        // ---------- whole shares (stocks) ----------

        /// <summary>Buy exactly <paramref name="count"/> shares at the listed price. Returns false (buying nothing) if you can't afford them.</summary>
        public bool BuyShares(MarketAsset a, Market m, long count, out long costCents)
        {
            costCents = count * ShareCents(a, m);
            if (count <= 0 || costCents <= 0 || !Wallet.TrySpendCents(costCents)) { costCents = 0; return false; }
            shares[a.ticker] = WholeShares(a) + count;
            Changed?.Invoke();
            return true;
        }

        /// <summary>Sell up to <paramref name="count"/> shares at the listed price. Returns how many were sold.</summary>
        public long SellShares(MarketAsset a, Market m, long count, out long receivedCents)
        {
            count = Math.Min(count, WholeShares(a));
            receivedCents = Math.Max(0, count) * ShareCents(a, m);
            if (count <= 0) return 0;
            long left = WholeShares(a) - count;
            if (left > 0) shares[a.ticker] = left; else shares.Remove(a.ticker);
            Wallet.AddCents(receivedCents);
            Changed?.Invoke();
            return count;
        }

        // ---------- any amount (crypto) ----------

        /// <summary>Spend up to <paramref name="cents"/> on a fractional asset. Returns the cents spent.</summary>
        public long BuyAmount(MarketAsset a, Market m, long cents)
        {
            cents = Math.Min(cents, Wallet.Cents);
            float price = m.Price(a);
            if (a.wholeShares || cents <= 0 || price <= 0f || !Wallet.TrySpendCents(cents)) return 0;
            shares[a.ticker] = Shares(a) + cents / 100d / price;
            Changed?.Invoke();
            return cents;
        }

        /// <summary>Sell about <paramref name="cents"/> worth of a fractional asset (all of it if you own less). Returns cents received.</summary>
        public long SellAmount(MarketAsset a, Market m, long cents)
        {
            double owned = Shares(a);
            float price = m.Price(a);
            if (a.wholeShares || owned <= 0d || price <= 0f || cents <= 0) return 0;
            double sold = Math.Min(owned, cents / 100d / price);
            if ((owned - sold) * price < 0.005) sold = owned;   // don't leave crumbs worth under a cent
            long received = (long)Math.Round(sold * price * 100d);
            if (sold >= owned) shares.Remove(a.ticker); else shares[a.ticker] = owned - sold;
            Wallet.AddCents(received);
            Changed?.Invoke();
            return received;
        }

        // ---------- saving ----------
        public void Capture(List<SaveData.Holding> into)
        {
            foreach (var pair in shares) into.Add(new SaveData.Holding { ticker = pair.Key, shares = pair.Value });
        }

        /// <summary>
        /// Load holdings. A stock saved with part of a share (from before whole shares) keeps the whole shares and the
        /// fraction is paid back in cash at today's price.
        /// </summary>
        public void Restore(List<SaveData.Holding> from, Market m)
        {
            shares.Clear();
            foreach (var h in from)
            {
                if (h.shares <= 0d) continue;
                var a = m != null ? m.Find(h.ticker) : null;
                if (a != null && a.wholeShares)
                {
                    double whole = Math.Floor(h.shares + 1e-9);
                    double fraction = h.shares - whole;
                    if (fraction > 1e-9) Wallet.AddCents((long)Math.Round(fraction * m.Price(a) * 100d));
                    if (whole > 0) shares[h.ticker] = whole;
                }
                else shares[h.ticker] = h.shares;
            }
            Changed?.Invoke();
        }

        public static string FormatShares(double s) =>
            s >= 100d ? s.ToString("N0") : s >= 1d ? s.ToString("0.##") : s.ToString("0.####");
    }
}
