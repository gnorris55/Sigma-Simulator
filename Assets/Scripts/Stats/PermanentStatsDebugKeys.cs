using UnityEngine;
using UnityEngine.InputSystem;

namespace SigmaSimulator
{
    /// <summary>
    /// Temporary test controls until gameplay changes the stats:
    /// number keys 1-8 raise a stat by one, Alt + 1-8 lower it by one (in the order shown on screen).
    /// </summary>
    [RequireComponent(typeof(PermanentStats))]
    public class PermanentStatsDebugKeys : MonoBehaviour
    {
        static readonly Key[] keys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8 };

        PermanentStats stats;

        void Awake() => stats = GetComponent<PermanentStats>();

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            bool lower = keyboard.altKey.isPressed;
            for (int i = 0; i < keys.Length && i < PermanentStats.All.Length; i++)
            {
                if (!keyboard[keys[i]].wasPressedThisFrame) continue;
                var stat = PermanentStats.All[i];
                if (lower) stats.Decrease(stat); else stats.Increase(stat);
            }
        }
    }
}
