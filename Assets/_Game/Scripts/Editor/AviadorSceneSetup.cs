#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using Aviador.Aircraft;

namespace Aviador.EditorTools
{
    /// <summary>
    /// One-shot scaffolding utility. Builds the OceanArena_Prototype scene,
    /// PlayerAircraft prefab, MobileHUD prefab, and PlayerAircraftConfig asset
    /// deterministically from code. Run once via the menu after a fresh
    /// project import; safe to re-run (it overwrites in place).
    /// </summary>
    public static class AviadorSceneSetup
    {
        private const string GameRoot = "Assets/_Game";
        private const string ScenesDir = GameRoot + "/Scenes";
        private const string PrefabsAircraftDir = GameRoot + "/Prefabs/Aircraft";
        private const string PrefabsUIDir = GameRoot + "/Prefabs/UI";
        private const string ConfigsDir = GameRoot + "/ScriptableObjects/AircraftConfigs";
        private const string MaterialsDir = GameRoot + "/Materials";
        private const string InputDir = GameRoot + "/Input";

        private const string SceneAssetPath = ScenesDir + "/OceanArena_Prototype.unity";
        private const string PlayerPrefabPath = PrefabsAircraftDir + "/PlayerAircraft.prefab";
        private const string HudPrefabPath = PrefabsUIDir + "/MobileHUD.prefab";
        private const string ConfigAssetPath = ConfigsDir + "/PlayerAircraftConfig.asset";
        private const string OceanMatPath = MaterialsDir + "/Ocean.mat";
        private const string InputAssetPath = InputDir + "/AircraftControls.inputactions";

        [MenuItem("Tools/Aviador/Setup Scene (M0+M1)")]
        public static void RunSetup()
        {
            EnsureFolders();
            var config = CreateOrUpdateConfig();
            var oceanMat = CreateOrUpdateOceanMaterial();
            var inputAsset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputAssetPath);
            if (inputAsset == null)
            {
                Debug.LogError($"AircraftControls.inputactions not found at {InputAssetPath}. Re-import the project so Unity creates a sub-asset for it, then re-run this setup.");
                return;
            }

            var hudPrefab = AviadorHudPrefabBuilder.CreateOrUpdateHudPrefab(HudPrefabPath, inputAsset);
            var playerPrefab = AviadorPlayerPrefabBuilder.CreateOrUpdatePlayerPrefab(PlayerPrefabPath, config, inputAsset);
            AviadorSceneBuilder.CreateOrUpdateScene(SceneAssetPath, playerPrefab, hudPrefab, oceanMat);

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(SceneAssetPath, true) };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Aviador] Scene setup complete. Open " + SceneAssetPath);
        }

        private static void EnsureFolders()
        {
            string[] dirs =
            {
                ScenesDir, PrefabsAircraftDir, PrefabsUIDir, ConfigsDir, MaterialsDir, InputDir
            };
            foreach (var d in dirs)
            {
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            }
            AssetDatabase.Refresh();
        }

        private static AircraftConfig CreateOrUpdateConfig()
        {
            var existing = AssetDatabase.LoadAssetAtPath<AircraftConfig>(ConfigAssetPath);
            if (existing == null)
            {
                existing = ScriptableObject.CreateInstance<AircraftConfig>();
                AssetDatabase.CreateAsset(existing, ConfigAssetPath);
            }

            existing.mass = 1500f;
            existing.angularDamping = 1.5f;
            existing.maxThrust = 30000f;
            existing.dragCoefficient = 0.04f;
            existing.liftCoefficient = 1.2f;
            existing.sideSlipDrag = 2.5f;
            existing.forwardDragMultiplier = 1.0f;
            existing.verticalDragMultiplier = 0.5f;
            existing.pitchPower = 9000f;
            existing.yawPower = 2500f;
            existing.rollPower = 13000f;
            existing.minControlSpeed = 20f;
            existing.fullControlSpeed = 120f;
            EditorUtility.SetDirty(existing);
            return existing;
        }

        private static Material CreateOrUpdateOceanMaterial()
        {
            var existing = AssetDatabase.LoadAssetAtPath<Material>(OceanMatPath);
            if (existing == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                existing = new Material(shader) { name = "Ocean" };
                AssetDatabase.CreateAsset(existing, OceanMatPath);
            }

            existing.color = new Color(0.05f, 0.18f, 0.32f, 1f);
            if (existing.HasProperty("_Smoothness")) existing.SetFloat("_Smoothness", 0.85f);
            if (existing.HasProperty("_Metallic")) existing.SetFloat("_Metallic", 0f);
            EditorUtility.SetDirty(existing);
            return existing;
        }
    }
}
#endif
