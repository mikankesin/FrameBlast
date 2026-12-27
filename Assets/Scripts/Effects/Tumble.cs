using UnityEngine;

namespace FrameBlast.Effects
{
    /// <summary>くるくる回る見た目（飛んでくる岩・浮いている輪など）</summary>
    public class Tumble : MonoBehaviour
    {
        [Tooltip("回る速さ（度/秒、自分から見た軸ごと）")]
        [SerializeField] Vector3 speed = new Vector3(360f, 0f, 0f);

        void Update()
        {
            transform.Rotate(speed * Time.deltaTime, Space.Self);
        }
    }
}
