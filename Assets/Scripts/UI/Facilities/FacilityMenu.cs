using FrameBlast.Audio;
using FrameBlast.Facilities;
using FrameBlast.Items;
using FrameBlast.Photography;
using FrameBlast.Skills;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.UI
{
    /// <summary>施設（お店・作業台）を使ったときに、その画面を開く</summary>
    public class FacilityMenu : GameMenu
    {
        [Header("施設")]
        [Tooltip("InputSystem_Actions の UI/Equipment。これでも閉じられる")]
        [SerializeField] InputActionReference closeAction;
        [SerializeField] FacilityUser user;
        [SerializeField] PlayerItems items;
        [SerializeField] TradePanel tradePanel;
        [Tooltip("開いている間に流す曲。空なら、そのままの曲を流し続ける")]
        [SerializeField] MusicData music;

        protected override void OnEnable()
        {
            base.OnEnable();
            closeAction.action.Enable();
            user.Used += Use;
        }

        protected override void OnDisable()
        {
            user.Used -= Use;
            MusicArea.FacilityMusic = null;
            base.OnDisable();
        }

        void Use(Facility facility)
        {
            if (!CanOpen) return;
            TradeMode[] modes = CreateModes(facility);
            if (modes == null) return;
            tradePanel.Setup(facility.DisplayName, modes, items);
            Open();
            MusicArea.FacilityMusic = music;
        }

        TradeMode[] CreateModes(Facility facility)
        {
            switch (facility)
            {
                case Shop shop:
                    return new TradeMode[]
                    {
                        new OfferMode("買う", "コインで買い物ができる", "買う", "買いました", UiSound.Trade, shop.Goods, items),
                        new SellPhotoMode(items.GetComponent<PhotoSeller>()),
                        new SellMaterialMode(items),
                    };
                case Workbench workbench:
                    return new TradeMode[]
                    {
                        new OfferMode("クラフト", "素材とコインで、部品や道具を作れる", "作る", "作りました", UiSound.Craft, workbench.Recipes, items),
                        new UpgradeMode(items),
                        new SynthesisMode(items.GetComponent<PlayerSkills>(), items.GetComponent<PhotoAlbum>()),
                    };
                default:
                    return null;
            }
        }

        // CursorLock が同じフレームの Esc を先に見終わるように、LateUpdate で閉じる
        void LateUpdate()
        {
            if (!IsOpen) return;
            if (closeAction.action.WasPressedThisFrame() || CancelPressed) Close();
            else KeepPlayerStopped();
            if (!IsOpen) MusicArea.FacilityMusic = null;
        }
    }
}
