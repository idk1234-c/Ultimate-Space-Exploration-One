using UnityEngine;

namespace TtvmSpace {
    /// <summary>Flight: throttle (Shift/Ctrl), staging (Space), gimbal steering, RCS later. Units: mass in tonnes, thrust in kN, so kN/tonne = m/s^2.</summary>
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
            if (Input.GetKey(KeyCode.LeftShift)) throttle = Mathf.Clamp01(throttle + 0.5f * Time.deltaTime);
            if (Input.GetKey(KeyCode.LeftControl)) throttle = Mathf.Clamp01(throttle - 0.5f * Time.deltaTime);
            if (Input.GetKeyDown(KeyCode.F5)) Quicksave();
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
            float pitch = Input.GetAxis("Vertical") * e.def.gimbalDegrees;
            float yaw = Input.GetAxis("Horizontal") * e.def.gimbalDegrees;
            e.transform.localRotation = Quaternion.Slerp(e.transform.localRotation,
                Quaternion.Euler(pitch, yaw, 0f), Time.fixedDeltaTime * 8f);
        }

        void Quicksave() {
            // Milestone 2: serialize blocks, fuel and orbit state to JSON.
            Debug.Log("[TTVM Space] quicksave placeholder");
        }
    }
}
