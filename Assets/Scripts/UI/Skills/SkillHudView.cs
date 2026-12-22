using FrameBlast.Skills;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>遊んでいるときの、スキルの表示（絵・使うボタン）。使ったあとは、影と残りの秒数で待ち時間を見せる</summary>
    public class SkillHudView : MonoBehaviour
    {
        [SerializeField] PlayerSkills skills;
        [Tooltip("スキルがあるときだけ出すもの")]
        [SerializeField] GameObject content;
        [SerializeField] SkillPictureView picture;
        [SerializeField] TMP_Text keyLabel;

        [Header("待ち時間")]
        [Tooltip("待っている間だけ出すもの")]
        [SerializeField] GameObject waiting;
        [Tooltip("絵にかぶせる影。残り時間に合わせて減る（Image Type は Filled）")]
        [SerializeField] Image shade;
        [SerializeField] TMP_Text secondsLabel;

        int shownSeconds = -1;

        void Start()
        {
            skills.Changed += Refresh;
            Refresh();
        }

        void OnDestroy()
        {
            if (skills != null) skills.Changed -= Refresh;
        }

        void Refresh()
        {
            PhotoSkill skill = skills.Current;
            content.SetActive(skill != null);
            if (skill == null) return;
            picture.Show(skill);
            keyLabel.text = skills.ButtonName;
            UpdateWaiting();
        }

        void LateUpdate()
        {
            if (skills.Current != null) UpdateWaiting();
        }

        void UpdateWaiting()
        {
            float left = skills.CooldownLeft;
            bool isWaiting = left > 0f;
            if (waiting.activeSelf != isWaiting) waiting.SetActive(isWaiting);
            if (!isWaiting) return;

            shade.fillAmount = left / skills.Current.Data.Cooldown;
            int seconds = Mathf.CeilToInt(left);
            if (seconds == shownSeconds) return;
            shownSeconds = seconds;
            secondsLabel.text = seconds.ToString();
        }
    }
}
