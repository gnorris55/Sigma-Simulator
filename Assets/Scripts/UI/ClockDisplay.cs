using TMPro;
using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>Top-left HUD: "Day 1  08:00  Morning", plus a fast-forward marker while Q's speed-up is on.</summary>
    public class ClockDisplay : MonoBehaviour
    {
        [SerializeField] TMP_Text timeText;
        [SerializeField] TMP_Text fastText;

        void Update()
        {
            var clock = GameClock.Current;
            if (clock == null) return;
            timeText.text = $"Day {clock.Day}   {clock.TimeText}   <size=70%>{clock.Period}</size>";
            bool fast = clock.FastForward;
            if (fastText.gameObject.activeSelf != fast) fastText.gameObject.SetActive(fast);
            if (fast) fastText.text = $">> x{clock.FastForwardMultiplier:0}  (Q to stop)";
        }
    }
}
