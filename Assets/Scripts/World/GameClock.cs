using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SigmaSimulator
{
    public enum DayPeriod { Morning, Afternoon, Evening, Night }

    /// <summary>
    /// In-game time: day number and hour (0-24). Runs on game time, so it stops while paused. Q toggles fast-forward
    /// for testing. Lives in the Gameplay prefab, is carried through doors and saved. <see cref="Current"/> is the
    /// clock of the loaded scene.
    /// </summary>
    public class GameClock : MonoBehaviour
    {
        [Tooltip("Hour a new game starts at.")]
        [Range(0f, 24f)] [SerializeField] float startHour = 8f;
        [Tooltip("In-game minutes that pass per real second at normal speed (1 = a 24-minute day).")]
        [SerializeField] float gameMinutesPerSecond = 1f;
        [Tooltip("How much faster time runs while fast-forward (Q) is on.")]
        [SerializeField] float fastForwardMultiplier = 60f;

        [Header("Day periods (start hours, from the design doc's morning / afternoon / evening / night)")]
        [SerializeField] float morningStarts = 6f;
        [SerializeField] float afternoonStarts = 12f;
        [SerializeField] float eveningStarts = 17f;
        [SerializeField] float nightStarts = 21f;

        public static GameClock Current { get; private set; }

        public int Day { get; private set; } = 1;
        /// <summary>Hours since midnight, 0 to just under 24.</summary>
        public float Hours { get; private set; }
        public bool FastForward { get; private set; }
        public float FastForwardMultiplier => fastForwardMultiplier;
        public float Speed => gameMinutesPerSecond * (FastForward ? fastForwardMultiplier : 1f);

        public DayPeriod Period =>
            Hours >= nightStarts || Hours < morningStarts ? DayPeriod.Night
            : Hours >= eveningStarts ? DayPeriod.Evening
            : Hours >= afternoonStarts ? DayPeriod.Afternoon
            : DayPeriod.Morning;

        /// <summary>"08:05".</summary>
        public string TimeText
        {
            get
            {
                int minutes = Mathf.FloorToInt(Hours * 60f);
                return $"{minutes / 60:00}:{minutes % 60:00}";
            }
        }

        /// <summary>Raised when a new day starts (after midnight).</summary>
        public event Action<int> NewDay;
        /// <summary>Raised when fast-forward is switched on or off.</summary>
        public event Action<bool> FastForwardChanged;

        void Awake()
        {
            Current = this;
            Hours = startHour;
        }

        void OnDestroy() { if (Current == this) Current = null; }

        void Update()
        {
            if (!PauseMenu.GamePaused && Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
                SetFastForward(!FastForward);
            Advance(Time.deltaTime * Speed / 60f);
        }

        public void SetFastForward(bool on)
        {
            if (FastForward == on) return;
            FastForward = on;
            FastForwardChanged?.Invoke(on);
        }

        /// <summary>Move time on by some hours (e.g. sleeping, a work shift).</summary>
        public void Advance(float hours)
        {
            if (hours <= 0f) return;
            int hourBefore = Mathf.FloorToInt(Hours);
            Hours += hours;
            int crossed = Mathf.FloorToInt(Hours) - hourBefore;   // whole hours ticked over, e.g. 9 when sleeping
            while (Hours >= 24f)
            {
                Hours -= 24f;
                Day++;
                NewDay?.Invoke(Day);
            }
            for (int i = 0; i < crossed; i++) HourPassed?.Invoke();
        }

        /// <summary>Raised once for every whole hour the clock ticks over (several times in a row when sleeping).</summary>
        public event Action HourPassed;

        /// <summary>Move time forward to the next time the clock reads <paramref name="hour"/> (e.g. sleeping until 07:00).</summary>
        public void SkipTo(float hour)
        {
            float hours = Mathf.Repeat(hour - Hours, 24f);
            Advance(hours > 0.001f ? hours : 24f);
        }

        /// <summary>Set the time directly, e.g. when loading a save.</summary>
        public void Set(int day, float hours)
        {
            Day = Mathf.Max(1, day);
            Hours = Mathf.Repeat(hours, 24f);
        }
    }
}
