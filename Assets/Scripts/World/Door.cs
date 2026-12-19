using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>
    /// A door into another scene. Stand within <see cref="UseDistance"/> and press E to go through;
    /// you arrive at the target scene's <see cref="SpawnPoint"/> with your stats carried over.
    /// </summary>
    public class Door : MonoBehaviour, IInteractable
    {
        public const float UseDistance = 2.5f;

        [Tooltip("Scene to load, e.g. Interior_Gym or SampleScene.")]
        [SerializeField] string targetScene;
        [Tooltip("Id of the SpawnPoint in the target scene to arrive at.")]
        [SerializeField] string targetSpawn;
        [Tooltip("Shown as \"Press E to <prompt>\".")]
        [SerializeField] string prompt = "enter";

        public string TargetScene => targetScene;
        public string TargetSpawn => targetSpawn;

        public string Prompt => prompt;
        public Vector3 InteractPosition => transform.position;
        public float InteractRange => UseDistance;
        public bool CanInteract => isActiveAndEnabled;
        public void Interact(PlayerInteractor player) => Use();

        void OnEnable() => Interactables.Register(this);
        void OnDisable() => Interactables.Unregister(this);

        public void Use()
        {
            var session = FindAnyObjectByType<GameSession>();
            if (session != null) session.TravelTo(targetScene, targetSpawn);
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, UseDistance);
        }
    }
}
