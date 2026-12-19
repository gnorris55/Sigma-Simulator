using UnityEngine;
using UnityEngine.Events;

namespace SigmaSimulator
{
    /// <summary>
    /// Base class for anything the player uses with E. Handles the prompt, reach, an optional cooldown and
    /// registration; subclasses only say what happens in <see cref="OnInteract"/>.
    ///
    /// Building blocks:
    ///   <see cref="SimpleInteractable"/>  instant; wire <c>onInteracted</c> in the Inspector, no code needed.
    ///   <see cref="TimedActivity"/>       takes a few seconds with a progress bar (bench press, shower, shift...).
    ///   <see cref="StatTrainer"/>         a timed activity that raises a permanent stat.
    /// Things with their own logic (Door, NpcTalker) can implement <see cref="IInteractable"/> directly instead.
    /// </summary>
    public abstract class Interactable : MonoBehaviour, IInteractable
    {
        [Header("Interaction")]
        [Tooltip("Shown as \"Press E to <prompt>\".")]
        [SerializeField] protected string prompt = "use";
        [Tooltip("How close (metres, measured flat) the player must be.")]
        [SerializeField] float range = 2f;
        [Tooltip("Where reach is measured from. Defaults to this object.")]
        [SerializeField] Transform interactPoint;
        [Tooltip("Seconds before it can be used again (0 = straight away).")]
        [SerializeField] float cooldownSeconds;
        [Tooltip("Runs every time the player uses this, after the built-in behaviour starts.")]
        [SerializeField] UnityEvent onInteracted = new UnityEvent();

        float readyAt;

        public virtual string Prompt => prompt;
        public Vector3 InteractPosition => interactPoint != null ? interactPoint.position : transform.position;
        public float InteractRange => range;
        public virtual bool CanInteract => isActiveAndEnabled && Time.time >= readyAt;
        public UnityEvent OnInteracted => onInteracted;

        protected virtual void OnEnable() => Interactables.Register(this);
        protected virtual void OnDisable() => Interactables.Unregister(this);

        public void Interact(PlayerInteractor player)
        {
            if (!CanInteract) return;
            readyAt = Time.time + cooldownSeconds;
            OnInteract(player);
            onInteracted.Invoke();
        }

        /// <summary>What this thing does when used.</summary>
        protected abstract void OnInteract(PlayerInteractor player);

        protected virtual void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(InteractPosition, range);
        }
    }
}
