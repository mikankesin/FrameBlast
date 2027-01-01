using FrameBlast.Abilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>遊び方メモの「モード」の 1 行。能力 1 つ分</summary>
    public class ModeNoteRow : MonoBehaviour
    {
        const string AlwaysTitle = "いつでも";
        const string UnknownTitle = "？？？";
        const string UnknownText = "まだ手に入れていない";

        [SerializeField] Image picture;
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text descriptionLabel;

        public void Show(CameraAbilityData ability, bool owned)
        {
            picture.sprite = ability.Picture;
            picture.enabled = owned;
            titleLabel.text = !owned ? UnknownTitle : ability.IsMode ? ability.ModeName : AlwaysTitle;
            nameLabel.text = owned ? ability.DisplayName : "";
            descriptionLabel.text = owned ? ability.Description : UnknownText;
        }
    }
}
