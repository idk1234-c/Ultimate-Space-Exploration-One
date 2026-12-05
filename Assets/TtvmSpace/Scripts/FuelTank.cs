using UnityEngine;

namespace TtvmSpace {
    /// <summary>Fuel state for one tank block.</summary>
    public class FuelTank : MonoBehaviour {
        public BlockDefinition def;
        public float FuelRemaining { get; private set; }

        void Awake() { if (def != null && FuelRemaining <= 0f) FuelRemaining = def.fuelCapacity; }

        public float Drain(float tonnes) {
            float took = Mathf.Max(0f, Mathf.Min(FuelRemaining, tonnes));
            FuelRemaining -= took;
            return took;
        }

        public float FillFraction =>
            (def != null && def.fuelCapacity > 0f) ? Mathf.Clamp01(FuelRemaining / def.fuelCapacity) : 0f;
    }
}
