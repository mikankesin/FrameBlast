using FrameBlast.Items;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>ロックオンしているアイテム 1 つに付ける枠。付いた瞬間は、外から縮んでくる</summary>
    public class ItemLockMarkerView : MonoBehaviour
    {
        [Tooltip("アイテムを囲む枠。大きさは距離で変わる")]
        [SerializeField] RectTransform frame;
        [Tooltip("珍しさの色を付けるもの")]
        [SerializeField] Graphic[] tinted;
        [SerializeField] TMP_Text nameLabel;
        [Tooltip("名前と、その背景")]
        [SerializeField] GameObject nameRoot;
        [SerializeField] CanvasGroup group;

        [Header("大きさ")]
        [Tooltip("アイテムを囲む大きさ（m）")]
        [SerializeField, Min(0.1f)] float worldSize = 0.9f;
        [SerializeField, Min(1f)] float minSize = 44f;
        [SerializeField, Min(1f)] float maxSize = 170f;

        [Header("付くとき")]
        [Tooltip("縮んで止まるまでの時間（秒）")]
        [SerializeField, Min(0.01f)] float lockTime = 0.18f;
        [Tooltip("縮みはじめの大きさ（倍）")]
        [SerializeField, Min(1f)] float startScale = 2f;

        float age;

        public void Begin(ItemPickup pickup)
        {
            age = 0f;
            nameLabel.text = pickup.Item.DisplayName;
            foreach (Graphic graphic in tinted) graphic.color = pickup.Item.Rarity.Color();
        }

        /// <summary>名前を出すか。近くに並んでいるときは、重ならないように 1 つだけ出す</summary>
        public void SetNameVisible(bool visible)
        {
            if (nameRoot.activeSelf != visible) nameRoot.SetActive(visible);
        }

        /// <param name="screen">画面上の位置（z はカメラからの距離）</param>
        /// <param name="pixelsPerMeter">その距離で、1 m が画面の何ピクセルか</param>
        /// <param name="canvasScale">Canvas の拡大率</param>
        public void Track(Vector3 screen, float pixelsPerMeter, float canvasScale)
        {
            age += Time.deltaTime;
            float t = Mathf.Clamp01(age / lockTime);
            float eased = 1f - (1f - t) * (1f - t);

            transform.position = new Vector3(screen.x, screen.y, 0f);
            float size = Mathf.Clamp(worldSize * pixelsPerMeter / canvasScale, minSize, maxSize);
            frame.sizeDelta = Vector2.one * (size * Mathf.Lerp(startScale, 1f, eased));
            group.alpha = t;
        }
    }
}
