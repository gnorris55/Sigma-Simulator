using UnityEngine;
using UnityEngine.Events;

namespace SigmaSimulator
{
    /// <summary>
    /// An interaction that takes time: the player holds still (they can still look around) while a progress bar
    /// fills, then <see cref="OnCompleted"/> runs. It can also cost in-game hours (a trading session, a work shift),
    /// which pass when it finishes. Pausing pauses it.
    /// Subclass and override <see cref="OnCompleted"/>, or wire <c>onCompleted</c> in the Inspector.
    /// </summary>
    public class TimedActivity : Interactable
    {
        [Header("Activity")]
        [Tooltip("Shown while it's happening, e.g. \"Bench pressing\".")]
        [SerializeField] string activityLabel = "Working";
        [Tooltip("Real seconds the progress bar takes.")]
        [Min(0f)] [SerializeField] float durationSeconds = 2.5f;
        [Tooltip("In-game hours that pass on top of normal time when it finishes (0 = none).")]
        [Min(0f)] [SerializeField] float gameHours;
        [SerializeField] bool lockMovement = true;
        [SerializeField] UnityEvent onCompleted = new UnityEvent();

        public string ActivityLabel => activityLabel;
        public float DurationSeconds => durationSeconds;
        public float GameHours => gameHours;
        public bool InProgress { get; private set; }
        /// <summary>The player doing it, while in progress.</summary>
        protected PlayerInteractor User { get; private set; }

        public override string Prompt => gameHours > 0f ? $"{prompt} ({FormatHours(gameHours)})" : prompt;
        public override bool CanInteract => base.CanInteract && !InProgress;

        protected override void OnInteract(PlayerInteractor player)
        {
            InProgress = true;
            User = player;
            OnStarted(player);
            player.StartActivity(activityLabel, durationSeconds, lockMovement, () =>
            {
                InProgress = false;
                User = null;
                if (gameHours > 0f && GameClock.Current != null) GameClock.Current.Advance(gameHours);
                OnCompleted(player);
                onCompleted.Invoke();
            }, () =>
            {
                InProgress = false;
                User = null;
                OnCancelled(player);
            });
        }

        protected virtual void OnStarted(PlayerInteractor player) { }
        /// <summary>Runs when the activity finishes.</summary>
        protected virtual void OnCompleted(PlayerInteractor player) { }
        protected virtual void OnCancelled(PlayerInteractor player) { }

        static string FormatHours(float h) =>
            h < 1f ? $"{Mathf.RoundToInt(h * 60f)} min" : Mathf.Approximately(h, 1f) ? "1 hour" : $"{h:0.#} hours";
    }
}
