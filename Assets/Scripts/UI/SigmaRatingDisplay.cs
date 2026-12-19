using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SigmaSimulator
{
    /// <summary>
    /// Shows the Sigma rating: "SIGMA RATING 4.5", the tier name in its colour, a bar showing progress to the next
    /// tier and "Next: Normie at 10". Lives at the top of the phone's Stats app; refreshes whenever it's shown.
    /// Rank-change pop-ups are <see cref="SigmaRankNotifier"/>'s job, since this is hidden most of the time.
    /// </summary>
    public class SigmaRatingDisplay : MonoBehaviour
    {
        [SerializeField] SigmaRating rating;
        [SerializeField] TMP_Text ratingText;
        [SerializeField] TMP_Text tierText;
        [Tooltip("Bar fill; stretches from the left (anchorMax.x = progress).")]
        [SerializeField] Image barFill;
        [SerializeField] TMP_Text nextText;

        void OnEnable()
        {
            if (rating == null) return;
            rating.Changed += OnChanged;
            Refresh();
        }

        void OnDisable()
        {
            if (rating != null) rating.Changed -= OnChanged;
        }

        void OnChanged(SigmaRating r, int previousTier) => Refresh();

        void Refresh()
        {
            ratingText.text = "SIGMA RATING  " + rating.Rating.ToString("0.0");
            tierText.text = rating.Tier.name.ToUpperInvariant();
            tierText.color = rating.Tier.color;
            barFill.rectTransform.anchorMax = new Vector2(rating.ProgressInTier, 1f);
            barFill.color = rating.Tier.color;
            if (nextText != null)
                nextText.text = rating.IsTopTier ? "Top tier" : "Next: " + rating.NextTier.name + " at " + rating.NextTier.minRating.ToString("0");
        }
    }
}
