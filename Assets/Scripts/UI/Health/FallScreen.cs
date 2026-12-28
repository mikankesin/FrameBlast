using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>場所を移る間の暗い画面（穴に落ちたとき・目印へ移動するとき）。暗さは IScreenDarkness の、いちばん暗いものに合わせる</summary>
    [RequireComponent(typeof(Canvas), typeof(CanvasGroup))]
    public class FallScreen : MonoBehaviour
    {
        [Tooltip("プレイヤー。付いている部品の暗さを見る")]
        [SerializeField] GameObject player;

        Canvas canvas;
        CanvasGroup group;
        IScreenDarkness[] sources;

        void Awake()
        {
            canvas = GetComponent<Canvas>();
            group = GetComponent<CanvasGroup>();
            canvas.enabled = false;
            sources = player.GetComponents<IScreenDarkness>();
        }

        void LateUpdate()
        {
            float darkness = 0f;
            foreach (IScreenDarkness source in sources) darkness = Mathf.Max(darkness, source.Darkness);
            canvas.enabled = darkness > 0f;
            group.alpha = darkness;
        }
    }
}
