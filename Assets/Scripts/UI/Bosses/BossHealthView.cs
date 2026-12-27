using System.Collections.Generic;
using DG.Tweening;
using FrameBlast.Bosses;
using FrameBlast.Combat;
using FrameBlast.Photography;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>
    /// 画面の上に出す、ボスの名前と体力。下の細い線は「構え」の残りで、なくなると倒れる。
    /// 減った分は、少し遅れて縮む。
    /// </summary>
    public class BossHealthView : MonoBehaviour
    {
        [SerializeField] CanvasGroup group;
        [SerializeField] TMP_Text nameLabel;
        [Tooltip("残りの体力。右端のアンカーを動かして長さを変える")]
        [SerializeField] RectTransform fill;
        [Tooltip("減った分。遅れて縮む")]
        [SerializeField] RectTransform trail;
        [Tooltip("構えの残り。真ん中に向かって縮む")]
        [SerializeField] RectTransform posture;
        [Tooltip("段階が変わる場所の目印。足りない分は、増やして使う")]
        [SerializeField] RectTransform mark;
        [Tooltip("燃えている・凍っているなどの状態")]
        [SerializeField] TMP_Text conditionLabel;
        [SerializeField, Min(0.01f)] float fadeTime = 0.5f;
        [Tooltip("減った分が縮み始めるまでの時間（秒）")]
        [SerializeField, Min(0f)] float trailDelay = 0.5f;
        [Tooltip("減った分が縮む速さ（1 秒あたりの割合）")]
        [SerializeField, Min(0.01f)] float trailSpeed = 0.35f;

        readonly List<RectTransform> marks = new List<RectTransform>();
        CombatTarget target;
        BossArmor armor;
        float shownTrail;
        float lastRatio;
        float trailTime;
        ElementCondition? shownCondition;

        void Awake()
        {
            group.alpha = 0f;
            marks.Add(mark);
        }

        void OnEnable()
        {
            BossEncounter.Started += OnStarted;
            BossEncounter.Ended += OnEnded;
        }

        void OnDisable()
        {
            BossEncounter.Started -= OnStarted;
            BossEncounter.Ended -= OnEnded;
            group.DOKill();
        }

        void OnStarted(BossEncounter encounter)
        {
            target = encounter.Boss.GetComponent<CombatTarget>();
            armor = encounter.Boss.GetComponent<BossArmor>();
            nameLabel.text = encounter.BossName;
            shownTrail = lastRatio = 1f;
            PlaceMarks(encounter.Boss.TryGetComponent(out BossPhases phases) ? phases.Thresholds : new float[0]);
            group.DOKill();
            group.DOFade(1f, fadeTime);
        }

        void OnEnded(BossEncounter encounter)
        {
            group.DOKill();
            // 倒した瞬間に 0 になったのが見えるように、少し待ってから消す
            group.DOFade(0f, fadeTime).SetDelay(1.2f);
        }

        void PlaceMarks(float[] ratios)
        {
            for (int i = 0; i < Mathf.Max(ratios.Length, marks.Count); i++)
            {
                if (i == marks.Count) marks.Add(Instantiate(mark, mark.parent));
                marks[i].gameObject.SetActive(i < ratios.Length);
                if (i >= ratios.Length) continue;
                marks[i].anchorMin = new Vector2(ratios[i], 0f);
                marks[i].anchorMax = new Vector2(ratios[i], 1f);
            }
        }

        void LateUpdate()
        {
            if (group.alpha <= 0f) return;
            float ratio = target != null ? target.Health.Ratio : 0f;
            if (ratio < lastRatio) trailTime = Time.time + trailDelay;
            lastRatio = ratio;
            if (Time.time >= trailTime) shownTrail = Mathf.MoveTowards(shownTrail, ratio, trailSpeed * Time.deltaTime);
            fill.anchorMax = new Vector2(ratio, 1f);
            trail.anchorMax = new Vector2(Mathf.Max(shownTrail, ratio), 1f);

            float left = armor != null ? armor.PostureRatio : 0f;
            posture.anchorMin = new Vector2(0.5f - left * 0.5f, 0f);
            posture.anchorMax = new Vector2(0.5f + left * 0.5f, 1f);

            ElementCondition condition = target != null && target.Status != null ? target.Status.Conditions : ElementCondition.None;
            if (shownCondition == condition) return;
            shownCondition = condition;
            conditionLabel.text = PhotoLabels.ConditionNames(condition);
        }

    }
}
