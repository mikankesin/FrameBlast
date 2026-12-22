using System.Collections.Generic;
using FrameBlast.Photography;
using FrameBlast.Skills;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 合成画面の中身。手札から写真を 1 枚選ぶと、属性が変わったスキルの予告を出し、「合成する」で変える。
    /// スキルは、使い捨てカメラでモンスターを捕まえて覚える（CaptureMenu）。
    /// </summary>
    public class SkillPanel : MonoBehaviour
    {
        [Header("参照")]
        [SerializeField] PlayerSkills skills;
        [SerializeField] PhotoAlbum album;

        [Header("材料")]
        [SerializeField] SkillMaterialView currentSkill;
        [SerializeField] SkillMaterialView photoMaterial;

        [Header("できるスキル")]
        [SerializeField] TMP_Text resultName;
        [SerializeField] TMP_Text resultDescription;
        [SerializeField] TMP_Text resultDetail;
        [SerializeField] Button combineButton;

        [Header("今のスキル")]
        [SerializeField] SkillSlotView slot;

        [Header("手札")]
        [SerializeField] EquipHandPhotoView handPhotoPrefab;
        [SerializeField] RectTransform handContainer;
        [Tooltip("手札が空のときに出すもの")]
        [SerializeField] GameObject emptyHand;

        [Tooltip("できたとき・できないことを押したときの説明")]
        [SerializeField] TMP_Text messageLabel;
        [SerializeField] UiSoundSet sounds;

        readonly List<EquipHandPhotoView> handViews = new List<EquipHandPhotoView>();
        Photo picked;

        void Awake()
        {
            photoMaterial.Clicked += Unpick;
            combineButton.onClick.AddListener(Combine);
        }

        void OnEnable()
        {
            picked = null;
            messageLabel.text = "";
            Refresh();
            FocusDefault();
        }

        void Unpick()
        {
            if (picked == null) return;
            picked = null;
            Finish("", UiSound.Cancel);
        }

        void Pick(Photo photo)
        {
            if (photo == picked)
            {
                Unpick();
                return;
            }
            if (!CanUse(photo))
            {
                Finish(SkillLabels.Message(skills.Current == null ? SynthesisResult.NeedSkill : SynthesisResult.NoChange), UiSound.Error);
                return;
            }
            picked = photo;
            Finish("", UiSound.Confirm);
        }

        void Combine()
        {
            SynthesisResult result = skills.Synthesize(picked);
            if (result != SynthesisResult.Ok)
            {
                Finish(SkillLabels.Message(result), UiSound.Error);
                return;
            }
            picked = null;
            Finish(MessageText.Success($"「{SkillLabels.Name(skills.Current)}」になりました"), UiSound.Fuse);
        }

        void Finish(string message, UiSound sound)
        {
            sounds.Play(sound);
            messageLabel.text = message;
            Refresh();

            // 押したものが消えたり押せなくなったりしたら、ゲームパッドで続けられるように選び直す
            GameObject current = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            bool lost = current == null || !current.activeInHierarchy;
            if (!lost && current.TryGetComponent(out Selectable selectable)) lost = !selectable.IsInteractable();
            if (lost) FocusDefault();
        }

        /// <summary>手札に写真があれば手札の 1 枚目、なければ写真の枠を選ぶ</summary>
        void FocusDefault()
        {
            if (EventSystem.current == null) return;
            bool hasPhotos = album.Photos.Count > 0;
            EventSystem.current.SetSelectedGameObject(hasPhotos ? handViews[0].gameObject : photoMaterial.SelectObject);
        }

        /// <summary>photo を合成すると、今のスキルが変わるか</summary>
        bool CanUse(Photo photo) => skills.Recipes.ChangeElement(skills.Current, photo) != null;

        void Refresh()
        {
            PhotoSkill current = skills.Current;
            currentSkill.Bind(current?.CapturePhoto, current != null ? SkillLabels.Name(current) : "");
            photoMaterial.Bind(picked);
            slot.Bind(current, skills.ButtonName);
            RefreshResult(current);
            RefreshHand();
        }

        void RefreshResult(PhotoSkill current)
        {
            PhotoSkill next = skills.Recipes.ChangeElement(current, picked);
            combineButton.interactable = next != null;
            resultName.text = next != null ? SkillLabels.Name(next) : "？";
            resultDetail.text = next != null ? SkillLabels.ElementDetail(next) : "";
            if (current == null) resultDescription.text = "使い捨てカメラでモンスターを捕まえると、スキルを覚えます";
            else if (next == null) resultDescription.text = "手札から、写真を 1 枚選んでください";
            else resultDescription.text = $"今は　{SkillLabels.ElementDetail(current)}";
        }

        void RefreshHand()
        {
            IReadOnlyList<Photo> photos = album.Photos;
            while (handViews.Count < photos.Count)
            {
                EquipHandPhotoView view = Instantiate(handPhotoPrefab, handContainer);
                view.Clicked += Pick;
                handViews.Add(view);
            }
            for (int i = 0; i < handViews.Count; i++)
            {
                bool used = i < photos.Count;
                handViews[i].gameObject.SetActive(used);
                // 選んだ写真と、合成しても変わらない写真は、薄く出す
                if (used) handViews[i].Bind(photos[i], photos[i] != picked && CanUse(photos[i]));
            }
            emptyHand.SetActive(photos.Count == 0);
        }
    }
}
