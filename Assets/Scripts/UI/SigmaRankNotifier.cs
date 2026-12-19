using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>Pops up "RANK UP: NORMIE" / "Rank down: Chud" through <see cref="HudMessages"/> when the Sigma tier changes.</summary>
    public class SigmaRankNotifier : MonoBehaviour
    {
        [SerializeField] SigmaRating rating;
        [SerializeField] Color rankDownColor = new Color(1f, 0.45f, 0.45f);

        void Start() { if (rating != null) rating.Changed += OnChanged; }
        void OnDestroy() { if (rating != null) rating.Changed -= OnChanged; }

        void OnChanged(SigmaRating r, int previousTier)
        {
            if (r.TierIndex == previousTier) return;
            if (r.TierIndex > previousTier) HudMessages.Show("RANK UP: " + r.Tier.name.ToUpperInvariant(), r.Tier.color);
            else HudMessages.Show("Rank down: " + r.Tier.name, rankDownColor);
        }
    }
}
