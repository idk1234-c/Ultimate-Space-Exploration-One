using UnityEngine;

namespace TtvmSpace {
    /// <summary>Drops the spent stage. Starter version detaches this subtree as debris; exact stage splitting lands in milestone 2.</summary>
    public class DecouplerBlock : MonoBehaviour {
        public void Separate() {
            foreach (var j in GetComponents<FixedJoint>()) Destroy(j);
            transform.SetParent(null);
            var rb = GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = false;
            Destroy(gameObject, 20f); // debris cleanup
        }
    }
}
