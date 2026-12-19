using System.Collections.Generic;
using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>A named place where the player appears after walking through a door, e.g. "Gym_Outside".</summary>
    public class SpawnPoint : MonoBehaviour
    {
        [SerializeField] string id;

        public string Id => id;

        public static SpawnPoint Find(string spawnId)
        {
            foreach (var s in FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None))
                if (s.id == spawnId) return s;
            return null;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.9f, 0.4f);
            Gizmos.DrawLine(transform.position + Vector3.up * 0.9f, transform.position + Vector3.up * 0.9f + transform.forward);
        }
    }
}
