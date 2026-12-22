using FrameBlast.Skills;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>遊んでいるときに出す、スキル 1 つの表示（絵・使うボタン・残りの回数）</summary>
    public class SkillHudSlotView : MonoBehaviour
    {
        [SerializeField] SkillPictureView picture;
        [SerializeField] TMP_Text keyLabel;
        [SerializeField] TMP_Text usesLabel;

        /// <summary>スキルがなければ隠す</summary>
        public void Bind(PhotoSkill skill, string buttonName)
        {
            gameObject.SetActive(skill != null);
            if (skill == null) return;
            picture.Show(skill);
            keyLabel.text = buttonName;
            usesLabel.text = skill.RemainingUses.ToString();
        }
    }
}
