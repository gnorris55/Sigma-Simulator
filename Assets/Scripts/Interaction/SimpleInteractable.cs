using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>
    /// An instant interaction with no code of its own: set the prompt, then hook up "On Interacted" in the Inspector
    /// (play a sound, toggle a light, open a door...). Optionally shows a message.
    /// </summary>
    public class SimpleInteractable : Interactable
    {
        [Tooltip("Optional message shown on screen when used.")]
        [SerializeField] string message;

        protected override void OnInteract(PlayerInteractor player)
        {
            if (!string.IsNullOrEmpty(message)) HudMessages.Show(message);
        }
    }
}
