using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace SigmaSimulator
{
    /// <summary>
    /// Puts NPCs into the scene when it starts: <see cref="copies"/> of each definition at random walkable spots in
    /// <see cref="area"/>, away from the player. To add a person, create an NPC asset
    /// (Create > Sigma Simulator > NPC) and add it to <see cref="definitions"/>.
    /// </summary>
    public class NpcSpawner : MonoBehaviour
    {
        [SerializeField] Npc npcPrefab;
        [SerializeField] NpcDefinition[] definitions;
        [Min(1)] [SerializeField] int copies = 1;
        [Tooltip("X/Z rectangle (metres) to spawn and wander in.")]
        [SerializeField] Rect area = new Rect(-78f, -48f, 156f, 96f);
        [SerializeField] float minDistanceFromPlayer = 8f;

        readonly List<Npc> spawned = new List<Npc>();
        public IReadOnlyList<Npc> Spawned => spawned;

        void Start()
        {
            var player = GameObject.FindWithTag("Player");
            foreach (var def in definitions)
            {
                if (def == null) continue;
                for (int i = 0; i < copies; i++)
                {
                    if (!TryFindSpot(player, out var position)) continue;
                    var npc = Instantiate(npcPrefab, position, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), transform);
                    npc.Setup(def);
                    var wanderer = npc.GetComponent<NpcWanderer>();
                    if (wanderer != null) wanderer.SetArea(area);
                    spawned.Add(npc);
                }
            }
        }

        bool TryFindSpot(GameObject player, out Vector3 position)
        {
            for (int attempt = 0; attempt < 30; attempt++)
            {
                var guess = new Vector3(Random.Range(area.xMin, area.xMax), 0f, Random.Range(area.yMin, area.yMax));
                if (!NavMesh.SamplePosition(guess, out var hit, 3f, NavMesh.AllAreas)) continue;
                if (player != null && Vector3.Distance(hit.position, player.transform.position) < minDistanceFromPlayer) continue;
                position = hit.position;
                return true;
            }
            position = default;
            return false;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(new Vector3(area.center.x, 0f, area.center.y), new Vector3(area.width, 0.1f, area.height));
        }
    }
}
