using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>The phone's buttons. Keyboard: arrows, Enter, Backspace. Gamepad: D-pad, South (A), East (B).</summary>
    public enum PhoneButton { Up, Down, Left, Right, Select, Back }

    /// <summary>Base class for an app on the phone. The app's GameObject is its screen; it's active only while open.</summary>
    public abstract class PhoneApp : MonoBehaviour
    {
        [SerializeField] string appName = "App";
        [SerializeField] Color iconColor = Color.gray;
        [Tooltip("A short symbol or letter drawn on the home screen icon.")]
        [SerializeField] string iconGlyph = "?";

        public string AppName => appName;
        public Color IconColor => iconColor;
        public string IconGlyph => iconGlyph;

        public virtual void Open() => gameObject.SetActive(true);
        public virtual void Close() => gameObject.SetActive(false);

        /// <summary>Handle a phone button. Return false for Back when the app has nothing to go back to: the phone returns home.</summary>
        public abstract bool Handle(PhoneButton button);
    }
}
