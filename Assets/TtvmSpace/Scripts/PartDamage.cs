using UnityEngine;

namespace TtvmSpace {
    /// <summary>Per-part health, Plebs-style: damage breaks this block off, the rest of the craft keeps flying.</summary>
    public class PartDamage : MonoBehaviour {
        public float maxHealth = 100f;
        public float Health { get; private set; }

        SnapBlock block;
        FixedJoint joint;
        Rigidbody rb;
        Renderer[] renderers;
        Color[] baseColors;

        void Awake() {
            Health = maxHealth;
            block = GetComponent<SnapBlock>();
            joint = GetComponent<FixedJoint>();
            rb = GetComponent<Rigidbody>();
            renderers = GetComponentsInChildren<Renderer>();
            baseColors = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++) baseColors[i] = renderers[i].material.color;
        }

        public void Damage(float amount) {
            if (Health <= 0f) return;
            Health = Mathf.Max(0f, Health - amount);
            float t = 1f - Mathf.Clamp01(Health / maxHealth);
            for (int i = 0; i < renderers.Length; i++)
                if (renderers[i] != null)
                    renderers[i].material.color = Color.Lerp(baseColors[i], Color.black, t * 0.8f);
            if (Health <= 0f) BreakOff();
        }

        /// <summary>The block becomes debris; you keep control of what is left.</summary>
        public void BreakOff() {
            if (joint != null) Destroy(joint);
            if (rb != null) rb.isKinematic = false;
            if (block != null && block.engine != null) block.engine.Ignited = false;
            transform.SetParent(null);
            Destroy(gameObject, 15f);
        }
    }
}
