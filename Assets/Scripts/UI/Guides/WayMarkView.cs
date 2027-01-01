using TMPro;
using UnityEngine;
using FrameBlast.Player;
using FrameBlast.Story;

namespace FrameBlast.UI
{
    /// <summary>
    /// 行き先の目印。ワールドの場所の上に、名前と残りの距離を小さく出す。画面の外にあるときは、近い端に寄せる。
    /// 構えている間と、メニューを開いている間、物語の場面の間は隠す。
    /// </summary>
    [DefaultExecutionOrder(1100)]
    public class WayMarkView : MonoBehaviour
    {
        [Tooltip("行き先。途中で変えるときは SetTarget を呼ぶ")]
        [SerializeField] Transform target;
        [SerializeField] RectTransform pin;
        [SerializeField] CanvasGroup group;
        [SerializeField] TMP_Text distanceLabel;
        [Tooltip("画面の端から空ける幅と高さ（1920×1080 の画面で）")]
        [SerializeField] Vector2 margin = new Vector2(90f, 110f);
        [SerializeField, Min(0.01f)] float fadeTime = 0.3f;
        [Tooltip("行き先にこれより近づいたら隠す（m）")]
        [SerializeField, Min(0f)] float hideDistance;

        Canvas canvas;
        float height;
        PlayerAim aim;
        int shownDistance = -1;

        void Awake()
        {
            canvas = GetComponentInParent<Canvas>().rootCanvas;
            group.alpha = 0f;
        }

        /// <summary>行き先を変える。null なら、目印を隠す。height は、目印を行き先より高く出す分（m）</summary>
        public void SetTarget(Transform newTarget, float newHeight)
        {
            target = newTarget;
            height = newHeight;
        }

        void LateUpdate()
        {
            // 物語の場面の間は、プレイヤーが見つからなくなるので、先に消しておく
            if (Cutscene.InProgress)
            {
                Fade(false);
                return;
            }
            PlayerHitReceiver player = PlayerHitReceiver.Current;
            Camera cam = Camera.main;
            if (player == null || cam == null) return;
            if (aim == null) aim = player.GetComponent<PlayerAim>();

            float length = target != null ? Vector3.Distance(player.transform.position, target.position) : 0f;
            bool visible = target != null && length >= hideDistance && Time.timeScale > 0f && !aim.IsAiming;
            Fade(visible);
            if (!visible) return;

            ScreenPin.Place(cam, target.position + Vector3.up * height, margin * canvas.scaleFactor, out Vector2 screen);
            pin.position = screen;
            int distance = Mathf.RoundToInt(length);
            if (distance == shownDistance) return;
            shownDistance = distance;
            distanceLabel.text = $"{distance} m";
        }

        void Fade(bool visible) => group.alpha = Mathf.MoveTowards(group.alpha, visible ? 1f : 0f, Time.unscaledDeltaTime / fadeTime);
    }
}
