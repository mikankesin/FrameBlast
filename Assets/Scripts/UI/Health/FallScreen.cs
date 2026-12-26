using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>穴に落ちたときの暗い画面。暗さは PlayerFall に合わせる</summary>
    [RequireComponent(typeof(Canvas), typeof(CanvasGroup))]
    public class FallScreen : MonoBehaviour
    {
        [SerializeField] PlayerFall fall;

        Canvas canvas;
        CanvasGroup group;

        void Awake()
        {
            canvas = GetComponent<Canvas>();
            group = GetComponent<CanvasGroup>();
            canvas.enabled = false;
        }

        void LateUpdate()
        {
            canvas.enabled = fall.Darkness > 0f;
            group.alpha = fall.Darkness;
        }
    }
}
