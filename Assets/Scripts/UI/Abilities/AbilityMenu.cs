using System.Collections.Generic;
using FrameBlast.Abilities;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>カメラの新しい能力を手に入れたときに開く画面。何ができるようになったかを、写真と文で伝える</summary>
    public class AbilityMenu : GameMenu
    {
        [Header("能力")]
        [SerializeField] PlayerAbilities abilities;
        [SerializeField] Image picture;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text summaryLabel;
        [SerializeField] TMP_Text descriptionLabel;
        [SerializeField] MenuButtonView okButton;

        /// <summary>手に入れて、まだ見せていない能力</summary>
        readonly Queue<CameraAbilityData> waiting = new Queue<CameraAbilityData>();

        protected override void Awake()
        {
            base.Awake();
            okButton.Clicked += Close;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            abilities.Unlocked += waiting.Enqueue;
        }

        protected override void OnDisable()
        {
            abilities.Unlocked -= waiting.Enqueue;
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
            summaryLabel.text = ability.Summary;
            descriptionLabel.text = ability.Description;
            Open();
            sounds.Play(UiSound.Fuse);
            okButton.Select();
        }
    }
}
