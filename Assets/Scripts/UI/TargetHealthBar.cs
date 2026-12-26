using FrameBlast.Combat;
using FrameBlast.Photography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>敵 1 体の体力バー。水びたしなどの状態も文字で出す</summary>
    public class TargetHealthBar : MonoBehaviour
    {
        [Tooltip("残りの体力。右端のアンカーを動かして長さを変える")]
        [SerializeField] RectTransform fill;
        [Tooltip("状態（水びたし・凍結など）の名前")]
        [SerializeField] TMP_Text conditionLabel;

        ElementCondition? shownCondition;

        public void Show(CombatTarget target, Vector3 screenPoint)
        {
            transform.position = new Vector3(screenPoint.x, screenPoint.y, 0f);
            fill.anchorMax = new Vector2(target.Health.Ratio, 1f);

            ElementCondition condition = target.Status != null ? target.Status.Conditions : ElementCondition.None;
            if (shownCondition == condition) return;
            shownCondition = condition;
            conditionLabel.text = PhotoLabels.ConditionNames(condition);
        }
    }
}
