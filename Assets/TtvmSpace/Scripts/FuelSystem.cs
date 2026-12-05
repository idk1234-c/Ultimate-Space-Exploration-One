using System.Collections.Generic;
using UnityEngine;

namespace TtvmSpace {
    /// <summary>Pulls fuel from tanks in drain order (bottom-up by default; crossfeed and drain rules come later).</summary>
    public class FuelSystem : MonoBehaviour {
        public CraftAssembly craft;
        List<FuelTank> order;

        public List<FuelTank> DrainOrder {
            get {
                if (order == null) {
                    order = new List<FuelTank>(craft.GetComponentsInChildren<FuelTank>());
                    order.Sort((a, b) => a.transform.position.y.CompareTo(b.transform.position.y));
                }
                return order;
            }
        }

        /// <summary>Returns the tonnes actually delivered.</summary>
        public float Pull(float tonnes) {
            float got = 0f;
            foreach (var t in DrainOrder) {
                if (got >= tonnes || t == null || t.FuelRemaining <= 0f) continue;
                got += t.Drain(tonnes - got);
            }
            return got;
        }
    }
}
