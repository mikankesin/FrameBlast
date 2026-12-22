using UnityEngine;

namespace FrameBlast.Player
{
    /// <summary>
    /// カメラが見る点。元の点（source）に、横には遅れずについていき、高さだけをなめらかにする。
    /// 階段の段差やジャンプの揺れをやわらげる。横に遅れると、触っていないのにカメラの向きが回って酔いやすい。
    /// Cinemachine（LateUpdate）より先に動かす。
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class CameraFollowPoint : MonoBehaviour
    {
        [Tooltip("ついていく点（プレイヤーの子の CameraTarget・EyePoint）")]
        [SerializeField] Transform source;
        [Tooltip("高さが追いつくまでの、およその時間（秒）")]
        [SerializeField, Min(0f)] float heightSmoothTime = 0.12f;
        [Tooltip("高さのずれの上限（m）。速く落ちるときに、プレイヤーが画面から外れないようにする")]
        [SerializeField, Min(0f)] float maxHeightLag = 0.5f;
        [Tooltip("1 フレームにこれより遠くへ動いたら、移動ではなく瞬間移動とみなして、すぐに合わせる（m）")]
        [SerializeField, Min(0f)] float snapDistance = 2f;

        Vector3 lastSource;
        float height;
        float heightVelocity;

        void OnEnable()
        {
            Snap();
        }

        void LateUpdate()
        {
            Vector3 target = source.position;
            if ((target - lastSource).sqrMagnitude > snapDistance * snapDistance)
            {
                Snap();
                return;
            }
            lastSource = target;
            if (Time.deltaTime <= 0f) return;

            height = Mathf.SmoothDamp(height, target.y, ref heightVelocity, heightSmoothTime);
            height = Mathf.Clamp(height, target.y - maxHeightLag, target.y + maxHeightLag);
            transform.position = new Vector3(target.x, height, target.z);
        }

        void Snap()
        {
            lastSource = source.position;
            height = lastSource.y;
            heightVelocity = 0f;
            transform.position = lastSource;
        }
    }
}
