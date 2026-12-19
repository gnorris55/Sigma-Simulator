using UnityEngine;

namespace SigmaSimulator
{
    /// <summary>
    /// Lights the town by the <see cref="GameClock"/>: the sun rises around 06:00, is overhead at noon and sets around
    /// 18:00; at night a dim blue moonlight takes over, the sky darkens and the ambient light drops.
    /// Put one in an outdoor scene with the sun (a directional light). Interiors keep their own lighting.
    /// </summary>
    public class DayNightCycle : MonoBehaviour
    {
        [SerializeField] Light sun;
        [Tooltip("Optional dim light from the opposite side so nights aren't pitch black.")]
        [SerializeField] Light moon;
        [Tooltip("Compass direction the sun travels along (degrees).")]
        [SerializeField] float sunYaw = -30f;

        [Header("Day length")]
        [Range(0f, 24f)] [SerializeField] float sunriseHour = 6f;
        [Range(0f, 24f)] [SerializeField] float sunsetHour = 20f;
        [Tooltip("How long light lingers after sunset / before sunrise (0 = abrupt, 0.3 = about an hour).")]
        [Range(0f, 0.5f)] [SerializeField] float twilight = 0.25f;

        [Header("Sun")]
        [SerializeField] float sunMaxIntensity = 1.3f;
        [SerializeField] Color noonColor = new Color(1f, 0.96f, 0.88f);
        [SerializeField] Color horizonColor = new Color(1f, 0.55f, 0.3f);

        [Header("Moon")]
        [SerializeField] float moonMaxIntensity = 0.25f;
        [SerializeField] Color moonColor = new Color(0.55f, 0.65f, 1f);

        [Header("Ambient and sky")]
        [SerializeField] Color dayAmbient = new Color(0.62f, 0.66f, 0.72f);
        [SerializeField] Color duskAmbient = new Color(0.45f, 0.35f, 0.35f);
        [SerializeField] Color nightAmbient = new Color(0.09f, 0.11f, 0.2f);
        [SerializeField] float daySkyExposure = 1.3f;
        [SerializeField] float nightSkyExposure = 0.25f;

        Material sky;
        static readonly int Exposure = Shader.PropertyToID("_Exposure");

        /// <summary>0 at night, 1 in full daylight.</summary>
        public float Daylight { get; private set; }

        void Awake()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            if (sun != null) RenderSettings.sun = sun;
            // Work on a copy of the sky material so the asset on disk is never changed.
            if (RenderSettings.skybox != null && RenderSettings.skybox.HasProperty(Exposure))
            {
                sky = new Material(RenderSettings.skybox);
                RenderSettings.skybox = sky;
            }
        }

        void OnDestroy()
        {
            if (sky != null) Destroy(sky);
        }

        void LateUpdate()
        {
            var clock = GameClock.Current;
            if (clock == null || sun == null) return;
            Apply(clock.Hours);
        }

        /// <summary>Light the scene for an hour of the day (0-24).</summary>
        public void Apply(float hours)
        {
            // Sunrise -> 0 degrees (horizon), midday -> 90, sunset -> 180; the night half spreads over the remaining hours.
            float dayLength = Mathf.Clamp(sunsetHour - sunriseHour, 1f, 23f);
            float sinceRise = Mathf.Repeat(hours - sunriseHour, 24f);
            float angle = sinceRise <= dayLength
                ? sinceRise / dayLength * 180f
                : 180f + (sinceRise - dayLength) / (24f - dayLength) * 180f;
            sun.transform.rotation = Quaternion.Euler(angle, sunYaw, 0f);
            float elevation = Mathf.Sin(angle * Mathf.Deg2Rad);          // -1 .. 1
            Daylight = Mathf.Clamp01((elevation + twilight) / (0.3f + twilight));   // twilight lingers after sunset

            float lowSun = 1f - Mathf.Clamp01(elevation / 0.35f);       // 1 near the horizon
            sun.intensity = sunMaxIntensity * Daylight;
            sun.color = Color.Lerp(noonColor, horizonColor, lowSun);
            sun.enabled = Daylight > 0.001f;

            if (moon != null)
            {
                moon.transform.rotation = Quaternion.Euler(angle + 180f, sunYaw + 20f, 0f);
                moon.intensity = moonMaxIntensity * (1f - Daylight);
                moon.color = moonColor;
                moon.enabled = moon.intensity > 0.001f;
            }

            var lit = Color.Lerp(duskAmbient, dayAmbient, Mathf.Clamp01(elevation / 0.35f));
            RenderSettings.ambientLight = Color.Lerp(nightAmbient, lit, Daylight);
            if (sky != null) sky.SetFloat(Exposure, Mathf.Lerp(nightSkyExposure, daySkyExposure, Daylight));
        }
    }
}
