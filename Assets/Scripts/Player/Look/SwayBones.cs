using UnityEngine;

namespace FrameBlast.Player
{
    /// <summary>
    /// 服のすそ・ケープ・髪・ふさを揺らす。アニメーションが動いたあとに、揺れる骨だけを動かす。
    /// </summary>
    [DefaultExecutionOrder(100)]
    public class SwayBones : MonoBehaviour
    {
        /// <summary>1 回の計算で進める時間の上限（秒）。重い瞬間も、揺れがあばれないようにする</summary>
        const float MaxStep = 1f / 50f;
        const int MaxSteps = 4;

        [SerializeField] SwayChain[] chains = new SwayChain[0];
        [SerializeField] SwayCollider[] colliders = new SwayCollider[0];
        [Tooltip("走ったときに、どれだけなびくか（0〜1）。0 なら、体の動きではなびかない")]
        [SerializeField, Range(0f, 1f)] float windFromMotion = 0.3f;
        [Tooltip("1 フレームにこれより遠くへ動いたら、移動ではなく場所を移したとみなす（m）")]
        [SerializeField, Min(0f)] float teleportDistance = 1.5f;

        Vector3 lastPosition;

        void Awake()
        {
            foreach (SwayChain chain in chains) chain.Build();
        }

        void OnEnable()
        {
            lastPosition = transform.position;
            foreach (SwayChain chain in chains) chain.ResetPose();
        }

        void LateUpdate()
        {
            Vector3 moved = transform.position - lastPosition;
            lastPosition = transform.position;
            if (moved.sqrMagnitude > teleportDistance * teleportDistance)
            {
                foreach (SwayChain chain in chains) chain.ResetPose();
                return;
            }
            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f) return;

            int steps = Mathf.Clamp(Mathf.CeilToInt(deltaTime / MaxStep), 1, MaxSteps);
            float step = Mathf.Min(deltaTime / steps, MaxStep);
            Vector3 carried = moved * (1f - windFromMotion);
            foreach (SwayChain chain in chains)
            {
                chain.Carry(carried);
                for (int i = 0; i < steps; i++) chain.Simulate(step, colliders);
            }
        }
    }
}
