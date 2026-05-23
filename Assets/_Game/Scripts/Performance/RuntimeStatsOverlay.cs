using UnityEngine;

namespace Aviador.Performance
{
    /// <summary>
    /// Cheap FPS / frame-time overlay. Toggle visibility from a HUD button or
    /// the inspector. Lives outside gameplay so it never affects performance
    /// budgets when hidden.
    /// </summary>
    public sealed class RuntimeStatsOverlay : MonoBehaviour
    {
        [SerializeField] private bool show = true;
        [SerializeField] private float sampleInterval = 0.5f;
        [SerializeField] private int fontSize = 14;

        private float nextSampleTime;
        private int framesSinceLastSample;
        private float fps;
        private float frameTimeMs;
        private GUIStyle style;

        public void SetVisible(bool visible) => show = visible;
        public void Toggle() => show = !show;

        private void Update()
        {
            framesSinceLastSample++;
            if (Time.unscaledTime >= nextSampleTime)
            {
                float dt = sampleInterval;
                fps = framesSinceLastSample / dt;
                frameTimeMs = 1000f / Mathf.Max(fps, 0.0001f);
                framesSinceLastSample = 0;
                nextSampleTime = Time.unscaledTime + sampleInterval;
            }
        }

        private void OnGUI()
        {
            if (!show) return;
            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label) { fontSize = fontSize, normal = { textColor = Color.green } };
            }

            var rect = new Rect(Screen.width - 200, 10, 190, 46);
            GUI.Box(rect, GUIContent.none);
            GUI.Label(new Rect(rect.x + 8, rect.y + 4, rect.width - 16, 20), $"FPS: {fps:F1}", style);
            GUI.Label(new Rect(rect.x + 8, rect.y + 24, rect.width - 16, 20), $"Frame: {frameTimeMs:F2} ms", style);
        }
    }
}
