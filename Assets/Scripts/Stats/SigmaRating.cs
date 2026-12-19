using System;
using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>One named band of the Sigma rating, e.g. Chud from 0 up to 10.</summary>
    [Serializable]
    public struct SigmaTier
    {
        public string name;
        [Tooltip("The rating at which this tier starts. Tiers must be listed lowest first.")]
        [Range(0, 100)] public float minRating;
        public Color color;

        public SigmaTier(string name, float minRating, string hex)
        {
            this.name = name;
            this.minRating = minRating;
            ColorUtility.TryParseHtmlString(hex, out color);
        }
    }

    /// <summary>
    /// The Sigma rating: the average of all permanent stats (0-100), and the named tier it falls in.
    /// Lives next to <see cref="PermanentStats"/> on the player. Rename or re-band tiers in the Inspector.
    /// </summary>
    [RequireComponent(typeof(PermanentStats))]
    public class SigmaRating : MonoBehaviour
    {
        [SerializeField] SigmaTier[] tiers =
        {
            new SigmaTier("Chud",      0f,  "#8D8D8D"),
            new SigmaTier("Normie",    10f, "#B0A58F"),
            new SigmaTier("Beta",      20f, "#7FA7D9"),
            new SigmaTier("Mid",       30f, "#6FC2B0"),
            new SigmaTier("Grinder",   40f, "#7DCB6B"),
            new SigmaTier("Chadlet",   50f, "#D9C84A"),
            new SigmaTier("Alpha",     60f, "#F0A23B"),
            new SigmaTier("Chad",      70f, "#EB6A3C"),
            new SigmaTier("Sigma",     80f, "#C64FD8"),
            new SigmaTier("Gigasigma", 90f, "#FFD700"),
        };

        PermanentStats stats;

        /// <summary>Average of all stats, 0-100.</summary>
        public float Rating { get; private set; }
        public int TierIndex { get; private set; }
        public SigmaTier Tier => tiers[TierIndex];
        public SigmaTier[] Tiers => tiers;
        public bool IsTopTier => TierIndex == tiers.Length - 1;
        public SigmaTier NextTier => IsTopTier ? Tier : tiers[TierIndex + 1];

        /// <summary>0-1 progress from this tier's start to the next tier's start (1 at the top tier's cap).</summary>
        public float ProgressInTier
        {
            get
            {
                float start = Tier.minRating;
                float end = IsTopTier ? PermanentStats.Max : NextTier.minRating;
                return end > start ? Mathf.Clamp01((Rating - start) / (end - start)) : 1f;
            }
        }

        /// <summary>Raised whenever the rating changes: this component, and the previous tier index.</summary>
        public event Action<SigmaRating, int> Changed;

        void Awake()
        {
            stats = GetComponent<PermanentStats>();
            stats.Changed += (_, _) => Recalculate();
            Recalculate();
        }

        public void Recalculate()
        {
            int previousTier = TierIndex;
            float sum = 0f;
            foreach (var stat in PermanentStats.All) sum += stats.Get(stat);
            Rating = sum / PermanentStats.All.Length;
            TierIndex = TierFor(Rating);
            Changed?.Invoke(this, previousTier);
        }

        public int TierFor(float rating)
        {
            int index = 0;
            for (int i = 0; i < tiers.Length; i++)
                if (rating >= tiers[i].minRating) index = i;
            return index;
        }
    }
}
