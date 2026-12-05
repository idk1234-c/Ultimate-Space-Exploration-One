using UnityEngine;

namespace TtvmSpace {
    /// <summary>Part data for one block type. Make one asset per part for the part shop.</summary>
    [CreateAssetMenu(menuName = "TTVM Space/Block Definition")]
    public class BlockDefinition : ScriptableObject {
        public enum Kind { Structure, FuelTank, LiquidEngine, SolidBooster, Decoupler, NoseCone, Wing, Hinge, Servo, Wheel, RCSThruster, Parachute }

        [Header("Identity")]
        public string displayName = "New Block";
        public Kind kind = Kind.Structure;
        public GameObject prefab;            // physical block mesh + collider
        public Sprite icon;                  // part shop icon

        [Header("Physical")]
        public float dryMass = 0.1f;         // tonnes
        public float fuelCapacity = 0f;      // tonnes of propellant (tanks only)
        public float breakForce = 500f;      // kN; joint snaps above this

        [Header("Engines / Boosters")]
        public float maxThrust = 0f;         // kN at full throttle
        public float fuelBurn = 0f;          // tonnes per second at full throttle
        public float gimbalDegrees = 0f;     // 0 = fixed engine

        [Header("Progression")]
        public int unlockCost = 0;           // mission/race payout units
        public bool unlockedByDefault = false;
    }
}
