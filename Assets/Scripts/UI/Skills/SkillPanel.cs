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
    /// 合成画面の中身。手札から写真を 2 枚選ぶと、できるスキルの予告を出し、「合成する」で枠に入れる。
    /// </summary>
    public class SkillPanel : MonoBehaviour
    {
        [Header("参照")]
        [SerializeField] PlayerSkills skills;
        [SerializeField] PhotoAlbum album;

        [Header("材料（1 枚目・2 枚目の順）")]
        [SerializeField] SkillMaterialView[] materials;

        [Header("できるスキル")]
        [SerializeField] TMP_Text resultName;
        [SerializeField] TMP_Text resultDescription;
        [SerializeField] TMP_Text resultDetail;
        [SerializeField] Button combineButton;
        [SerializeField] TMP_Text combineLabel;

        [Header("入れる枠")]
        [SerializeField] SkillSlotView[] slots;

        [Header("手札")]
        [SerializeField] EquipHandPhotoView handPhotoPrefab;
        [SerializeField] RectTransform handContainer;
        [Tooltip("手札が空のときに出すもの")]
        [SerializeField] GameObject emptyHand;

        [Tooltip("できたとき・できないことを押したときの説明")]
        [SerializeField] TMP_Text messageLabel;
        [SerializeField] UiSoundSet sounds;

        readonly List<EquipHandPhotoView> handViews = new List<EquipHandPhotoView>();
        readonly Photo[] picked = new Photo[2];
        int selectedSlot;

        void Awake()
        {
            for (int i = 0; i < materials.Length; i++)
            {
                int index = i;
                materials[i].Clicked += () =>
                {
                    picked[index] = null;
                    Finish("", UiSound.Cancel);
                };
            }
            for (int i = 0; i < slots.Length; i++)
            {
                int slot = i;
                slots[i].Clicked += () =>
                {
                    selectedSlot = slot;
                    Finish("", UiSound.Confirm);
                };
            }
            combineButton.onClick.AddListener(Combine);
        }

        void OnEnable()
        {
            picked[0] = picked[1] = null;
            selectedSlot = Mathf.Max(0, FirstEmptySlot());
            messageLabel.text = "";
            Refresh();
            FocusDefault();
        }

        void Pick(Photo photo)
        {
            int index = System.Array.IndexOf(picked, photo);
            if (index >= 0)
            {
                picked[index] = null;
                Finish("", UiSound.Cancel);
                return;
            }
            if (picked[0] == null)
            {
                if (skills.Recipes.ShapeOf(photo) == null)
                {
                    Finish(SkillLabels.Message(SynthesisResult.NoShape), UiSound.Error);
                    return;
                }
                picked[0] = photo;
            }
            else
            {
                picked[1] = photo;
            }
            Finish("", UiSound.Confirm);
        }

        void Combine()
        {
            SynthesisResult result = skills.Synthesize(selectedSlot, picked[0], picked[1]);
            if (result != SynthesisResult.Ok)
            {
                Finish(SkillLabels.Message(result), UiSound.Error);
                return;
            }

            string made = SkillLabels.Name(skills.SkillAt(selectedSlot));
            picked[0] = picked[1] = null;
            // 続けて作れるように、空いている枠へ進む
            int next = FirstEmptySlot();
            if (next >= 0) selectedSlot = next;
            Finish($"<color=#F2D999>「{made}」ができました</color>", UiSound.Fuse);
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

        /// <summary>手札に写真があれば手札の 1 枚目、なければ材料の枠を選ぶ</summary>
        void FocusDefault()
        {
            if (EventSystem.current == null) return;
            bool hasPhotos = album.Photos.Count > 0;
            EventSystem.current.SetSelectedGameObject(hasPhotos ? handViews[0].gameObject : materials[0].SelectObject);
        }

        int FirstEmptySlot()
        {
            for (int i = 0; i < slots.Length; i++) if (skills.SkillAt(i) == null) return i;
            return -1;
        }

        void Refresh()
        {
            for (int i = 0; i < materials.Length; i++) materials[i].Bind(picked[i]);
            for (int i = 0; i < slots.Length; i++) slots[i].Bind(skills.SkillAt(i), skills.ButtonName(i), i == selectedSlot);
            RefreshResult();
            RefreshHand();
        }

        void RefreshResult()
        {
            PhotoSkill skill = skills.Recipes.Combine(picked[0], picked[1]);
            SkillData shape = skills.Recipes.ShapeOf(picked[0]);
            combineButton.interactable = skill != null;
            combineLabel.text = skills.SkillAt(selectedSlot) != null ? "合成して入れ替える" : "合成する";

            resultName.text = skill != null ? SkillLabels.Name(skill) : shape != null ? shape.DisplayName : "？";
            resultDescription.text = shape != null ? shape.Description : "手札から、写真を 2 枚選んでください";
            resultDetail.text = skill != null ? $"{SkillLabels.Power(skill)}　使える回数 {skill.MaxUses} 回" : shape != null ? "2 枚目の写真で、属性が決まります" : "";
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
                if (used) handViews[i].Bind(photos[i], CanPick(photos[i]));
            }
            emptyHand.SetActive(photos.Count == 0);
        }

        /// <summary>今、材料に選べる写真か。選べない写真は薄く出す</summary>
        bool CanPick(Photo photo)
        {
            if (photo == picked[0] || photo == picked[1]) return false;
            return picked[0] != null || skills.Recipes.ShapeOf(photo) != null;
        }
    }
}
