using UnityEngine;

namespace TtvmSpace {
    /// <summary>A gravity source. Put one on the planet; tune GM until launches feel right.</summary>
    public class GravityWell : MonoBehaviour {
        public float GM = 3.5e10f; // starter value, tune per world scale
        public static GravityWell Main;

        void Awake() { Main = this; }

        /// <summary>Gravity acceleration (m/s^2) at a world point.</summary>
        public static Vector3 AccelerationAt(Vector3 point) {
            if (Main == null) return Physics.gravity;
            var d = Main.transform.position - point;
            float r2 = Mathf.Max(d.sqrMagnitude, 1f);
            return d.normalized * (Main.GM / r2);
        }
    }
}
