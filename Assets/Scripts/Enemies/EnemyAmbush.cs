using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 待ちぶせ。うろうろせずに物のふりをして動かず、相手が近づくと正体を現す。
    /// 見失ったら元の場所に戻って、また物のふりをする。EnemyBrain が使う。付けた敵だけが待ちぶせする。
    /// </summary>
    public class EnemyAmbush : MonoBehaviour
    {
        [Header("アニメーション（Animator Controller の状態の名前）")]
        [SerializeField] string disguiseState = "Disguise";
        [Tooltip("正体を現すとき")]
        [SerializeField] string revealState = "Reveal";

        [Header("待ちぶせ")]
        [Tooltip("相手がこの距離より近づいたら、正体を現す（m）")]
        [SerializeField, Min(0f)] float triggerRange = 5f;
        [Tooltip("正体を現すのにかかる時間（秒）。過ぎたら、すぐに攻撃できる")]
        [SerializeField, Min(0f)] float revealTime = 0.7f;

        public string DisguiseState => disguiseState;
        public string RevealState => revealState;
        public float TriggerRange => triggerRange;
        public float RevealTime => revealTime;

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.9f, 0.4f, 1f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, triggerRange);
        }
    }
}
