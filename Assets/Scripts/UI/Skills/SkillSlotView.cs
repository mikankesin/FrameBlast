using FrameBlast.Skills;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>合成画面に出す、今持っているスキル</summary>
    public class SkillSlotView : MonoBehaviour
    {
        [Tooltip("使うボタンの名前")]
        [SerializeField] TMP_Text keyLabel;
        [Tooltip("スキルがあるときだけ出すもの")]
        [SerializeField] GameObject filled;
        [Tooltip("スキルがないときだけ出すもの")]
        [SerializeField] GameObject empty;
        [SerializeField] SkillPictureView picture;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text detailLabel;
        [SerializeField] TMP_Text descriptionLabel;

        public void Bind(PhotoSkill skill, string buttonName)
        {
            filled.SetActive(skill != null);
            empty.SetActive(skill == null);
            if (skill == null) return;
            keyLabel.text = buttonName;
            picture.Show(skill);
            nameLabel.text = SkillLabels.Name(skill);
            detailLabel.text = SkillLabels.Detail(skill);
            descriptionLabel.text = skill.Data.Description;
        }
    }
}
