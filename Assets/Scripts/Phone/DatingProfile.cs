using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>Someone on Tender. Their pickiness and your Facial attractiveness decide whether a like becomes a match.</summary>
    [CreateAssetMenu(menuName = "Sigma Simulator/Dating Profile", fileName = "Profile")]
    public class DatingProfile : ScriptableObject
    {
        public string displayName = "New Person";
        public int age = 25;
        public int distanceKm = 2;
        public string job = "";
        [TextArea(2, 4)] public string bio = "";
        [Tooltip("Shown as a line of tags, e.g. \"Climbing · Podcasts · Spicy food\".")]
        public string interests = "";
        public Color photoColor = new Color(0.55f, 0.45f, 0.85f);
        [Tooltip("0-100. Your Facial attractiveness at this level gives a 50% chance of a match; each 10 points above or below moves it by 25%.")]
        [Range(0, 100)] public int pickiness = 30;

        /// <summary>Id stored in saves: the asset's name.</summary>
        public string Id => name;

        public string Initials
        {
            get
            {
                var parts = displayName.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 0) return "?";
                return parts.Length == 1 ? parts[0].Substring(0, 1).ToUpperInvariant()
                    : (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpperInvariant();
            }
        }

        /// <summary>Chance (0.02-0.98) that this person likes you back.</summary>
        public float MatchChance(int facialAttractiveness) =>
            Mathf.Clamp(0.5f + (facialAttractiveness - pickiness) / 40f, 0.02f, 0.98f);
    }
}
