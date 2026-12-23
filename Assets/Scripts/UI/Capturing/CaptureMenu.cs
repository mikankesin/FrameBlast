using System.Collections.Generic;
using FrameBlast.Capturing;
using FrameBlast.Photography;
using FrameBlast.Skills;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>
    /// モンスターを捕まえたときに開く画面。スキルを覚える。
    /// もうスキルを持っていれば、今のスキルと並べて、入れ替えるかを選ぶ。入れ替えなければ、写真は手札に入る。
    /// </summary>
    public class CaptureMenu : GameMenu
    {
        [Header("捕獲")]
        [SerializeField] CaptureCamera captureCamera;
        [SerializeField] PlayerSkills skills;
        [SerializeField] PhotoAlbum album;
        [Tooltip("捕まえてから開くまでの時間（秒）。写真が手元に届くまで見せる（CapturedPhotoEffect）")]
        [SerializeField, Min(0f)] float openDelay = 1.45f;

        [Header("画面")]
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] SkillSlotView newSkill;
        [SerializeField] SkillSlotView currentSkill;
        [Tooltip("もうスキルを持っているときだけ出すもの（今のスキルの札・矢印）")]
        [SerializeField] GameObject comparison;
        [Tooltip("新しいスキルの札とその見出し。比べるものがないときは真ん中に寄せる")]
        [SerializeField] RectTransform newSkillArea;
        [Tooltip("比べるものがないときの、札の横の位置")]
        [SerializeField] float centeredX;
        [SerializeField] MenuButtonView learnButton;
        [SerializeField] TMP_Text learnLabel;
        [SerializeField] MenuButtonView keepButton;

        /// <summary>捕まえて、まだどうするか決めていない写真</summary>
        readonly Queue<Photo> waiting = new Queue<Photo>();
        float comparedX;
        float openTime;

        protected override void Awake()
        {
            base.Awake();
            comparedX = newSkillArea.anchoredPosition.x;
            learnButton.Clicked += Learn;
            keepButton.Clicked += Keep;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            captureCamera.Captured += OnCaptured;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            captureCamera.Captured -= OnCaptured;
        }

        void OnDestroy()
        {
            foreach (Photo photo in waiting) photo.ReleaseImage();
        }

        void OnCaptured(Photo photo)
        {
            waiting.Enqueue(photo);
            openTime = Time.time + openDelay;
        }

        void LateUpdate()
        {
            if (IsOpen)
            {
                // はじめてのスキルは、必ず覚える
                if (CancelPressed && skills.Current != null)
                {
                    Keep();
                    return;
                }
                KeepPlayerStopped();
                return;
            }
            if (waiting.Count > 0 && Time.time >= openTime && CanOpen) OpenMenu();
        }

        void OpenMenu()
        {
            Photo photo = waiting.Peek();
            bool compares = skills.Current != null;
            titleLabel.text = $"{photo.Subject.DisplayName}を捕まえた！";
            newSkill.Bind(skills.Recipes.Learn(photo));
            comparison.SetActive(compares);
            if (compares) currentSkill.Bind(skills.Current);
            newSkillArea.anchoredPosition = new Vector2(compares ? comparedX : centeredX, newSkillArea.anchoredPosition.y);
            learnLabel.text = compares ? "入れ替える" : "スキルを覚える";
            keepButton.gameObject.SetActive(compares);
            Open();
            learnButton.Select();
        }

        void Learn()
        {
            skills.Learn(waiting.Dequeue());
            sounds.Play(UiSound.Fuse);
            Close();
        }

        void Keep()
        {
            album.Add(waiting.Dequeue());
            Close();
        }
    }
}
