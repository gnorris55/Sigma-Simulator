using System.Collections;
using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>
    /// Sleep: the screen fades to black, the clock skips to the next morning's wake-up time, the game saves, and the
    /// screen fades back in. Sleeping before the wake-up hour (e.g. at 02:00) wakes you the same morning.
    /// </summary>
    public class Bed : TimedActivity
    {
        [Header("Sleep")]
        [Range(0f, 24f)] [SerializeField] float wakeUpHour = 7f;
        [SerializeField] float fadeInSeconds = 1.2f;
        [SerializeField] bool saveOnWake = true;

        /// <summary>The save file written on the last wake-up, for tests.</summary>
        public string LastSavePath { get; private set; }

        void Update()
        {
            // Darken the screen as the "Sleeping" bar fills.
            if (InProgress && User != null) ScreenFade.SetAlpha(User.ActivityProgress);
        }

        protected override void OnCancelled(PlayerInteractor player) => ScreenFade.SetAlpha(0f);

        protected override void OnCompleted(PlayerInteractor player)
        {
            ScreenFade.SetAlpha(1f);
            var clock = GameClock.Current;
            if (clock != null) clock.SkipTo(wakeUpHour);
            if (saveOnWake)
            {
                var session = FindAnyObjectByType<GameSession>();
                if (session != null) LastSavePath = session.SaveGame();
            }
            string when = clock != null ? $"Day {clock.Day}, {clock.TimeText}" : "Morning";
            HudMessages.Show(saveOnWake ? when + "  ·  Game saved" : when);
            StartCoroutine(FadeIn());
        }

        IEnumerator FadeIn()
        {
            yield return new WaitForSeconds(0.4f);
            for (float t = 0f; t < fadeInSeconds; t += Time.deltaTime)
            {
                ScreenFade.SetAlpha(1f - t / fadeInSeconds);
                yield return null;
            }
            ScreenFade.SetAlpha(0f);
        }
    }
}
