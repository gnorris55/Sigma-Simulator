using System;
using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>The permanent stats from the design doc. They carry over between days.</summary>
    public enum PermanentStat
    {
        Physique,             // Improves performance in gym challenges.
        FacialAttractiveness, // Influences first impressions and dating app matches.
        Style,                // Increases the impression you make with a well-chosen outfit.
        Charisma,             // Helps you hold a group's attention at the club.
        Intelligence,         // Helps you spot bad advice before buying another course.
        Dancing,              // Gives you more time to hit each beat on the dance floor.
        Confidence,           // Makes it easier to approach someone or try again after rejection.
        SocialSkills,         // Helps you read body language and notice when to change the subject.
    }

    /// <summary>
    /// Holds the character's permanent stats. Each is a whole number from <see cref="Min"/> to <see cref="Max"/>.
    /// Raise or lower them with <see cref="Increase"/> and <see cref="Decrease"/>; listen to <see cref="Changed"/>.
    /// </summary>
    public class PermanentStats : MonoBehaviour
    {
        public const int Min = 0;
        public const int Max = 100;

        static readonly PermanentStat[] all = (PermanentStat[])Enum.GetValues(typeof(PermanentStat));
        public static PermanentStat[] All => all;

        [Tooltip("Starting value for every stat.")]
        [SerializeField, Range(Min, Max)] int startingValue = 0;

        [Tooltip("Current values, in the order of the PermanentStat list.")]
        [SerializeField] int[] values;

        /// <summary>Raised after any stat changes: the stat and its new value.</summary>
        public event Action<PermanentStat, int> Changed;

        void Awake() => EnsureValues();

        void OnValidate()
        {
            EnsureValues();
            for (int i = 0; i < values.Length; i++) values[i] = Mathf.Clamp(values[i], Min, Max);
        }

        void EnsureValues()
        {
            if (values != null && values.Length == all.Length) return;
            var old = values;
            values = new int[all.Length];
            for (int i = 0; i < values.Length; i++)
                values[i] = old != null && i < old.Length ? old[i] : startingValue;
        }

        public int Get(PermanentStat stat)
        {
            EnsureValues();
            return values[(int)stat];
        }

        public void Set(PermanentStat stat, int value)
        {
            EnsureValues();
            value = Mathf.Clamp(value, Min, Max);
            if (values[(int)stat] == value) return;
            values[(int)stat] = value;
            Changed?.Invoke(stat, value);
        }

        public void Increase(PermanentStat stat, int amount = 1) => Set(stat, Get(stat) + amount);
        public void Decrease(PermanentStat stat, int amount = 1) => Set(stat, Get(stat) - amount);

        /// <summary>Name shown to the player, e.g. "Facial attractiveness".</summary>
        public static string DisplayName(PermanentStat stat) => stat switch
        {
            PermanentStat.FacialAttractiveness => "Facial attractiveness",
            PermanentStat.SocialSkills => "Social skills",
            _ => stat.ToString(),
        };
    }
}
