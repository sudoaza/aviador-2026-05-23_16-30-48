#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using Aviador.Aircraft;

namespace Aviador.EditorTools
{
    public static class AviadorPlayerPrefabBuilder
    {
        public static GameObject CreateOrUpdatePlayerPrefab(string prefabPath, AircraftConfig config, InputActionAsset inputAsset)
        {
            var root = new GameObject("PlayerAircraft");
            try
            {
                root.layer = 0;

                var rb = root.AddComponent<Rigidbody>();
                rb.mass = 1500f;
                rb.useGravity = true;
                rb.linearDamping = 0f;
                rb.angularDamping = 1.5f;
                rb.interpolation = RigidbodyInterpolation.Interpolate;
                rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

                var col = root.AddComponent<BoxCollider>();
                col.size = new Vector3(8f, 1.5f, 6f);
                col.center = new Vector3(0f, 0f, 0f);

                BuildVisual(root.transform);
                BuildCameraTargets(root.transform);

                var touchInput = root.AddComponent<TouchFlightInput>();
                var desktopInput = root.AddComponent<DesktopFlightInputFallback>();
                AssignInputAsset(touchInput, inputAsset);
                AssignInputAsset(desktopInput, inputAsset);

                var selector = root.AddComponent<AircraftInputSource>();
                var soSel = new SerializedObject(selector);
                soSel.FindProperty("touchSource").objectReferenceValue = touchInput;
                soSel.FindProperty("desktopSource").objectReferenceValue = desktopInput;
                soSel.ApplyModifiedPropertiesWithoutUndo();

                var physics = root.AddComponent<AircraftPhysics>();
                var soPhys = new SerializedObject(physics);
                soPhys.FindProperty("rb").objectReferenceValue = rb;
                soPhys.FindProperty("config").objectReferenceValue = config;
                soPhys.FindProperty("inputSource").objectReferenceValue = selector;
                soPhys.ApplyModifiedPropertiesWithoutUndo();

                root.AddComponent<AircraftMotorDebug>();

                var saved = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                return saved;
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static void AssignInputAsset(MonoBehaviour comp, InputActionAsset asset)
        {
            var so = new SerializedObject(comp);
            var prop = so.FindProperty("actions");
            if (prop != null) prop.objectReferenceValue = asset;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void BuildVisual(Transform parent)
        {
            var visualRoot = new GameObject("Visual").transform;
            visualRoot.SetParent(parent, false);

            var fuselage = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            fuselage.name = "Fuselage";
            fuselage.transform.SetParent(visualRoot, false);
            fuselage.transform.localScale = new Vector3(1.2f, 2.5f, 1.2f);
            fuselage.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Object.DestroyImmediate(fuselage.GetComponent<Collider>());

            var wings = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wings.name = "Wings";
            wings.transform.SetParent(visualRoot, false);
            wings.transform.localScale = new Vector3(8f, 0.2f, 1.5f);
            Object.DestroyImmediate(wings.GetComponent<Collider>());

            var tail = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tail.name = "Tail";
            tail.transform.SetParent(visualRoot, false);
            tail.transform.localPosition = new Vector3(0f, 0.4f, -2.4f);
            tail.transform.localScale = new Vector3(0.2f, 1.0f, 1.2f);
            Object.DestroyImmediate(tail.GetComponent<Collider>());

            var stabilizer = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stabilizer.name = "HorizontalStabilizer";
            stabilizer.transform.SetParent(visualRoot, false);
            stabilizer.transform.localPosition = new Vector3(0f, 0.0f, -2.4f);
            stabilizer.transform.localScale = new Vector3(2.5f, 0.2f, 0.8f);
            Object.DestroyImmediate(stabilizer.GetComponent<Collider>());
        }

        private static void BuildCameraTargets(Transform parent)
        {
            var chase = new GameObject("ChaseCameraTarget").transform;
            chase.SetParent(parent, false);
            chase.localPosition = new Vector3(0f, 3f, -10f);

            var cockpit = new GameObject("CockpitCameraTarget").transform;
            cockpit.SetParent(parent, false);
            cockpit.localPosition = new Vector3(0f, 0.6f, 1.2f);

            var lookAt = new GameObject("LookAtTarget").transform;
            lookAt.SetParent(parent, false);
            lookAt.localPosition = new Vector3(0f, 0f, 5f);
        }
    }
}
#endif
