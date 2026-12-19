using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>A person in the phone's contacts. The design doc wants the same people to recur across the town.</summary>
    [CreateAssetMenu(menuName = "Sigma Simulator/Contact", fileName = "Contact")]
    public class Contact : ScriptableObject
    {
        public string displayName = "New Contact";
        public string phoneNumber = "555-0100";
        [TextArea(2, 5)] public string note;
        public Color avatarColor = new Color(0.35f, 0.55f, 0.9f);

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
    }
}
