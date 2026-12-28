using FrameBlast.Skills;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>スキル 1 つの説明の札（図鑑の画面）</summary>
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

        /// <summary>skill が null なら、空の札にする。cooldown は、装備を合わせた待ち時間（秒）</summary>
        public void Bind(PhotoSkill skill, float cooldown, string buttonName = "")
        {
            filled.SetActive(skill != null);
            empty.SetActive(skill == null);
            if (skill == null) return;
            if (keyLabel != null) keyLabel.text = buttonName;
            picture.Show(skill);
            nameLabel.text = SkillLabels.Name(skill);
            detailLabel.text = $"{SkillLabels.Detail(skill, cooldown)}　{SkillLabels.ElementDetail(skill)}";
            descriptionLabel.text = skill.Data.Description;
        }
    }
}
