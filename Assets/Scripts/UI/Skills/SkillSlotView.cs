using FrameBlast.Skills;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>スキル 1 つの説明の札（合成画面の今のスキル・捕まえたときの新しいスキルと今のスキル）</summary>
    public class SkillSlotView : MonoBehaviour
    {
        [Tooltip("使うボタンの名前。なければ空のまま")]
        [SerializeField] TMP_Text keyLabel;
        [Tooltip("スキルがあるときだけ出すもの")]
        [SerializeField] GameObject filled;
        [Tooltip("スキルがないときだけ出すもの")]
        [SerializeField] GameObject empty;
        [SerializeField] SkillPictureView picture;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text detailLabel;
        [SerializeField] TMP_Text descriptionLabel;

        public void Bind(PhotoSkill skill, string buttonName = "")
        {
            filled.SetActive(skill != null);
            empty.SetActive(skill == null);
            if (skill == null) return;
            if (keyLabel != null) keyLabel.text = buttonName;
            picture.Show(skill);
            nameLabel.text = SkillLabels.Name(skill);
            detailLabel.text = $"{SkillLabels.Detail(skill)}　{SkillLabels.ElementDetail(skill)}";
            descriptionLabel.text = skill.Data.Description;
        }
    }
}
