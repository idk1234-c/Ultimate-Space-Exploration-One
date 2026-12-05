using UnityEngine;
using UnityEngine.InputSystem;

namespace TtvmSpace {
    /// <summary>Flight: throttle (Shift/Ctrl or the touch slider), staging (Space / STAGE button),
    /// WASD or joystick steering, quicksave stub. New Input System only.
    /// Units: mass in tonnes, thrust in kN, so kN/tonne = m/s^2.</summary>
    [RequireComponent(typeof(Rigidbody), typeof(CraftAssembly))]
    public class CraftFlight : MonoBehaviour {
        public StagingController staging;
        public FuelSystem fuel;
        public float maxGimbal = 5f;

        Rigidbody rb;
        CraftAssembly craft;
        float throttle;

        void Awake() {
            rb = GetComponent<Rigidbody>();
            craft = GetComponent<CraftAssembly>();
            rb.useGravity = false;
        }

        void Update() {
            var keyboard = Keyboard.current;
            if (keyboard != null) {
                if (keyboard.leftShiftKey.isPressed) throttle = Mathf.Clamp01(throttle + 0.5f * Time.deltaTime);
                if (keyboard.leftCtrlKey.isPressed) throttle = Mathf.Clamp01(throttle - 0.5f * Time.deltaTime);
                if (keyboard.f5Key.wasPressedThisFrame) Quicksave();
            }
            if (MobileControls.TouchActive) throttle = MobileControls.Instance.Throttle;
        }

        void FixedUpdate() {
            rb.mass = Mathf.Max(0.01f, craft.TotalMass);
            rb.AddForce(GravityWell.AccelerationAt(rb.position), ForceMode.Acceleration);

            foreach (var e in craft.GetComponentsInChildren<EngineBlock>()) {
                float pulled = e.Burn(fuel, throttle);
                if (pulled <= 0f) continue;
                var at = e.nozzle ? e.nozzle.position : e.transform.position;
                rb.AddForceAtPosition(transform.up * (e.def.maxThrust * throttle), at);
                Gimbal(e);
            }
        }

        void Gimbal(EngineBlock e) {
            if (e.def.gimbalDegrees <= 0f) return;
            float pitch, yawInput;
            if (MobileControls.TouchActive) {
                var s = MobileControls.Instance.Steer;
                pitch = s.y; yawInput = s.x;
            } else {
                var keyboard = Keyboard.current;
                if (keyboard == null) return;
                pitch = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
                yawInput = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
            }
            e.transform.localRotation = Quaternion.Slerp(e.transform.localRotation,
                Quaternion.Euler(pitch * e.def.gimbalDegrees, yawInput * e.def.gimbalDegrees, 0f),
                Time.fixedDeltaTime * 8f);
        }

        void Quicksave() {
            // Milestone 2: serialize blocks, fuel and orbit state to JSON.
            Debug.Log("[TTVM Space] quicksave placeholder");
        }
    }
}
