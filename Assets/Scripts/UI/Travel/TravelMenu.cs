using System.Collections;
using System.Collections.Generic;
using FrameBlast.Quests;
using FrameBlast.Travel;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 地図。目印の印が並び、写真に収めたことのある目印を選ぶと、そこへ移動する。
    /// 選んでいる目印の絵には、自分で撮った写真が出る。
    /// </summary>
    public class TravelMenu : GameMenu
    {
        const string TravelHint = "選ぶと、ここへ移動します";
        const string UnknownTitle = "？？？";
        const string UnknownSummary = "目印を見つけて写真に撮ると、ここへ移動できるようになります。";

        [Header("入力")]
        [Tooltip("InputSystem_Actions の UI/Map（開く・閉じる）")]
        [SerializeField] InputActionReference mapAction;

        [Header("地図")]
        [Tooltip("地図の絵。印は、この中に置く")]
        [SerializeField] RectTransform map;
        [Tooltip("地図の絵に写っているワールドの範囲（x, z。m）")]
        [SerializeField] Rect worldArea = new Rect(0f, -512f, 1536f, 1536f);
        [SerializeField] TravelPinView pinPrefab;
        [Tooltip("今いる場所と向きの印")]
        [SerializeField] RectTransform playerMark;
        [Tooltip("今のクエストの行き先の印")]
        [SerializeField] RectTransform questMark;

        [Header("選んでいる目印")]
        [SerializeField] RawImage picture;
        [Tooltip("自分の写真がないときに、絵の上に出す言葉")]
        [SerializeField] TMP_Text pictureNote;
        [SerializeField] TMP_Text regionLabel;
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TMP_Text summaryLabel;
        [SerializeField] TMP_Text hintLabel;
        [SerializeField] TMP_Text countLabel;

        [Header("移動する")]
        [SerializeField] TravelLog log;
        [SerializeField] QuestLog quests;
        [SerializeField] PlayerTravel player;

        readonly List<TravelPinView> pins = new List<TravelPinView>();

        /// <summary>今のシーンに、地図があるか</summary>
        public bool HasMap => TravelPoint.Active.Count > 0;

        protected override void OnEnable()
        {
            base.OnEnable();
            mapAction.action.Enable();
        }

        void LateUpdate()
        {
            bool pressed = mapAction.action.WasPressedThisFrame();
            if (!IsOpen)
            {
                if (pressed) TryOpen();
                return;
            }
            if (pressed || CancelPressed)
            {
                Close();
                return;
            }
            KeepPlayerStopped();
        }

        /// <summary>ほかのメニューを閉じたあとに開く（ポーズから）</summary>
        public void OpenAfterClose() => StartCoroutine(OpenNextFrame());

        IEnumerator OpenNextFrame()
        {
            yield return null;
            TryOpen();
        }

        void TryOpen()
        {
            if (!CanOpen || !HasMap || player.IsTravelling) return;
            // 先に出しておかないと、印の準備（Awake）が動かない
            Open();
            if (pins.Count == 0) Build();

            int known = 0;
            foreach (TravelPinView pin in pins)
            {
                pin.Show(pin.Point, log.CanTravel(pin.Point));
                if (pin.IsKnown) known++;
            }
            countLabel.text = $"見つけた目印　{known} / {pins.Count}";
            playerMark.anchoredPosition = ToMap(player.transform.position);
            playerMark.localRotation = Quaternion.Euler(0f, 0f, -player.transform.eulerAngles.y);
            playerMark.SetAsLastSibling();
            QuestPlace place = quests.FindTarget();
            questMark.gameObject.SetActive(place != null);
            if (place != null) questMark.anchoredPosition = ToMap(place.transform.position);
            questMark.SetAsLastSibling();
            FindNearest().Select();
            log.NotifyMapOpened();
        }

        void Build()
        {
            foreach (TravelPoint point in TravelPoint.Active)
            {
                TravelPinView pin = Instantiate(pinPrefab, map);
                ((RectTransform)pin.transform).anchoredPosition = ToMap(point.Position);
                pin.Show(point, log.CanTravel(point));
                pin.Focused += ShowDetail;
                pin.Chosen += Choose;
                pins.Add(pin);
            }
        }

        /// <summary>ワールドの場所の、地図の上での位置（左下から）</summary>
        Vector2 ToMap(Vector3 position)
        {
            Vector2 place = new Vector2((position.x - worldArea.x) / worldArea.width, (position.z - worldArea.y) / worldArea.height);
            return Vector2.Scale(place, map.rect.size);
        }

        /// <summary>今いる場所にいちばん近い、移動できる目印。1 つもなければ、始めの 1 つ</summary>
        TravelPinView FindNearest()
        {
            TravelPinView nearest = pins[0];
            float best = float.PositiveInfinity;
            foreach (TravelPinView pin in pins)
            {
                float distance = Vector3.Distance(pin.Point.Position, player.transform.position);
                if (!pin.IsKnown || distance >= best) continue;
                nearest = pin;
                best = distance;
            }
            return nearest;
        }

        void ShowDetail(TravelPinView focused)
        {
            foreach (TravelPinView pin in pins) pin.SetFocused(pin == focused);
            focused.transform.SetAsLastSibling();

            TravelPoint point = focused.Point;
            TravelRecord record = log.Find(point);
            Texture image = record != null && record.Picture != null ? record.Picture.Image : null;
            PhotoPictureFitter.Show(picture, image);
            pictureNote.gameObject.SetActive(image == null);
            pictureNote.text = focused.IsKnown ? "まだ写真がありません" : "？";
            regionLabel.text = point.Region;
            titleLabel.text = focused.IsKnown ? point.DisplayName : UnknownTitle;
            summaryLabel.text = focused.IsKnown ? point.Summary : UnknownSummary;
            hintLabel.text = focused.IsKnown ? TravelHint : "";
        }

        void Choose(TravelPinView pin)
        {
            if (!pin.IsKnown)
            {
                sounds.Play(UiSound.Error);
                return;
            }
            Close();
            sounds.Play(UiSound.Start);
            player.GoTo(pin.Point);
        }
    }
}
