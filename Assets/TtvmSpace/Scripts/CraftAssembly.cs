using UnityEngine;

namespace TtvmSpace {
    /// <summary>Aggregates the craft: mass, center of mass, total thrust. Recomputed each physics step; optimize later.</summary>
    public class CraftAssembly : MonoBehaviour {
        public float DryMass { get; private set; }
        public float FuelMass { get; private set; }
        public float TotalMass => DryMass + FuelMass;
        public float MaxThrust { get; private set; }   // kN
        public Vector3 CenterOfMass { get; private set; }

        void FixedUpdate() {
            DryMass = 0f; FuelMass = 0f; MaxThrust = 0f;
            var blocks = GetComponentsInChildren<SnapBlock>();
            Vector3 weighted = Vector3.zero;
            foreach (var b in blocks) {
                float m = b.def.dryMass + (b.tank ? b.tank.FuelRemaining : 0f);
                DryMass += b.def.dryMass;
                if (b.tank) FuelMass += b.tank.FuelRemaining;
                if (b.engine && b.engine.Ignited) MaxThrust += b.engine.def.maxThrust;
                weighted += b.transform.position * m;
            }
            if (blocks.Length > 0) CenterOfMass = weighted / Mathf.Max(0.001f, TotalMass);
        }
    }
}
