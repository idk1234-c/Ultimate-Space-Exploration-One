using UnityEngine;

namespace TtvmSpace {
    /// <summary>One engine or booster block. Thrust is applied by CraftFlight; this owns ignition and burn.</summary>
    public class EngineBlock : MonoBehaviour {
        public BlockDefinition def;
        public Transform nozzle;
        public bool Ignited { get; set; }

        /// <summary>Pulls its fuel for this step; CraftFlight applies the force.</summary>
        public float Burn(FuelSystem fuel, float throttle) {
            if (!Ignited || def == null || def.maxThrust <= 0f || throttle <= 0f) return 0f;
            float want = def.fuelBurn * throttle * Time.fixedDeltaTime;
            return fuel != null ? fuel.Pull(want) : want;
        }
    }
}
