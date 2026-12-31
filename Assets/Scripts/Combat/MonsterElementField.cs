using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>
    /// この場所（シーン）にいる敵の属性を、全部同じにする。色をなくした最後のダンジョンで、敵を全部「影」にするのに使う。
    /// 敵そのもの・敵の攻撃・それを撮った写真の属性が変わる。火鉢や氷の結晶などの、敵でないものは変わらない。
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public class MonsterElementField : MonoBehaviour
    {
        static MonsterElementField current;

        [Tooltip("ここにいる敵の属性")]
        [SerializeField] Element element = Element.Shadow;

        /// <summary>敵の属性を変える場所にいるか</summary>
        public static bool IsActive => current != null;

        /// <summary>ここでの敵の属性。original は、もともとの属性</summary>
        public static Element For(Element original) => current != null ? current.element : original;

        void OnEnable() => current = this;

        void OnDisable()
        {
            if (current == this) current = null;
        }
    }
}
