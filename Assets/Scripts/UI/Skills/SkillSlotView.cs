using FrameBlast.Bestiary;
using FrameBlast.Photography;
using FrameBlast.Skills;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>モンスターの技の説明の札（図鑑の画面）</summary>
    public class SkillSlotView : MonoBehaviour
    {
        [Tooltip("技が分かっているときだけ出すもの")]
        [SerializeField] GameObject filled;
        [Tooltip("まだ分からないときだけ出すもの")]
        [SerializeField] GameObject empty;
        [Tooltip("いちばん写りの良い写真。まだなければ隠す")]
        [SerializeField] RawImage picture;
        [SerializeField] GameObject pictureFrame;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text detailLabel;
        [SerializeField] TMP_Text descriptionLabel;

        /// <summary>まだ撮ったことのないモンスターなら、空の札にする</summary>
        public void Bind(MonsterRecord record, SkillRecipeBook recipes)
        {
            SkillData skill = record.IsKnown ? recipes.SkillFrom(record.Page.Monster) : null;
            filled.SetActive(skill != null);
            empty.SetActive(skill == null);
            if (skill == null) return;

            Photo best = record.BestPhoto;
            pictureFrame.SetActive(best != null);
            if (best != null) PhotoPictureFitter.Show(picture, best.Image);
            nameLabel.text = skill.DisplayName;
            detailLabel.text = SkillLabels.BookPower(record, recipes);
            descriptionLabel.text = skill.Description;
        }
    }
}
