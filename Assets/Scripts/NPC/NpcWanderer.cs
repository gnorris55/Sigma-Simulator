using UnityEngine;
using UnityEngine.AI;

namespace SigmaSimulator
{
    /// <summary>
    /// Walks an NPC between random reachable spots in an area, standing around for a while at each one.
    /// Speed and idle times come from the NPC's <see cref="NpcDefinition"/>. Disable this component to take over
    /// the NPC with another behaviour (e.g. a conversation or a schedule).
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent), typeof(Npc))]
    public class NpcWanderer : MonoBehaviour
    {
        [Tooltip("Area (X/Z, metres) to pick destinations in. The spawner sets it to the town.")]
        [SerializeField] Rect area = new Rect(-78f, -48f, 156f, 96f);
        [SerializeField] float stuckSeconds = 4f;

        NavMeshAgent agent;
        Npc npc;
        float idleUntil;
        float stuckTime;
        bool walking;

        public bool IsWalking => walking;
        public Vector3 Destination => agent != null ? agent.destination : transform.position;

        public void SetArea(Rect value) => area = value;

        void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            npc = GetComponent<Npc>();
            npc.DefinitionChanged += _ => ApplyDefinition();
            ApplyDefinition();
        }

        void ApplyDefinition()
        {
            if (npc.Definition != null) agent.speed = npc.Definition.walkSpeed;
        }

        void OnEnable()
        {
            walking = false;
            idleUntil = Time.time + Random.Range(0f, 2f);   // don't all set off on the same frame
        }

        void OnDisable()
        {
            if (agent != null && agent.isOnNavMesh) agent.ResetPath();
        }

        void Update()
        {
            if (!agent.isOnNavMesh) return;

            if (!walking)
            {
                if (Time.time >= idleUntil) PickDestination();
                return;
            }

            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
            {
                Idle();
                return;
            }

            // Blocked (e.g. by the player or a crowd): give up on this spot after a while.
            stuckTime = agent.velocity.sqrMagnitude < 0.04f ? stuckTime + Time.deltaTime : 0f;
            if (stuckTime > stuckSeconds) Idle();
        }

        void Idle()
        {
            walking = false;
            stuckTime = 0f;
            agent.ResetPath();
            var idle = npc.Definition != null ? npc.Definition.idleSeconds : new Vector2(1f, 5f);
            idleUntil = Time.time + Random.Range(idle.x, idle.y);
        }

        void PickDestination()
        {
            var path = new NavMeshPath();
            for (int attempt = 0; attempt < 10; attempt++)
            {
                var guess = new Vector3(Random.Range(area.xMin, area.xMax), 0f, Random.Range(area.yMin, area.yMax));
                if (!NavMesh.SamplePosition(guess, out var hit, 4f, NavMesh.AllAreas)) continue;
                if (!agent.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete) continue;
                agent.SetPath(path);
                walking = true;
                stuckTime = 0f;
                return;
            }
            idleUntil = Time.time + 1f;   // nothing reachable this time: try again shortly
        }
    }
}
