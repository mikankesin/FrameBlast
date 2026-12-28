using FrameBlast.Audio;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>攻撃が当たったときの音のセット。属性・コンボごとに決める</summary>
    [CreateAssetMenu(fileName = "HitSoundSet", menuName = "FrameBlast/音/当たった音のセット")]
    public class HitSoundSet : ScriptableObject
    {
        [Header("当たった")]
        [SerializeField] SoundData none;
        [SerializeField] SoundData water;
        [SerializeField] SoundData fire;
        [SerializeField] SoundData thunder;
        [SerializeField] SoundData ice;
        [SerializeField] SoundData leaf;
        [SerializeField] SoundData gravity;
        [SerializeField] SoundData light;
        [SerializeField] SoundData shadow;

        [Header("状態が変わった")]
        [Tooltip("凍結が、時間がたって解けた。反応が起きたときの音は、反応のデータ（ElementReaction）にある")]
        [SerializeField] SoundData thawed;

        [Header("コンボ")]
        [SerializeField] SoundData press;
        [SerializeField] SoundData topple;
        [SerializeField] SoundData focusFire;

        public SoundData Thawed => thawed;

        public SoundData ForHit(Element element)
        {
            switch (element)
            {
                case Element.Water: return water;
                case Element.Fire: return fire;
                case Element.Thunder: return thunder;
                case Element.Ice: return ice;
                case Element.Leaf: return leaf;
                case Element.Gravity: return gravity;
                case Element.Light: return light;
                case Element.Shadow: return shadow;
                default: return none;
            }
        }

        public SoundData ForCombo(ComboKind combo)
        {
            switch (combo)
            {
                case ComboKind.Press: return press;
                case ComboKind.Topple: return topple;
                case ComboKind.FocusFire: return focusFire;
                default: return null;
            }
        }
    }
}
