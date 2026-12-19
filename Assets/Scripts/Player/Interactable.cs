using System.Collections.Generic;
using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>
    /// Something the player can use with E: a door, a person, later a shop counter or a mirror. Implement this on a
    /// component and register it with <see cref="Interactables"/> in OnEnable / OnDisable.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>Shown as "Press E to &lt;Prompt&gt;".</summary>
        string Prompt { get; }
        Vector3 InteractPosition { get; }
        /// <summary>How close (metres, measured flat) the player must be.</summary>
        float InteractRange { get; }
        bool CanInteract { get; }
        void Interact(PlayerInteractor player);
    }

    /// <summary>Every interactable in the scene, and which one the player would use.</summary>
    public static class Interactables
    {
        static readonly List<IInteractable> all = new List<IInteractable>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => all.Clear();

        public static void Register(IInteractable i) { if (!all.Contains(i)) all.Add(i); }
        public static void Unregister(IInteractable i) => all.Remove(i);

        /// <summary>
        /// The interactable in range of <paramref name="position"/> that the player most likely means: close, and
        /// preferably in front of them.
        /// </summary>
        public static IInteractable Best(Vector3 position, Vector3 forward)
        {
            IInteractable best = null;
            float bestScore = float.MaxValue;
            forward.y = 0f;
            forward.Normalize();
            foreach (var i in all)
            {
                if (!i.CanInteract) continue;
                var offset = i.InteractPosition - position;
                offset.y = 0f;
                float distance = offset.magnitude;
                if (distance > i.InteractRange) continue;
                float facing = distance > 0.01f ? Vector3.Dot(forward, offset / distance) : 1f;   // -1 behind .. 1 ahead
                float score = distance * (1.5f - 0.5f * facing);
                if (score < bestScore) { bestScore = score; best = i; }
            }
            return best;
        }
    }
}
