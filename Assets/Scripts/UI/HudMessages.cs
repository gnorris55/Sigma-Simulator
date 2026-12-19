using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>
    /// Short messages that pop up in the middle of the screen, drift up and fade ("+1 Physique").
    /// Call <see cref="Show"/> from anywhere; each scene's HUD has one.
    /// </summary>
    public class HudMessages : MonoBehaviour
    {
        [Tooltip("Inactive TMP text to copy for each message.")]
        [SerializeField] TMP_Text template;
        [SerializeField] float seconds = 2f;
        [SerializeField] float riseDistance = 60f;
        [SerializeField] int maxShown = 4;

        static HudMessages instance;

        class Entry { public TMP_Text text; public float age; public Vector2 start; }
        readonly List<Entry> shown = new List<Entry>();

        /// <summary>The last message shown, for tests.</summary>
        public static string Last { get; private set; }

        void Awake()
        {
            instance = this;
            template.gameObject.SetActive(false);
        }

        void OnDestroy() { if (instance == this) instance = null; }

        public static void Show(string message, Color? color = null)
        {
            Last = message;
            if (instance != null) instance.Add(message, color ?? Color.white);
            else Debug.Log("[HudMessages] " + message);
        }

        void Add(string message, Color color)
        {
            if (shown.Count >= maxShown) { Destroy(shown[0].text.gameObject); shown.RemoveAt(0); }
            var t = Instantiate(template, template.transform.parent);
            t.gameObject.SetActive(true);
            t.text = message;
            t.color = color;
            // Push older messages up so they don't overlap.
            foreach (var e in shown) e.start += new Vector2(0f, template.rectTransform.rect.height);
            shown.Add(new Entry { text = t, age = 0f, start = template.rectTransform.anchoredPosition });
        }

        void Update()
        {
            for (int i = shown.Count - 1; i >= 0; i--)
            {
                var e = shown[i];
                e.age += Time.unscaledDeltaTime;
                float k = e.age / seconds;
                if (k >= 1f) { Destroy(e.text.gameObject); shown.RemoveAt(i); continue; }
                e.text.rectTransform.anchoredPosition = e.start + new Vector2(0f, riseDistance * k);
                var c = e.text.color; c.a = k < 0.7f ? 1f : 1f - (k - 0.7f) / 0.3f; e.text.color = c;
            }
        }
    }
}
