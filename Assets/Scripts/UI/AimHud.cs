using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>
    /// 狙いの表示。構えていないときは照準（写真を撃つ狙い）、構えているときはファインダーの枠（撮る範囲）を出す。
    /// </summary>
    public class AimHud : MonoBehaviour
    {
        [Tooltip("構えを見るプレイヤー")]
        [SerializeField] PlayerAim aim;
        [Tooltip("構えていないときに出す照準")]
        [SerializeField] GameObject reticle;
        [Tooltip("構えているときに出すファインダーの枠")]
        [SerializeField] GameObject viewfinder;

        bool? shownAiming;

        void LateUpdate()
        {
            bool aiming = aim != null && aim.IsAiming;
            if (shownAiming == aiming) return;
            shownAiming = aiming;
            if (reticle != null) reticle.SetActive(!aiming);
            if (viewfinder != null) viewfinder.SetActive(aiming);
        }
    }
}
