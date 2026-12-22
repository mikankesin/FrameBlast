using FrameBlast.Audio;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>画面の操作の音のセット。全部の画面で同じものを使う</summary>
    [CreateAssetMenu(fileName = "UiSoundSet", menuName = "FrameBlast/音/画面の音のセット")]
    public class UiSoundSet : ScriptableObject
    {
        [Header("操作")]
        [SerializeField] SoundData select;
        [SerializeField] SoundData confirm;
        [SerializeField] SoundData cancel;
        [SerializeField] SoundData open;
        [SerializeField] SoundData page;
        [SerializeField] SoundData change;
        [SerializeField] SoundData error;
        [SerializeField] SoundData start;

        [Header("できたこと")]
        [SerializeField] SoundData equip;
        [SerializeField] SoundData unequip;
        [SerializeField] SoundData trade;
        [SerializeField] SoundData craft;
        [SerializeField] SoundData upgrade;
        [SerializeField] SoundData fuse;

        public void Play(UiSound kind) => SoundPlayer.Play(Find(kind));

        SoundData Find(UiSound kind)
        {
            switch (kind)
            {
                case UiSound.Select: return select;
                case UiSound.Confirm: return confirm;
                case UiSound.Cancel: return cancel;
                case UiSound.Open: return open;
                case UiSound.Page: return page;
                case UiSound.Change: return change;
                case UiSound.Error: return error;
                case UiSound.Start: return start;
                case UiSound.Equip: return equip;
                case UiSound.Unequip: return unequip;
                case UiSound.Trade: return trade;
                case UiSound.Craft: return craft;
                case UiSound.Upgrade: return upgrade;
                case UiSound.Fuse: return fuse;
                default: return null;
            }
        }
    }
}
