using FrameBlast.Player;
using FrameBlast.Quests;
using FrameBlast.Saving;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>
    /// 今のクエストを、画面の左上に小さく出し、行き先に目印を出す。構えている間は隠す。
    /// 村に着くまでの操作の案内（WayHints）の間は、案内のほうが目印を出すので、こちらは出さない。
    /// </summary>
    public class QuestTrackerView : MonoBehaviour
    {
        [SerializeField] QuestLog log;
        [SerializeField] PlayerAim aim;
        [SerializeField] WayMarkView mark;

        [Header("表示")]
        [SerializeField] CanvasGroup group;
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TMP_Text stepLabel;
        [SerializeField, Min(0.01f)] float fadeTime = 0.25f;

        QuestStep shown;

        void Awake() => group.alpha = 0f;

        void Update()
        {
            QuestRecord tracked = log.Tracked;
            QuestStep step = tracked?.Current;
            bool isHinting = GameSaver.Current != null && GameSaver.Current.IsHinting;
            QuestPlace place = isHinting ? null : log.FindTarget();
            mark.SetTarget(place != null ? place.transform : null, place != null ? place.MarkHeight : 0f);

            // 目的が変わるときは、一度消してから書き直す
            bool visible = step != null && step == shown && !aim.IsAiming;
            group.alpha = Mathf.MoveTowards(group.alpha, visible ? 1f : 0f, Time.deltaTime / fadeTime);
            if (step == null || step == shown || group.alpha > 0f) return;
            shown = step;
            titleLabel.text = tracked.Data.Title;
            stepLabel.text = step.Text;
        }
    }
}
