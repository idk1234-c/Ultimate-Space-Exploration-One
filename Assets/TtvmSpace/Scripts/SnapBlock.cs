using UnityEngine;

namespace TtvmSpace {
    /// <summary>One placed block on a craft. Holds its definition, fuel state and health.</summary>
    [DisallowMultipleComponent]
    public class SnapBlock : MonoBehaviour {
        public BlockDefinition def;
        [HideInInspector] public FuelTank tank;
        [HideInInspector] public EngineBlock engine;
        [HideInInspector] public PartDamage damage;
        [HideInInspector] public int stageIndex = -1;

        void Awake() {
            tank = GetComponent<FuelTank>();
            engine = GetComponent<EngineBlock>();
            damage = GetComponent<PartDamage>();
            if (damage == null) damage = gameObject.AddComponent<PartDamage>();
        }
    }
}
