using FrameBlast.Audio;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>攻撃が当たったときの音のセット。属性・状態の変化・コンボごとに決める</summary>
    [CreateAssetMenu(fileName = "HitSoundSet", menuName = "FrameBlast/音/当たった音のセット")]
    public class HitSoundSet : ScriptableObject
    {
        [Header("当たった")]
        [SerializeField] SoundData none;
        [SerializeField] SoundData water;
        [SerializeField] SoundData fire;
        [SerializeField] SoundData thunder;
        [SerializeField] SoundData ice;

        [Header("状態が変わった")]
        [Tooltip("感電した（水＋雷）")]
        [SerializeField] SoundData shocked;
        [Tooltip("凍結した（水＋氷）")]
        [SerializeField] SoundData frozen;
        [Tooltip("凍結が解けた")]
        [SerializeField] SoundData thawed;
        [Tooltip("火が消えた・水で濡れていたのが火で乾いた")]
        [SerializeField] SoundData steam;

        [Header("コンボ")]
        [SerializeField] SoundData press;
        [SerializeField] SoundData topple;
        [SerializeField] SoundData focusFire;

        public SoundData ForHit(Element element)
        {
            switch (element)
            {
                case Element.Water: return water;
                case Element.Fire: return fire;
                case Element.Thunder: return thunder;
                case Element.Ice: return ice;
                default: return none;
            }
        }

        /// <summary>状態が previous から next に変わったときの音。timedOut は、時間がたって自然に終わったか</summary>
        public SoundData ForChange(ElementCondition previous, ElementCondition next, bool timedOut)
        {
            if (next == ElementCondition.Shocked) return shocked;
            if (next == ElementCondition.Frozen) return frozen;
            if (previous == ElementCondition.Frozen) return thawed;
            bool putOut = next == ElementCondition.None && !timedOut;
            return putOut && (previous == ElementCondition.Burning || previous == ElementCondition.Soaked) ? steam : null;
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
