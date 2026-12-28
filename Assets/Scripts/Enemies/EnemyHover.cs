using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>飛んでいる敵。重圧（重力の下地）を受けている間は、地面に落ちて飛べない</summary>
    [RequireComponent(typeof(ElementStatus))]
    public class EnemyHover : MonoBehaviour
    {
        [Tooltip("浮いている見た目")]
        [SerializeField] Transform model;
        [Tooltip("落ちたときに下がる高さ（m）")]
        [SerializeField, Min(0f)] float height = 0.5f;
        [Tooltip("落ちる・浮き上がるのにかかる時間（秒）")]
        [SerializeField, Min(0.01f)] float fallTime = 0.18f;
        [SerializeField, Min(0.01f)] float riseTime = 0.7f;

        ElementStatus status;
        Vector3 modelPosition;
        float fallen;

        void Awake()
        {
            status = GetComponent<ElementStatus>();
            modelPosition = model.localPosition;
        }

        void Update()
        {
            bool falls = status.Has(ElementCondition.Heavy);
            float target = falls ? 1f : 0f;
            if (Mathf.Approximately(fallen, target)) return;
            fallen = Mathf.MoveTowards(fallen, target, Time.deltaTime / (falls ? fallTime : riseTime));
            // 落ちるときは速くなり、浮くときはゆっくり
            model.localPosition = modelPosition + Vector3.down * (height * (falls ? fallen * fallen : Mathf.SmoothStep(0f, 1f, fallen)));
        }
    }
}
