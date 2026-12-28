using System.Collections.Generic;
using FrameBlast.Abilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// カメラの新しい能力を手に入れたときに開く画面。何ができるようになったかを、写真と文で伝える。
    /// 借りた能力が、クリアして自分のものになったときにも開く。
    /// </summary>
    public class AbilityMenu : GameMenu
    {
        [Header("能力")]
        [SerializeField] PlayerAbilities abilities;
        [SerializeField] Image picture;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text summaryLabel;
        [SerializeField] TMP_Text descriptionLabel;
        [SerializeField] MenuButtonView okButton;
        [Tooltip("モードとして選ぶ能力の、説明の最後に出す文。{0} はボタン、{1} はモードの名前")]
        [SerializeField] string modeNote = "カメラを構えて {0} で「{1}」に切り替える。";
        [Tooltip("借りた能力の、説明の下に出す文")]
        [SerializeField, TextArea] string borrowedNote = "ヌシを倒すと、自分のものになる。\nその前にダンジョンを出ると、なくなってしまう。";
        [Tooltip("自分のものになったときに出す文")]
        [SerializeField, TextArea] string keptNote = "これからは、どこでも使える。";
        [Tooltip("自分のものになったときの、見出し")]
        [SerializeField] string keptSummary = "自分のものになった！";

        /// <summary>手に入れて、まだ見せていない能力</summary>
        readonly Queue<CameraAbilityData> waiting = new Queue<CameraAbilityData>();
        /// <summary>借りたときに見せた能力。もう一度出すのは、自分のものになったとき</summary>
        readonly HashSet<CameraAbilityData> shown = new HashSet<CameraAbilityData>();

        protected override void Awake()
        {
            base.Awake();
            okButton.Clicked += Close;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            abilities.Unlocked += waiting.Enqueue;
            abilities.Kept += waiting.Enqueue;
        }

        protected override void OnDisable()
        {
            abilities.Unlocked -= waiting.Enqueue;
            abilities.Kept -= waiting.Enqueue;
            shown.Clear();
            base.OnDisable();
        }

        void LateUpdate()
        {
            if (IsOpen)
            {
                if (CancelPressed) Close();
                else KeepPlayerStopped();
                return;
            }
            if (waiting.Count > 0 && CanOpen) Show(waiting.Dequeue());
        }

        void Show(CameraAbilityData ability)
        {
            picture.sprite = ability.Picture;
            picture.enabled = ability.Picture != null;
            nameLabel.text = ability.DisplayName;
            bool isKept = !shown.Add(ability);
            summaryLabel.text = isKept ? keptSummary : ability.Summary;
            string note = isKept ? keptNote : abilities.IsBorrowed(ability) ? borrowedNote : "";
            string description = ability.Description;
            if (ability.IsMode) description += "\n" + string.Format(modeNote, InputLabels.Of(abilities.GetComponent<PhotoModes>().SwitchAction), ability.ModeName);
            descriptionLabel.text = note == "" ? description : $"{description}\n\n{note}";
            Open();
            sounds.Play(UiSound.Fuse);
            okButton.Select();
        }
    }
}
