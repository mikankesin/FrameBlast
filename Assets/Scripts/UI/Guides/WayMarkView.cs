using TMPro;
using UnityEngine;
using FrameBlast.Player;

namespace FrameBlast.UI
{
    /// <summary>
    /// 行き先の目印。ワールドの場所の上に、名前と残りの距離を小さく出す。画面の外にあるときは、近い端に寄せる。
    /// 構えている間と、メニューを開いている間は隠す。
    /// </summary>
    [DefaultExecutionOrder(1100)]
    public class WayMarkView : MonoBehaviour
    {
        [Tooltip("行き先")]
        [SerializeField] Transform target;
        [SerializeField] RectTransform pin;
        [SerializeField] CanvasGroup group;
        [SerializeField] TMP_Text distanceLabel;
        [Tooltip("画面の端から空ける幅と高さ（1920×1080 の画面で）")]
        [SerializeField] Vector2 margin = new Vector2(90f, 110f);
        [SerializeField, Min(0.01f)] float fadeTime = 0.3f;

        Canvas canvas;
        PlayerAim aim;
        int shownDistance = -1;

        void Awake()
        {
            canvas = GetComponentInParent<Canvas>().rootCanvas;
            group.alpha = 0f;
        }

        void LateUpdate()
        {
            PlayerHitReceiver player = PlayerHitReceiver.Current;
            Camera cam = Camera.main;
            if (player == null || cam == null) return;
            if (aim == null) aim = player.GetComponent<PlayerAim>();

            bool visible = Time.timeScale > 0f && !aim.IsAiming;
            group.alpha = Mathf.MoveTowards(group.alpha, visible ? 1f : 0f, Time.unscaledDeltaTime / fadeTime);
            if (!visible) return;

            ScreenPin.Place(cam, target.position, margin * canvas.scaleFactor, out Vector2 screen);
            pin.position = screen;
            int distance = Mathf.RoundToInt(Vector3.Distance(player.transform.position, target.position));
            if (distance == shownDistance) return;
            shownDistance = distance;
            distanceLabel.text = $"{distance} m";
        }
    }
}
