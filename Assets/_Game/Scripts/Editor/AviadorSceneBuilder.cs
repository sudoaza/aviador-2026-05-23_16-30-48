#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Aviador.Core;

namespace Aviador.EditorTools
{
    public static class AviadorSceneBuilder
    {
        public static void CreateOrUpdateScene(string scenePath, GameObject playerPrefab, GameObject hudPrefab, Material oceanMat)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            BuildLight();
            BuildOcean(oceanMat);
            BuildSpawnAndManagers();
            BuildMainCamera();

            if (playerPrefab != null)
            {
                var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
                player.transform.position = new Vector3(0f, 200f, 0f);
                player.transform.rotation = Quaternion.identity;
                if (player.TryGetComponent<Rigidbody>(out var rb))
                {
                    rb.linearVelocity = new Vector3(0f, 0f, 60f);
                }
            }

            if (hudPrefab != null)
            {
                var hud = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab);
                hud.name = "MobileHUD";
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void BuildLight()
        {
            var go = new GameObject("Directional Light");
            go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.96f, 0.88f);
            light.intensity = 1.1f;
            light.shadows = LightShadows.Soft;
        }

        private static void BuildOcean(Material oceanMat)
        {
            var ocean = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ocean.name = "Ocean";
            ocean.transform.position = Vector3.zero;
            ocean.transform.localScale = new Vector3(600f, 1f, 600f);
            if (oceanMat != null)
            {
                var renderer = ocean.GetComponent<Renderer>();
                renderer.sharedMaterial = oceanMat;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            ocean.GetComponent<MeshCollider>().sharedMaterial = null;
            ocean.layer = 0;
        }

        private static void BuildSpawnAndManagers()
        {
            var spawn = new GameObject("PlayerSpawn");
            spawn.transform.position = new Vector3(0f, 200f, 0f);

            var managers = new GameObject("__Managers");
            managers.AddComponent<GameBootstrap>();
        }

        private static void BuildMainCamera()
        {
            var existing = Camera.main;
            if (existing != null) Object.DestroyImmediate(existing.gameObject);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 220f, -30f);
            camGo.transform.rotation = Quaternion.Euler(10f, 0f, 0f);

            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.backgroundColor = new Color(0.45f, 0.65f, 0.85f);
            cam.fieldOfView = 65f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 8000f;

            camGo.AddComponent<AudioListener>();
        }
    }
}
#endif
