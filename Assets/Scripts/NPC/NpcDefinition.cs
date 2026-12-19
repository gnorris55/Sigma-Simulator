using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>
    /// Who an NPC is. One asset per person in Assets/Data/NPCs. Add new attributes here (personality, stats,
    /// schedule, dialogue, favourite venue...): every NPC built from this definition can read them through
    /// <see cref="Npc.Definition"/>, and new behaviours can live in their own components next to <see cref="Npc"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "Sigma Simulator/NPC", fileName = "Npc")]
    public class NpcDefinition : ScriptableObject
    {
        [Header("Identity")]
        public string displayName = "Townsperson";
        public Color bodyColor = new Color(0.6f, 0.6f, 0.6f);

        [Header("Wandering")]
        [Tooltip("Metres per second. The player walks at 3 and runs at 6.")]
        [Min(0.1f)] public float walkSpeed = 1.4f;
        [Tooltip("Seconds to stand around after reaching a spot (random between x and y).")]
        public Vector2 idleSeconds = new Vector2(1f, 5f);

        [Header("Talking")]
        [Tooltip("Each time the player talks to this person (E), they say the next conversation, cycling round.")]
        public NpcConversation[] conversations = new NpcConversation[0];

        /// <summary>Stable id for saves and lookups: the asset's name.</summary>
        public string Id => name;
    }

    /// <summary>A few lines an NPC says in one go, one per press of E.</summary>
    [System.Serializable]
    public class NpcConversation
    {
        [TextArea(1, 3)] public string[] lines = new string[0];
    }
}
