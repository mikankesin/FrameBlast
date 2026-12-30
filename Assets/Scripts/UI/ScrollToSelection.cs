using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 長い一覧で、選んでいる行がいつも見えるように送る。
    /// マウスのホイールで送るのは ScrollRect がする。ポーズ中も動く
    /// </summary>
    [RequireComponent(typeof(ScrollRect))]
    public class ScrollToSelection : MonoBehaviour
    {
        [Tooltip("選んでいる行の上下に、これだけ余裕を残して止まる")]
        [SerializeField, Min(0f)] float margin = 72f;
        [Tooltip("送る速さ。大きいほど、すぐに追いつく")]
        [SerializeField, Min(1f)] float speed = 16f;

        ScrollRect scroll;
        GameObject selected;
        float target;
        bool isMoving;

        void Awake()
        {
            scroll = GetComponent<ScrollRect>();
        }

        void OnEnable()
        {
            selected = null;
            isMoving = false;
        }

        void LateUpdate()
        {
            GameObject current = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            if (current != selected)
            {
                bool isFirst = selected == null;
                selected = current;
                if (current != null && current.transform.IsChildOf(scroll.content)) Follow((RectTransform)current.transform, isFirst);
            }
            if (!isMoving) return;
            // 送っている途中でホイールを回したら、そちらにまかせる
            if (scroll.velocity.sqrMagnitude > 1f)
            {
                isMoving = false;
                return;
            }
            Vector2 position = scroll.content.anchoredPosition;
            position.y = Mathf.Lerp(position.y, target, 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime));
            if (Mathf.Abs(position.y - target) < 0.5f)
            {
                position.y = target;
                isMoving = false;
            }
            scroll.content.anchoredPosition = position;
        }

        /// <summary>行が見える所まで送る。はじめに開いたときは、すぐにそこへ合わせる</summary>
        void Follow(RectTransform row, bool instantly)
        {
            // 行を作ったばかりだと、並べ終わっていない
            LayoutRebuilder.ForceRebuildLayoutImmediate(scroll.content);
            Rect view = scroll.viewport.rect;
            float hidden = Mathf.Max(0f, scroll.content.rect.height - view.height);
            Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(scroll.content, row);
            float top = -bounds.max.y - margin;
            float bottom = -bounds.min.y + margin - view.height;
            float now = scroll.content.anchoredPosition.y;
            float next = now;
            if (now > top) next = top;
            else if (now < bottom) next = bottom;
            next = Mathf.Clamp(next, 0f, hidden);
            if (Mathf.Approximately(next, now)) return;

            scroll.velocity = Vector2.zero;
            target = next;
            isMoving = !instantly;
            if (instantly) scroll.content.anchoredPosition = new Vector2(scroll.content.anchoredPosition.x, next);
        }
    }
}
