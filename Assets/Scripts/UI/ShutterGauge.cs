using FrameBlast.Photography;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>次に撮れるまでの時間を、ファインダーの真ん中の輪で見せる。撮れるようになったら消える</summary>
    public class ShutterGauge : MonoBehaviour
    {
        [Tooltip("撮る間隔を見るカメラ")]
        [SerializeField] PhotoCamera photoCamera;
        [Tooltip("たまっていく輪（Image Type は Filled）")]
        [SerializeField] Image fill;
        [Tooltip("待っている間だけ表示するもの（輪の下地など）")]
        [SerializeField] GameObject content;

        void LateUpdate()
        {
            float charge = photoCamera != null ? photoCamera.ShutterCharge : 1f;
            bool waiting = charge < 1f;
            if (content.activeSelf != waiting) content.SetActive(waiting);
            if (waiting) fill.fillAmount = charge;
        }
    }
}
