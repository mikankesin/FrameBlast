using System;
using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Abilities
{
    /// <summary>プレイヤーが手に入れた、カメラの能力。最初は何もなく、ダンジョンの宝箱などで 1 つずつ増える</summary>
    [DisallowMultipleComponent]
    public class PlayerAbilities : MonoBehaviour
    {
        [Tooltip("始めから持っている能力。仕掛けを試すシーンだけで使う（ふだんは空）")]
        [SerializeField] List<CameraAbilityData> startingAbilities = new List<CameraAbilityData>();

        readonly List<CameraAbilityData> owned = new List<CameraAbilityData>();

        /// <summary>今シーンにいるプレイヤーの能力。いなければ null</summary>
        public static PlayerAbilities Current { get; private set; }

        /// <summary>新しく手に入れたとき（セーブから戻したときは呼ばない）</summary>
        public event Action<CameraAbilityData> Unlocked;

        /// <summary>持っている能力（手に入れた順）</summary>
        public IReadOnlyList<CameraAbilityData> Owned => owned;

        void Awake()
        {
            foreach (CameraAbilityData ability in startingAbilities) Add(ability);
        }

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

        public bool Has(CameraAbilityData ability) => owned.Contains(ability);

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
            if (ability == null || Has(ability)) return false;
            owned.Add(ability);
            return true;
        }
    }
}
