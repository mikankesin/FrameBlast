using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>
    /// モンスターの部位の目印。モンスターの子オブジェクトに置き、部位の中心に合わせる。
    /// モデルを差し替えても、この位置を合わせ直すだけで部位の判定が合う。
    /// </summary>
    public class PhotoSubjectPart : MonoBehaviour
    {
        [Tooltip("どの部位か")]
        [SerializeField] BodyPart part = BodyPart.Body;
        [Tooltip("部位のおおよその大きさ（半径 m）。シーンビューで範囲を確かめるのに使う")]
        [SerializeField, Min(0.01f)] float radius = 0.3f;

        public BodyPart Part => part;
        public float Radius => radius;

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.6f, 0.1f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
