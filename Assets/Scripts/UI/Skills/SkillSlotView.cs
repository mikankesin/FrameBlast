using System;
using FrameBlast.Skills;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>合成画面に出す、スキルの枠 1 つ。押すと、作ったスキルを入れる枠になる</summary>
    public class SkillSlotView : MonoBehaviour
    {
        [SerializeField] Button button;
        [Tooltip("選んでいるときだけ出す縁")]
        [SerializeField] GameObject selectedOutline;
        [Tooltip("使うボタンの名前")]
        [SerializeField] TMP_Text keyLabel;
        [Tooltip("スキルがあるときだけ出すもの")]
        [SerializeField] GameObject filled;
        [SerializeField] SkillPictureView picture;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text detailLabel;

        public event Action Clicked;

        void Awake()
        {
            button.onClick.AddListener(() => Clicked?.Invoke());
        }

        public void Bind(PhotoSkill skill, string buttonName, bool selected)
        {
            selectedOutline.SetActive(selected);
            keyLabel.text = buttonName;
            filled.SetActive(skill != null);
            if (skill == null)
            {
                nameLabel.text = "空き";
                detailLabel.text = "";
                return;
            }
            picture.Show(skill);
            nameLabel.text = SkillLabels.Name(skill);
            detailLabel.text = $"{SkillLabels.Power(skill)}　残り {skill.RemainingUses} / {skill.MaxUses} 回";
        }
    }
}
