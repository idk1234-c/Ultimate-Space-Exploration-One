using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.UI;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace TtvmSpace {
    /// <summary>
    /// Touch controls for mobile testing. Left of the screen: steering joystick.
    /// Right edge: vertical throttle slider. STAGE fires the next stage, ROT rotates the build ghost,
    /// and a tap anywhere else places a block in build mode. The UI builds itself at runtime,
    /// so the starter kit needs no scene setup.
    /// </summary>
    public class MobileControls : MonoBehaviour {
        public static MobileControls Instance { get; private set; }
        public static bool TouchActive => Touchscreen.current != null;

        [Header("Zones (fraction of screen width)")]
        public float steerZone = 0.45f;      // left fraction
        public float throttleZone = 0.18f;   // right fraction

        public Vector2 Steer { get; private set; }    // -1..1
        public float Throttle { get; private set; }   // 0..1
        public Vector2 LastTapScreenPos { get; private set; }

        bool stageTap, rotateTap, placeTap;
        int steerTouchId = -1;
        Vector2 steerStart;

        RectTransform knob, throttleFill, stageRect, rotateRect;

        void Awake() {
            Instance = this;
            EnhancedTouchSupport.Enable();
            BuildUI();
        }

        void Update() {
            stageTap = rotateTap = placeTap = false;
            Steer = Vector2.zero;
            if (!TouchActive) { Throttle = 0f; return; }

            foreach (var t in Touch.activeTouches) {
                Vector2 p = t.screenPosition;
                Vector2 n = new Vector2(p.x / Screen.width, p.y / Screen.height);

                if (t.phase == TouchPhase.Began) {
                    if (InRect(stageRect, n)) { stageTap = true; continue; }
                    if (InRect(rotateRect, n)) { rotateTap = true; continue; }
                    if (n.x <= steerZone) { steerTouchId = t.touchId; steerStart = p; continue; }
                    if (n.x >= 1f - throttleZone) { Throttle = n.y; continue; }
                    placeTap = true;
                    LastTapScreenPos = p;
                    continue;
                }

                if (t.touchId == steerTouchId) {
                    if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) {
                        steerTouchId = -1;
                        Steer = Vector2.zero;
                        MoveKnob(Vector2.zero);
                    } else {
                        Steer = Vector2.ClampMagnitude((p - steerStart) / (Screen.height * 0.15f), 1f);
                        MoveKnob(Steer);
                    }
                    continue;
                }

                if (n.x >= 1f - throttleZone && t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled)
                    Throttle = n.y;
            }

            if (throttleFill != null)
                throttleFill.anchorMax = new Vector2(1f, Throttle);
        }

        public bool ConsumeStageTap()  { bool v = stageTap;  stageTap = false;  return v; }
        public bool ConsumeRotateTap() { bool v = rotateTap; rotateTap = false; return v; }
        public bool ConsumePlaceTap()  { bool v = placeTap;  placeTap = false;  return v; }

        static bool InRect(RectTransform r, Vector2 n) {
            if (r == null) return false;
            return n.x >= r.anchorMin.x && n.x <= r.anchorMax.x &&
                   n.y >= r.anchorMin.y && n.y <= r.anchorMax.y;
        }

        void MoveKnob(Vector2 v) { if (knob != null) knob.anchoredPosition = v * 70f; }

        void BuildUI() {
            var go = new GameObject("TouchUI", typeof(Canvas), typeof(CanvasScaler));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            Font font = null;
            try { font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }
            catch { font = Resources.GetBuiltinResource<Font>("Arial.ttf"); }

            // steering joystick
            var baseGo = Zone(canvas.transform, "SteerBase", new Vector2(0.03f, 0.05f), new Vector2(0.25f, 0.25f), new Color(1, 1, 1, 0.06f));
            knob = Child(baseGo.transform, "Knob", new Vector2(0.32f, 0.32f), new Color(1, 1, 1, 0.25f));

            // throttle bar
            var thrGo = Zone(canvas.transform, "ThrottleBar", new Vector2(0.93f, 0.05f), new Vector2(0.98f, 0.95f), new Color(1, 1, 1, 0.06f));
            throttleFill = Child(thrGo.transform, "Fill", new Vector2(1f, 1f), new Color(0.4f, 0.8f, 1f, 0.35f));
            throttleFill.anchorMin = new Vector2(0f, 0f);
            throttleFill.anchorMax = new Vector2(1f, 0f);

            // buttons
            stageRect = LabeledZone(canvas.transform, "StageBtn", new Vector2(0.68f, 0.05f), new Vector2(0.90f, 0.18f), "STAGE", font);
            rotateRect = LabeledZone(canvas.transform, "RotateBtn", new Vector2(0.27f, 0.05f), new Vector2(0.43f, 0.18f), "ROT", font);
        }

        static RectTransform Zone(Transform parent, string name, Vector2 aMin, Vector2 aMax, Color color) {
            var go = new GameObject(name, typeof(Image));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = aMin; rt.anchorMax = aMax;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = color;
            return rt;
        }

        static RectTransform Child(Transform parent, string name, Vector2 size, Color color) {
            var go = new GameObject(name, typeof(Image));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(size.x * 500f, size.y * 500f);
            go.GetComponent<Image>().color = color;
            return rt;
        }

        static RectTransform LabeledZone(Transform parent, string name, Vector2 aMin, Vector2 aMax, string label, Font font) {
            var rt = Zone(parent, name, aMin, aMax, new Color(1f, 1f, 1f, 0.10f));
            if (font != null) {
                var tgo = new GameObject("Label", typeof(Text));
                var trt = tgo.GetComponent<RectTransform>();
                trt.SetParent(rt, false);
                trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
                trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;
                var text = tgo.GetComponent<Text>();
                text.text = label;
                text.font = font;
                text.fontSize = 28;
                text.alignment = TextAnchor.MiddleCenter;
                text.color = new Color(1f, 1f, 1f, 0.8f);
            }
            return rt;
        }
    }
}
