using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TtvmSpace {
    /// <summary>Staging bar: a decoupler opens a new stage; groups fire bottom-up with one button
    /// (Space on desktop, STAGE button on touch). New Input System only.</summary>
    public class StagingController : MonoBehaviour {
        public CraftAssembly craft;
        public Key stageKey = Key.Space;
        readonly List<StagingGroup> stages = new List<StagingGroup>();

        public class StagingGroup {
            public List<SnapBlock> blocks = new List<SnapBlock>();
            public bool fired;
        }

        void Update() {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard[stageKey].wasPressedThisFrame) NextStage();
            if (MobileControls.TouchActive && MobileControls.Instance.ConsumeStageTap()) NextStage();
        }

        public void RebuildStages() {
            stages.Clear();
            var blocks = craft.GetComponentsInChildren<SnapBlock>();
            // highest first, so stage 0 is the top of the stack and firing walks downward
            System.Array.Sort(blocks, (a, b) => b.transform.position.y.CompareTo(a.transform.position.y));
            var current = new StagingGroup();
            stages.Add(current);
            foreach (var b in blocks) {
                if (b.def.kind == BlockDefinition.Kind.Decoupler) {
                    current = new StagingGroup();
                    stages.Add(current);
                }
                b.stageIndex = stages.Count - 1;
                current.blocks.Add(b);
            }
        }

        public bool NextStage() {
            foreach (var s in stages) {
                if (s.fired) continue;
                s.fired = true;
                foreach (var b in s.blocks) {
                    var dec = b.GetComponent<DecouplerBlock>();
                    if (dec != null) dec.Separate();
                    var eng = b.GetComponent<EngineBlock>();
                    if (eng != null) eng.Ignited = true;
                }
                return true;
            }
            return false;
        }

        public int RemainingStages { get { int n = 0; foreach (var s in stages) if (!s.fired) n++; return n; } }
    }
}
