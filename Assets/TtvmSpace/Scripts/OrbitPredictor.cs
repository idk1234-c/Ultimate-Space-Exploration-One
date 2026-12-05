using UnityEngine;

namespace TtvmSpace {
    /// <summary>Integrates the craft's current state forward and draws the predicted orbit line for the map view.</summary>
    [RequireComponent(typeof(CraftAssembly))]
    public class OrbitPredictor : MonoBehaviour {
        public LineRenderer line;
        public int steps = 800;
        public float dt = 0.5f;

        void LateUpdate() {
            if (line == null || GravityWell.Main == null) return;
            var rb = GetComponent<Rigidbody>();
            if (rb == null) return;

            Vector3 p = rb.position, v = rb.velocity;
            line.positionCount = steps;
            for (int i = 0; i < steps; i++) {
                line.SetPosition(i, p);
                v += GravityWell.AccelerationAt(p) * dt;
                p += v * dt;
            }
        }
    }
}
