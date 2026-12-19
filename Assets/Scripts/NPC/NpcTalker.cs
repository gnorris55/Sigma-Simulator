using UnityEngine;
using UnityEngine.AI;

namespace SigmaSimulator
{
    /// <summary>
    /// Lets the player talk to an NPC with E. The NPC stops wandering, turns to face the player and says their next
    /// conversation from <see cref="NpcDefinition.conversations"/> (cycling through them), then carries on.
    /// </summary>
    [RequireComponent(typeof(Npc))]
    public class NpcTalker : MonoBehaviour, IInteractable
    {
        [SerializeField] float range = 2.5f;
        [SerializeField] float turnDegreesPerSecond = 360f;
        [Tooltip("Said by NPCs whose definition has no conversations.")]
        [SerializeField] string[] fallbackLines = { "Hey." };

        Npc npc;
        NpcWanderer wanderer;
        NavMeshAgent agent;
        Transform listener;
        int timesTalked;

        public bool IsTalking { get; private set; }
        public int TimesTalked => timesTalked;

        public string Prompt => "talk to " + npc.DisplayName;
        public Vector3 InteractPosition => transform.position;
        public float InteractRange => range;
        public bool CanInteract => isActiveAndEnabled && !IsTalking;

        void Awake()
        {
            npc = GetComponent<Npc>();
            wanderer = GetComponent<NpcWanderer>();
            agent = GetComponent<NavMeshAgent>();
        }

        void OnEnable() => Interactables.Register(this);

        void OnDisable()
        {
            Interactables.Unregister(this);
            if (IsTalking) EndConversation();
        }

        public void Interact(PlayerInteractor player)
        {
            var box = player.Dialogue;
            if (box == null) return;

            IsTalking = true;
            listener = player.transform;
            if (wanderer != null) wanderer.enabled = false;   // stops and clears its path
            if (agent != null) agent.updateRotation = false;

            var def = npc.Definition;
            string[] lines = fallbackLines;
            if (def != null && def.conversations != null && def.conversations.Length > 0)
                lines = def.conversations[timesTalked % def.conversations.Length].lines;
            timesTalked++;

            box.Show(npc.DisplayName, def != null ? def.bodyColor : Color.gray, lines, transform, EndConversation);
        }

        void EndConversation()
        {
            IsTalking = false;
            listener = null;
            if (agent != null) agent.updateRotation = true;
            if (wanderer != null) wanderer.enabled = true;
        }

        void Update()
        {
            if (!IsTalking || listener == null) return;
            var look = listener.position - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude < 0.0001f) return;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(look),
                turnDegreesPerSecond * Time.deltaTime);
        }
    }
}
