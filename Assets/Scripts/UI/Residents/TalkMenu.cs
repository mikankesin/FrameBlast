using System.Collections.Generic;
using System.Linq;
using FrameBlast.Items;
using FrameBlast.Photography;
using FrameBlast.Residents;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 住人との会話の画面。台詞を 1 つずつ出し、頼みごとに合う写真が手札にあれば、最後に渡す写真を選ばせる。
    /// 話しかけるのと同じボタン・決定・クリックのどれでも進む。
    /// </summary>
    public class TalkMenu : GameMenu
    {
        [Header("入力")]
        [Tooltip("InputSystem_Actions の Player/Interact。会話を進めるのにも使う")]
        [SerializeField] InputActionReference interactAction;

        [Header("台詞")]
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text lineLabel;
        [Tooltip("画面全体の、押すと進むところ")]
        [SerializeField] Button nextButton;
        [Tooltip("台詞が出終わったら出す、続きの印")]
        [SerializeField] GameObject nextMark;
        [Tooltip("文字が出る速さ（1 秒あたりの文字数）")]
        [SerializeField, Min(1f)] float charactersPerSecond = 45f;
        [Tooltip("頼まれている写真の条件")]
        [SerializeField] TMP_Text wishLabel;
        [SerializeField] GameObject wishRoot;

        [Header("写真を渡す")]
        [SerializeField] GameObject giveRoot;
        [SerializeField] RectTransform photoContainer;
        [SerializeField] EquipHandPhotoView photoPrefab;
        [SerializeField] Button laterButton;
        [SerializeField] string giveLine = "どの写真を渡す？";

        [Header("プレイヤー")]
        [SerializeField] PhotoAlbum album;
        [SerializeField] PlayerItems items;

        readonly List<string> lines = new List<string>();
        InputAction advanceAction;
        Resident resident;
        int index;
        float shownCharacters;
        int openedFrame;
        bool canGive;

        protected override void Awake()
        {
            base.Awake();
            // 開いている間は Player の操作を止めるので、同じボタンを別に用意して読む
            advanceAction = interactAction.action.Clone();
            nextButton.onClick.AddListener(Advance);
            laterButton.onClick.AddListener(Close);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            Resident.Talked += OnTalked;
        }

        protected override void OnDisable()
        {
            Resident.Talked -= OnTalked;
            advanceAction.Disable();
            base.OnDisable();
        }

        void OnDestroy() => advanceAction?.Dispose();

        void OnTalked(Resident talked)
        {
            if (!CanOpen) return;
            resident = talked;
            nameLabel.text = resident.Data.DisplayName;
            openedFrame = Time.frameCount;
            advanceAction.Enable();
            Open();
            ShowLines(resident.Talk());
        }

        void ShowLines(IEnumerable<string> newLines)
        {
            lines.Clear();
            lines.AddRange(newLines);
            giveRoot.SetActive(false);
            nextButton.gameObject.SetActive(true);
            Select(nextButton.gameObject);
            // 頼まれている間は、条件をいつでも見えるようにする
            wishRoot.SetActive(resident.IsWaiting);
            wishLabel.text = resident.Data.Wish.Label;
            canGive = resident.IsWaiting;
            index = 0;
            ShowLine();
        }

        void ShowLine()
        {
            lineLabel.text = index < lines.Count ? lines[index] : "";
            lineLabel.maxVisibleCharacters = 0;
            shownCharacters = 0f;
            nextMark.SetActive(false);
            lineLabel.ForceMeshUpdate();
        }

        bool IsLineFinished => lineLabel.maxVisibleCharacters >= lineLabel.textInfo.characterCount;

        /// <summary>出ている途中なら全部出し、出終わっていれば次の台詞に進む</summary>
        void Advance()
        {
            if (!IsLineFinished)
            {
                FinishLine();
                return;
            }
            sounds.Play(UiSound.Page);
            index++;
            if (index < lines.Count) ShowLine();
            else if (canGive && FindMatches().Count > 0) ShowChoices();
            else Close();
        }

        void FinishLine()
        {
            shownCharacters = lineLabel.textInfo.characterCount;
            lineLabel.maxVisibleCharacters = lineLabel.textInfo.characterCount;
            nextMark.SetActive(true);
        }

        List<Photo> FindMatches() => album.Photos.Where(photo => resident.Data.Wish.Matches(photo)).ToList();

        void ShowChoices()
        {
            lineLabel.text = giveLine;
            lineLabel.maxVisibleCharacters = int.MaxValue;
            nextMark.SetActive(false);
            nextButton.gameObject.SetActive(false);
            giveRoot.SetActive(true);
            ClearChoices();
            EquipHandPhotoView first = null;
            foreach (Photo photo in FindMatches())
            {
                EquipHandPhotoView view = Instantiate(photoPrefab, photoContainer);
                view.Bind(photo, true);
                view.Clicked += Give;
                if (first == null) first = view;
            }
            Select(first.GetComponentInChildren<Button>().gameObject);
        }

        void ClearChoices()
        {
            foreach (Transform child in photoContainer) Destroy(child.gameObject);
        }

        void Give(Photo photo)
        {
            if (!resident.TryGive(photo, album, items))
            {
                sounds.Play(UiSound.Error);
                return;
            }
            ClearChoices();
            sounds.Play(UiSound.Trade);
            string reward = RewardText();
            ShowLines(reward.Length > 0 ? resident.Data.Thanks.Append(reward) : resident.Data.Thanks);
        }

        string RewardText()
        {
            List<string> names = resident.Data.Rewards.Select(reward => reward.Count > 1 ? $"{reward.Item.DisplayName} ×{reward.Count}" : reward.Item.DisplayName).ToList();
            if (resident.Data.RewardMoney > 0) names.Add($"{resident.Data.RewardMoney} コイン");
            return names.Count > 0 ? MessageText.Success($"お礼に、{string.Join("、", names)} をもらった。") : "";
        }

        static void Select(GameObject target)
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(target);
        }

        // CursorLock が同じフレームの Esc を先に見終わるように、LateUpdate で閉じる
        void LateUpdate()
        {
            if (!IsOpen) return;
            if (CancelPressed)
            {
                Close();
                return;
            }
            KeepPlayerStopped();
            if (giveRoot.activeSelf) return;
            // 話しかけたのと同じ 1 押しで、進んでしまわないようにする
            if (Time.frameCount > openedFrame + 1 && advanceAction.WasPressedThisFrame()) Advance();
            if (!IsOpen || giveRoot.activeSelf || IsLineFinished) return;
            shownCharacters += charactersPerSecond * Time.unscaledDeltaTime;
            lineLabel.maxVisibleCharacters = Mathf.FloorToInt(shownCharacters);
            if (IsLineFinished) FinishLine();
        }
    }
}
