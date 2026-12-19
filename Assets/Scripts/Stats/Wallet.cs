using System;
using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>
    /// The player's money, kept in whole cents so share prices like $42.10 are exact. Lives on the Player and is saved.
    /// Earn with <see cref="AddDollars"/> / <see cref="AddCents"/>, spend with <see cref="TrySpendCents"/>.
    /// </summary>
    public class Wallet : MonoBehaviour
    {
        [Tooltip("Money at the start of a new game, in cents (100 = $1); saves overwrite it.")]
        [SerializeField, Min(0)] long cents;

        public long Cents => cents;
        public float Dollars => cents / 100f;

        /// <summary>Raised with the new balance and the change (+ earned, - spent), both in cents.</summary>
        public event Action<long, long> Changed;

        public void AddDollars(int dollars) => AddCents(dollars * 100L);

        public void AddCents(long amount)
        {
            if (amount == 0) return;
            SetCents(cents + amount);
        }

        /// <summary>Spend if there's enough; returns false (and spends nothing) if not.</summary>
        public bool TrySpendCents(long amount)
        {
            if (amount < 0 || amount > cents) return false;
            SetCents(cents - amount);
            return true;
        }

        public void SetCents(long value)
        {
            value = Math.Max(0L, value);
            long change = value - cents;
            cents = value;
            if (change != 0) Changed?.Invoke(cents, change);
        }

        public static long ToCents(float dollars) => (long)Math.Round(dollars * 100d);

        /// <summary>"$1,250" for whole dollars, "$42.10" otherwise.</summary>
        public static string Format(long cents) =>
            cents % 100 == 0 ? "$" + (cents / 100).ToString("N0") : "$" + (cents / 100d).ToString("N2");
    }
}
