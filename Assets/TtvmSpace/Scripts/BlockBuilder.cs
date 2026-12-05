using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TtvmSpace {
    /// <summary>Build mode: ghost preview, 1 m grid snap, R to rotate, LMB place, RMB delete.
    /// On touch: tap to place, ROT button rotates. New Input System only.</summary>
    public class BlockBuilder : MonoBehaviour {
        public static BlockBuilder Instance { get; private set; }

        [Header("Setup")]
        public Camera buildCamera;
        public LayerMask buildSurface;        // pad + placed blocks
        public BlockDefinition[] palette;     // unlocked blocks for this player

        GameObject ghost;
        int selected = -1;
        float yaw;
        Transform craftRoot;
        readonly List<GameObject> placed = new List<GameObject>();

        public Transform CraftRoot => craftRoot != null ? craftRoot : (craftRoot = new GameObject("Craft").transform);
        public int BlockCount => placed.Count;

        void Awake() { Instance = this; }

        void Update() {
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;
            if (keyboard == null || mouse == null) return;

            if (MobileControls.TouchActive) {
                if (selected >= 0) MoveGhostAt(MobileControls.Instance.LastTapScreenPos);
                if (MobileControls.Instance.ConsumeRotateTap()) yaw += 90f;
                if (MobileControls.Instance.ConsumePlaceTap() && selected >= 0) Place();
                return;
            }

            if (selected >= 0) MoveGhostAt(mouse.position.ReadValue());
            if (mouse.leftButton.wasPressedThisFrame && selected >= 0) Place();
            if (mouse.rightButton.wasPressedThisFrame) DeleteUnderCursor(mouse.position.ReadValue());
            if (keyboard.rKey.wasPressedThisFrame) yaw += 90f;
        }

        public void SelectBlock(int paletteIndex) {
            selected = Mathf.Clamp(paletteIndex, 0, palette.Length - 1);
            yaw = 0f;
            SpawnGhost();
        }

        void SpawnGhost() {
            if (ghost != null) Destroy(ghost);
            ghost = Instantiate(palette[selected].prefab);
            foreach (var r in ghost.GetComponentsInChildren<Renderer>())
                r.material.color = new Color(0.4f, 0.8f, 1f, 0.5f);
            foreach (var c in ghost.GetComponentsInChildren<Collider>()) c.enabled = false;
            foreach (var rb in ghost.GetComponentsInChildren<Rigidbody>()) rb.isKinematic = true;
        }

        void MoveGhostAt(Vector2 screenPos) {
            if (ghost == null) return;
            var ray = buildCamera.ScreenPointToRay(screenPos);
            if (Physics.Raycast(ray, out var hit, 500f, buildSurface)) {
                ghost.SetActive(true);
                var p = hit.point;
                ghost.transform.SetPositionAndRotation(
                    new Vector3(Mathf.Round(p.x), Mathf.Round(p.y), Mathf.Round(p.z)),
                    Quaternion.Euler(0f, yaw, 0f));
            } else {
                ghost.SetActive(false);
            }
        }

        void Place() {
            if (ghost == null || !ghost.activeSelf) return;
            var go = Instantiate(palette[selected].prefab, ghost.transform.position, ghost.transform.rotation, CraftRoot);
            go.AddComponent<SnapBlock>().def = palette[selected];
            placed.Add(go);
        }

        void DeleteUnderCursor(Vector2 screenPos) {
            var ray = buildCamera.ScreenPointToRay(screenPos);
            if (Physics.Raycast(ray, out var hit, 500f, buildSurface)) {
                var block = hit.collider.GetComponentInParent<SnapBlock>();
                if (block != null) placed.Remove(block.gameObject);
                Destroy(hit.collider.gameObject);
            }
        }
    }
}
