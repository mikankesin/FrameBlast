using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>回りながら飛ぶ弾。飛んでいる間に撮ると、写真に「回る」動きが写る</summary>
    [RequireComponent(typeof(Projectile))]
    public class SpinningShot : MonoBehaviour, IPhotoMotion
    {
        [Tooltip("回す見た目")]
        [SerializeField] Transform body;
        [Tooltip("回る軸（body から見た向き）と、速さ（度/秒）")]
        [SerializeField] Vector3 axis = Vector3.up;
        [SerializeField] float speed = 900f;

        Projectile shot;

        public PhotoMotion CurrentMotion => shot.PauseLeft > 0f ? PhotoMotion.None : PhotoMotion.Spin;

        void Awake() => shot = GetComponent<Projectile>();

        void Update()
        {
            if (shot.PauseLeft <= 0f) body.Rotate(axis, speed * Time.deltaTime, Space.Self);
        }
    }
}
