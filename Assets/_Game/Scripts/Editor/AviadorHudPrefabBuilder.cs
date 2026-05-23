#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.UI;
using TMPro;
using Aviador.Aircraft;

namespace Aviador.EditorTools
{
    public static class AviadorHudPrefabBuilder
    {
        public static GameObject CreateOrUpdateHudPrefab(string prefabPath, InputActionAsset inputAsset)
        {
            var root = new GameObject("MobileHUD");
            try
            {
                var canvas = root.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 10;

                var scaler = root.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1200f);
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                scaler.matchWidthOrHeight = 0.5f;

                root.AddComponent<GraphicRaycaster>();

                BuildLeftStick(root.transform);
                BuildRightStick(root.transform);
                BuildThrottleSlider(root.transform);
                var (speedLabel, altLabel, throttleFill) = BuildReadout(root.transform);
                BuildButtons(root.transform);

                var stats = root.AddComponent<Aviador.Performance.RuntimeStatsOverlay>();
                stats.SetVisible(true);

                var hud = root.AddComponent<Aviador.UI.MobileHUDController>();
                var so = new SerializedObject(hud);
                so.FindProperty("speedLabel").objectReferenceValue = speedLabel;
                so.FindProperty("altitudeLabel").objectReferenceValue = altLabel;
                so.FindProperty("throttleFill").objectReferenceValue = throttleFill;
                so.ApplyModifiedPropertiesWithoutUndo();

                var saved = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                return saved;
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static GameObject MakeUIElement(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        private static void BuildLeftStick(Transform parent)
        {
            var area = MakeUIElement("LeftStickArea", parent);
            var rt = (RectTransform)area.transform;
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(0f, 0f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(220f, 220f);
            rt.sizeDelta = new Vector2(280f, 280f);

            var bgImg = area.AddComponent<Image>();
            bgImg.color = new Color(1f, 1f, 1f, 0.08f);

            var stickGo = MakeUIElement("Knob", area.transform);
            var stickRt = (RectTransform)stickGo.transform;
            stickRt.sizeDelta = new Vector2(110f, 110f);
            var knobImg = stickGo.AddComponent<Image>();
            knobImg.color = new Color(1f, 1f, 1f, 0.4f);

            var stick = stickGo.AddComponent<OnScreenStick>();
            // Bind to the same gamepad path used in AircraftControls.inputactions
            // for the "Touch" scheme PitchRoll action.
            var soStick = new SerializedObject(stick);
            soStick.FindProperty("m_ControlPath").stringValue = "<Gamepad>/leftStick";
            soStick.FindProperty("m_MovementRange").floatValue = 80f;
            soStick.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void BuildRightStick(Transform parent)
        {
            var area = MakeUIElement("RightStickArea", parent);
            var rt = (RectTransform)area.transform;
            rt.anchorMin = new Vector2(1f, 0f);
            rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(-220f, 220f);
            rt.sizeDelta = new Vector2(220f, 220f);

            var bgImg = area.AddComponent<Image>();
            bgImg.color = new Color(1f, 1f, 1f, 0.08f);

            var stickGo = MakeUIElement("Knob", area.transform);
            var stickRt = (RectTransform)stickGo.transform;
            stickRt.sizeDelta = new Vector2(90f, 90f);
            var knobImg = stickGo.AddComponent<Image>();
            knobImg.color = new Color(1f, 1f, 1f, 0.4f);

            var stick = stickGo.AddComponent<OnScreenStick>();
            var soStick = new SerializedObject(stick);
            soStick.FindProperty("m_ControlPath").stringValue = "<Gamepad>/rightStick";
            soStick.FindProperty("m_MovementRange").floatValue = 70f;
            soStick.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void BuildThrottleSlider(Transform parent)
        {
            var area = MakeUIElement("Throttle", parent);
            var rt = (RectTransform)area.transform;
            rt.anchorMin = new Vector2(1f, 0.5f);
            rt.anchorMax = new Vector2(1f, 0.5f);
            rt.pivot = new Vector2(1f, 0.5f);
            rt.anchoredPosition = new Vector2(-40f, 0f);
            rt.sizeDelta = new Vector2(80f, 460f);

            var bg = area.AddComponent<Image>();
            bg.color = new Color(1f, 1f, 1f, 0.10f);

            var slider = area.AddComponent<Slider>();
            slider.direction = Slider.Direction.BottomToTop;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0f;

            var fillRoot = MakeUIElement("Fill Area", area.transform);
            var fillRootRt = (RectTransform)fillRoot.transform;
            fillRootRt.anchorMin = Vector2.zero;
            fillRootRt.anchorMax = Vector2.one;
            fillRootRt.offsetMin = new Vector2(8f, 8f);
            fillRootRt.offsetMax = new Vector2(-8f, -8f);

            var fill = MakeUIElement("Fill", fillRoot.transform);
            var fillRt = (RectTransform)fill.transform;
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = new Vector2(1f, 0f);
            fillRt.pivot = new Vector2(0.5f, 0f);
            fillRt.sizeDelta = new Vector2(0f, 0f);
            var fillImg = fill.AddComponent<Image>();
            fillImg.color = new Color(0.2f, 0.85f, 0.4f, 0.6f);

            slider.fillRect = fillRt;

            var handle = MakeUIElement("Handle", area.transform);
            var handleRt = (RectTransform)handle.transform;
            handleRt.sizeDelta = new Vector2(80f, 24f);
            var handleImg = handle.AddComponent<Image>();
            handleImg.color = Color.white;
            slider.handleRect = handleRt;
            slider.targetGraphic = handleImg;

            area.AddComponent<UIThrottleBinding>();
        }

        private static (TMP_Text speed, TMP_Text alt, Image fill) BuildReadout(Transform parent)
        {
            var panel = MakeUIElement("Readout", parent);
            var rt = (RectTransform)panel.transform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(20f, -20f);
            rt.sizeDelta = new Vector2(360f, 140f);
            var bg = panel.AddComponent<Image>();
            bg.color = new Color(0f, 0f, 0f, 0.35f);

            TMP_Text MakeLabel(string n, Vector2 pos, string text)
            {
                var go = MakeUIElement(n, panel.transform);
                var lrt = (RectTransform)go.transform;
                lrt.anchorMin = new Vector2(0f, 1f);
                lrt.anchorMax = new Vector2(0f, 1f);
                lrt.pivot = new Vector2(0f, 1f);
                lrt.anchoredPosition = pos;
                lrt.sizeDelta = new Vector2(340f, 40f);
                var t = go.AddComponent<TextMeshProUGUI>();
                t.text = text;
                t.fontSize = 28f;
                t.color = Color.white;
                return t;
            }

            var speed = MakeLabel("Speed", new Vector2(12f, -8f), "SPD 0 km/h");
            var alt = MakeLabel("Altitude", new Vector2(12f, -48f), "ALT 0 m");

            var bar = MakeUIElement("ThrottleBar", panel.transform);
            var brt = (RectTransform)bar.transform;
            brt.anchorMin = new Vector2(0f, 1f);
            brt.anchorMax = new Vector2(0f, 1f);
            brt.pivot = new Vector2(0f, 1f);
            brt.anchoredPosition = new Vector2(12f, -100f);
            brt.sizeDelta = new Vector2(330f, 18f);
            var fill = bar.AddComponent<Image>();
            fill.color = new Color(0.95f, 0.6f, 0.2f, 0.8f);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillAmount = 0f;

            return (speed, alt, fill);
        }

        private static void BuildButtons(Transform parent)
        {
            void MakeButton(string name, Vector2 anchored, string controlPath)
            {
                var go = MakeUIElement(name, parent);
                var rt = (RectTransform)go.transform;
                rt.anchorMin = new Vector2(1f, 0f);
                rt.anchorMax = new Vector2(1f, 0f);
                rt.pivot = new Vector2(1f, 0f);
                rt.anchoredPosition = anchored;
                rt.sizeDelta = new Vector2(140f, 100f);
                var img = go.AddComponent<Image>();
                img.color = new Color(1f, 1f, 1f, 0.18f);

                var label = MakeUIElement("Label", go.transform);
                var lrt = (RectTransform)label.transform;
                lrt.anchorMin = Vector2.zero;
                lrt.anchorMax = Vector2.one;
                lrt.offsetMin = Vector2.zero;
                lrt.offsetMax = Vector2.zero;
                var t = label.AddComponent<TextMeshProUGUI>();
                t.text = name;
                t.alignment = TextAlignmentOptions.Center;
                t.fontSize = 22f;
                t.color = Color.white;

                var btn = go.AddComponent<OnScreenButton>();
                var so = new SerializedObject(btn);
                so.FindProperty("m_ControlPath").stringValue = controlPath;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            MakeButton("FIRE", new Vector2(-40f, 480f), "<Gamepad>/rightShoulder");
            MakeButton("MISSILE", new Vector2(-200f, 480f), "<Gamepad>/leftShoulder");
            MakeButton("CAM", new Vector2(-40f, 600f), "<Gamepad>/buttonNorth");
        }
    }
}
#endif
