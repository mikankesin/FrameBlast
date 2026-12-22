using FrameBlast.Facilities;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>近くの施設の名前と、使うボタンを出す</summary>
    public class FacilityPromptView : MonoBehaviour
    {
        [SerializeField] FacilityUser user;
        [Tooltip("使える施設があるときだけ出すもの")]
        [SerializeField] GameObject content;
        [SerializeField] TMP_Text keyLabel;
        [SerializeField] TMP_Text nameLabel;

        Facility shown;

        void Start()
        {
            keyLabel.text = user.ButtonName;
            content.SetActive(false);
        }

        void LateUpdate()
        {
            if (shown == user.Current) return;
            shown = user.Current;
            content.SetActive(shown != null);
            if (shown != null) nameLabel.text = $"{shown.DisplayName}<size=80%>　{shown.ActionText}</size>";
        }
    }
}
