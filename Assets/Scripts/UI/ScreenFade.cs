using UnityEngine;
using UnityEngine.UI;

namespace SigmaSimulator
{
    /// <summary>A full-screen black overlay for sleeping and other transitions. <see cref="SetAlpha"/> from anywhere.</summary>
    [RequireComponent(typeof(Image))]
    public class ScreenFade : MonoBehaviour
    {
        static ScreenFade instance;
        Image image;

        public static float Alpha => instance != null ? instance.image.color.a : 0f;

        void Awake()
        {
            instance = this;
            image = GetComponent<Image>();
            image.raycastTarget = false;
            Apply(0f);
        }

        void OnDestroy() { if (instance == this) instance = null; }

        public static void SetAlpha(float alpha) { if (instance != null) instance.Apply(alpha); }

        void Apply(float alpha)
        {
            var c = image.color; c.a = Mathf.Clamp01(alpha); image.color = c;
            image.enabled = c.a > 0.001f;
        }
    }
}
