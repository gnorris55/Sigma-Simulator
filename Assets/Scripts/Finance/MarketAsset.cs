using UnityEngine;

namespace SigmaSimulator
{
    public enum AssetKind { Stock, Crypto }

    /// <summary>
    /// Something you can invest in: a stock or a coin. Each in-game hour its price moves by a random percentage
    /// (<see cref="hourlyVolatility"/>, nudged by <see cref="hourlyDrift"/>), and now and then jumps
    /// (<see cref="jumpChance"/>, up to <see cref="jumpSize"/>), which is what makes crypto wild.
    /// Create more with Assets > Create > Sigma Simulator > Market Asset and add them to the Market.
    /// </summary>
    [CreateAssetMenu(menuName = "Sigma Simulator/Market Asset", fileName = "MarketAsset")]
    public class MarketAsset : ScriptableObject
    {
        [Tooltip("Short code shown in lists, e.g. GRND. Also the save id, so don't rename after release.")]
        public string ticker = "TICK";
        public string displayName = "Company";
        public AssetKind kind = AssetKind.Stock;
        [Tooltip("Whole shares only, bought and sold at the listed price (stocks). Off = any dollar amount (crypto).")]
        public bool wholeShares = true;
        [TextArea] public string blurb;
        [Min(0.000001f)] public float startPrice = 10f;

        [Header("Movement per in-game hour")]
        [Tooltip("Typical size of an hourly move (0.02 = about ±2%).")]
        [Range(0f, 0.5f)] public float hourlyVolatility = 0.02f;
        [Tooltip("Average trend per hour (0.001 = +0.1% an hour).")]
        [Range(-0.05f, 0.05f)] public float hourlyDrift = 0.0005f;
        [Tooltip("Chance each hour of a sudden jump up or down.")]
        [Range(0f, 1f)] public float jumpChance;
        [Tooltip("Largest jump (0.3 = up to ±30%).")]
        [Range(0f, 0.9f)] public float jumpSize = 0.2f;

        /// <summary>The price one hour later.</summary>
        [Tooltip("How strongly the price is pulled back toward its start price each hour (0 = pure random walk). Keeps " +
                 "prices in a playable range over many in-game weeks; drift then sets how far above/below it settles.")]
        [Range(0f, 0.05f)] public float meanReversion = 0.004f;

        public float NextPrice(float price) => Mathf.Max(0.000001f, price * Mathf.Exp(LogChange(price)));

        /// <summary>The previous hour's price, for making up a starting history.</summary>
        public float PreviousPrice(float price) => Mathf.Max(0.000001f, price / Mathf.Exp(LogChange(price)));

        // Moves are symmetric in log space, so with zero drift a +10% hour and a -9% hour are equally likely and
        // wild coins don't slowly bleed to zero just from being volatile.
        float LogChange(float price)
        {
            float change = hourlyDrift + hourlyVolatility * Gaussian() - meanReversion * Mathf.Log(price / startPrice);
            if (Random.value < jumpChance)
                change += Mathf.Log(1f + Random.Range(0.4f, 1f) * jumpSize) * (Random.value < 0.5f ? -1f : 1f);
            return Mathf.Clamp(change, -2.3f, 2.3f);
        }

        static float Gaussian()
        {
            float u1 = 1f - Random.value, u2 = Random.value;
            return Mathf.Clamp(Mathf.Sqrt(-2f * Mathf.Log(u1)) * Mathf.Cos(2f * Mathf.PI * u2), -3f, 3f);
        }
    }
}
