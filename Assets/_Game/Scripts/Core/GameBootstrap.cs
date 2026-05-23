using UnityEngine;

namespace Aviador.Core
{
    /// <summary>
    /// Single source of truth for runtime quality knobs that must be set before
    /// any other gameplay system spins up. Place exactly one instance in the
    /// scene root; the high negative execution order guarantees Awake runs first.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class GameBootstrap : MonoBehaviour
    {
        [Tooltip("Target frame rate for the application. Section 18 of the plan: 30 FPS first, then optimize toward 60.")]
        [SerializeField] private int targetFrameRate = 30;

        private void Awake()
        {
            Application.targetFrameRate = targetFrameRate;
            QualitySettings.vSyncCount = 0;
            DontDestroyOnLoad(gameObject);
        }
    }
}
