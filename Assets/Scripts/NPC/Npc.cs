using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>
    /// A person in town. Holds their <see cref="NpcDefinition"/> and applies its look; behaviours such as
    /// <see cref="NpcWanderer"/> are separate components on the same object, so more can be added without
    /// touching this one. Every live NPC is in <see cref="All"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public class Npc : MonoBehaviour
    {
        static readonly List<Npc> all = new List<Npc>();
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] NpcDefinition definition;
        [Tooltip("Renderers tinted with the definition's body colour.")]
        [SerializeField] Renderer[] bodyRenderers;
        [SerializeField] TMP_Text nameTag;

        public NpcDefinition Definition => definition;
        public string DisplayName => definition != null ? definition.displayName : name;
        public static IReadOnlyList<Npc> All => all;

        /// <summary>Raised after <see cref="Setup"/> gives this NPC a definition, for components that read it.</summary>
        public event Action<Npc> DefinitionChanged;

        void Awake()
        {
            if (definition != null) Apply();
        }

        void OnEnable() => all.Add(this);
        void OnDisable() => all.Remove(this);

        /// <summary>Make this NPC the person described by <paramref name="def"/>.</summary>
        public void Setup(NpcDefinition def)
        {
            definition = def;
            Apply();
            DefinitionChanged?.Invoke(this);
        }

        void Apply()
        {
            name = "NPC " + definition.displayName;
            var block = new MaterialPropertyBlock();
            foreach (var r in bodyRenderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(block);
                block.SetColor(BaseColor, definition.bodyColor);
                r.SetPropertyBlock(block);
            }
            if (nameTag != null) nameTag.text = definition.displayName;
        }
    }
}
