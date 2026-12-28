using System;
using FrameBlast.Combat;
using FrameBlast.Enemies;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>ボスの体力が減ると、段階が進んで攻撃が変わる。あとの段階だけで使うものは、始めに止めておく</summary>
    [RequireComponent(typeof(EnemyBrain), typeof(Health))]
    public class BossPhases : MonoBehaviour
    {
        [Tooltip("2 つ目からの段階（体力の多い順）")]
        [SerializeField] BossPhase[] phases = new BossPhase[0];

        EnemyBrain brain;
        Health health;
        int next;

        /// <summary>次の段階に進んだとき（1 が、2 つ目の段階）</summary>
        public event Action<int> Advanced;

        /// <summary>段階が変わる体力の割合（体力バーの目印に使う）</summary>
        public float[] Thresholds => Array.ConvertAll(phases, phase => phase.healthRatio);

        void Awake()
        {
            brain = GetComponent<EnemyBrain>();
            health = GetComponent<Health>();
            foreach (BossPhase phase in phases) SetEnabled(phase.enables, false);
        }

        void Update()
        {
            if (next >= phases.Length || health.IsDead || health.Ratio > phases[next].healthRatio) return;
            // 倒れている間や止まっている間は、終わるまで待つ（せっかくのすきを、途中で終わらせない）
            if (brain.IsStopped || brain.State == EnemyState.Down || brain.State == EnemyState.Immobilized) return;

            BossPhase phase = phases[next];
            next++;
            SetEnabled(phase.disables, false);
            SetEnabled(phase.enables, true);
            brain.Roar(phase.roarTime);
            Advanced?.Invoke(next);
        }

        static void SetEnabled(Behaviour[] parts, bool enabled)
        {
            foreach (Behaviour part in parts) if (part != null) part.enabled = enabled;
        }
    }
}
