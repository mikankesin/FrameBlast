using System;
using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Abilities
{
    /// <summary>プレイヤーが手に入れた、カメラの能力。最初は何もなく、ダンジョンの宝箱などで 1 つずつ増える</summary>
    [DisallowMultipleComponent]
    public class PlayerAbilities : MonoBehaviour
    {
        [Tooltip("このシーンの中だけで使える能力。手に入れたことにはならず、外には持ち出せない（ヌシの間や、仕掛けを試すシーンで使う）")]
        [SerializeField] List<CameraAbilityData> startingAbilities = new List<CameraAbilityData>();

        readonly List<CameraAbilityData> owned = new List<CameraAbilityData>();

        /// <summary>今シーンにいるプレイヤーの能力。いなければ null</summary>
        public static PlayerAbilities Current { get; private set; }

        /// <summary>新しく手に入れたとき（セーブから戻したときは呼ばない）</summary>
        public event Action<CameraAbilityData> Unlocked;

        /// <summary>手に入れた能力（手に入れた順）。シーンの中だけで使えるものは入らない</summary>
        public IReadOnlyList<CameraAbilityData> Owned => owned;

        void OnEnable()
        {
            Current = this;
        }

        void OnDisable()
        {
            if (Current == this) Current = null;
        }

        /// <summary>required がいる仕掛けを、今使えるか。required が null なら、いつでも使える</summary>
        public static bool Allows(CameraAbilityData required)
        {
            return required == null || (Current != null && Current.Has(required));
        }

        /// <summary>今使えるか。シーンの中だけで使えるものも含む</summary>
        public bool Has(CameraAbilityData ability) => owned.Contains(ability) || startingAbilities.Contains(ability);

        /// <summary>能力を手に入れる。もう持っていれば何もしない</summary>
        public void Unlock(CameraAbilityData ability)
        {
            if (Add(ability)) Unlocked?.Invoke(ability);
        }

        /// <summary>セーブから戻す</summary>
        public void Restore(IEnumerable<CameraAbilityData> abilities)
        {
            foreach (CameraAbilityData ability in abilities) Add(ability);
        }

        bool Add(CameraAbilityData ability)
        {
            if (ability == null || owned.Contains(ability)) return false;
            owned.Add(ability);
            return true;
        }
    }
}
