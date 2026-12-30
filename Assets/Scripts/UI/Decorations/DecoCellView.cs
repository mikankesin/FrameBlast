using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>デコの画面で選ぶマス 1 つ（写真・スタンプ・フレーム・柄・色）。音は SelectableSound が鳴らす</summary>
    [RequireComponent(typeof(Button))]
    public class DecoCellView : MonoBehaviour, IPointerClickHandler, ISubmitHandler
    {
        [Tooltip("絵を出すところ。色のマスでは、この色を変える")]
        [SerializeField] RawImage picture;
        [Tooltip("絵の縦横の比を守るもの。なければ空のまま（枠いっぱいに出す）")]
        [SerializeField] AspectRatioFitter fitter;
        [Tooltip("選んでいるときだけ出す縁")]
        [SerializeField] GameObject selectedOutline;
        [Tooltip("付けている写真などに出す目印。なければ空のまま")]
        [SerializeField] GameObject badge;

        /// <summary>選んだとき。キーかゲームパッドで選んだなら true</summary>
        public event Action<bool> Chosen;

        public RawImage Picture => picture;

        public void Show(Texture texture)
        {
            picture.texture = texture;
            if (fitter != null) fitter.aspectRatio = (float)texture.width / texture.height;
        }

        public void Show(Color color) => picture.color = color;

        public void SetSelected(bool selected) => selectedOutline.SetActive(selected);

        public void SetBadge(bool show)
        {
            if (badge != null) badge.SetActive(show);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left) Chosen?.Invoke(false);
        }

        public void OnSubmit(BaseEventData eventData) => Chosen?.Invoke(true);
    }
}
