using System;
using FrameBlast.Equipment;
using FrameBlast.Photography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>写真を装備する枠 1 つの表示と操作</summary>
    public class EquipPhotoSlotView : MonoBehaviour
    {
        [Header("写真")]
        [Tooltip("枠を選ぶボタン（写真全体）")]
        [SerializeField] Button selectButton;
        [Tooltip("選んでいるときだけ出す縁")]
        [SerializeField] GameObject selectedOutline;
        [Tooltip("フレーム。FrameData の色に染める")]
        [SerializeField] Image frameImage;
        [Tooltip("フレームがないときの色")]
        [SerializeField] Color noFrameColor = new Color(0.97f, 0.965f, 0.95f);
        [Tooltip("写真があるときだけ出すもの")]
        [SerializeField] GameObject filled;
        [Tooltip("写真がないときだけ出すもの")]
        [SerializeField] GameObject empty;
        [SerializeField] RawImage picture;

        [Header("説明")]
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text statsLabel;

        [Header("ボタン")]
        [SerializeField] Button frameButton;
        [SerializeField] TMP_Text frameLabel;
        [SerializeField] FocusNotifier frameFocus;
        [SerializeField] Button removeButton;
        [SerializeField] FocusNotifier removeFocus;

        public event Action SelectClicked;
        public event Action FrameClicked;
        public event Action RemoveClicked;
        public event Action FrameFocused;
        public event Action RemoveFocused;
        public event Action Unfocused;

        public GameObject SelectObject => selectButton.gameObject;

        void Awake()
        {
            selectButton.onClick.AddListener(() => SelectClicked?.Invoke());
            frameButton.onClick.AddListener(() => FrameClicked?.Invoke());
            removeButton.onClick.AddListener(() => RemoveClicked?.Invoke());
            frameFocus.Focused += () => FrameFocused?.Invoke();
            frameFocus.Unfocused += () => Unfocused?.Invoke();
            removeFocus.Focused += () => RemoveFocused?.Invoke();
            removeFocus.Unfocused += () => Unfocused?.Invoke();
        }

        public void Bind(Photo photo, FrameData frame, PhotoEquipRules rules, bool selected)
        {
            bool hasPhoto = photo != null;
            selectedOutline.SetActive(selected);
            filled.SetActive(hasPhoto);
            empty.SetActive(!hasPhoto);
            frameImage.color = frame != null ? frame.Color : noFrameColor;
            frameLabel.text = $"{(frame != null ? frame.DisplayName : "フレームなし")}　{rules.RateOf(frame) * 100f:0}%";
            removeButton.interactable = hasPhoto;

            if (!hasPhoto)
            {
                nameLabel.text = "写真なし";
                statsLabel.text = "";
                return;
            }

            PhotoPictureFitter.Show(picture, photo.Image);
            string part = PhotoLabels.PartName(photo.Part);
            nameLabel.text = $"{photo.Subject.DisplayName}<size=75%>　{(part.Length > 0 ? part + "・" : "")}写り {photo.Quality * 100f:0}%</size>";
            statsLabel.text = $"攻撃 {EquipmentLabels.Value(PlayerStat.Attack, rules.Attack(photo, frame))}　速さ {EquipmentLabels.Value(PlayerStat.Speed, rules.Speed(photo, frame))}";
        }
    }
}
