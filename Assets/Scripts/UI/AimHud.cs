using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>
    /// 狙いの表示。構えていないときは照準（写真を撃つ狙い）、構えているときはファインダーの枠（撮る範囲）を出す。
    /// 構えている間は、手札が枠の中をふさがないように小さくする。
    /// </summary>
    public class AimHud : MonoBehaviour
    {
        [Tooltip("構えを見るプレイヤー")]
        [SerializeField] PlayerAim aim;
        [Tooltip("構えていないときに出す照準")]
        [SerializeField] GameObject reticle;
        [Tooltip("構えているときに出すファインダーの枠")]
        [SerializeField] GameObject viewfinder;
        [Tooltip("手札。構えている間は小さくする")]
        [SerializeField] RectTransform hand;
        [Tooltip("構えている間の、手札の大きさ")]
        [SerializeField, Range(0.1f, 1f)] float aimingHandScale = 0.48f;

        bool? shownAiming;

        void LateUpdate()
        {
            bool aiming = aim != null && aim.IsAiming;
            if (shownAiming == aiming) return;
            shownAiming = aiming;
            if (reticle != null) reticle.SetActive(!aiming);
            if (viewfinder != null) viewfinder.SetActive(aiming);
            if (hand != null) hand.localScale = Vector3.one * (aiming ? aimingHandScale : 1f);
        }
    }
}
