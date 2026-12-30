using System;
using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Abilities
{
    /// <summary>
    /// プレイヤーが手に入れた、カメラの能力。最初は何もなく、ダンジョンの宝箱などで 1 つずつ増える。
    /// ダンジョンの宝箱で取った能力は「借りている」だけで、クリアすると自分のものになる（KeepBorrowed）。
    /// クリアしないでダンジョンを出ると、セーブに残らないので、なくなる。
    /// </summary>
    [DisallowMultipleComponent]
    public class PlayerAbilities : MonoBehaviour
    {
        [Tooltip("このシーンの中だけで使える能力。手に入れたことにはならず、外には持ち出せない（ヌシの間や、仕掛けを試すシーンで使う）")]
        [SerializeField] List<CameraAbilityData> startingAbilities = new List<CameraAbilityData>();
        [Tooltip("写真とスキルの属性を使うのにいる能力。手に入れるまでは、何を撮っても無属性になる。空なら、始めから使える")]
        [SerializeField] CameraAbilityData elementAbility;

        readonly List<CameraAbilityData> owned = new List<CameraAbilityData>();
        readonly List<CameraAbilityData> borrowed = new List<CameraAbilityData>();

        /// <summary>今シーンにいるプレイヤーの能力。いなければ null</summary>
        public static PlayerAbilities Current { get; private set; }

        /// <summary>新しく手に入れたとき。借りたときも呼ぶ（セーブから戻したときは呼ばない）</summary>
        public event Action<CameraAbilityData> Unlocked;
        /// <summary>借りていた能力が、自分のものになったとき</summary>
        public event Action<CameraAbilityData> Kept;

        /// <summary>使える能力が増えたとき。セーブから戻したときも呼ぶ</summary>
        public event Action Changed;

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

        /// <summary>写真とスキルの属性を、今使えるか</summary>
        public static bool AllowsElements => Current == null || Allows(Current.elementAbility);

        /// <summary>今使えるか。シーンの中だけで使えるものや、借りているものも含む</summary>
        public bool Has(CameraAbilityData ability) => owned.Contains(ability) || borrowed.Contains(ability) || startingAbilities.Contains(ability);

        /// <summary>借りているだけで、まだ自分のものになっていないか</summary>
        public bool IsBorrowed(CameraAbilityData ability) => borrowed.Contains(ability);

        /// <summary>まだ自分のものになっていない、借りている能力があるか</summary>
        public bool HasBorrowed => borrowed.Count > 0;

        /// <summary>能力を手に入れる。もう持っていれば何もしない</summary>
        public void Unlock(CameraAbilityData ability)
        {
            if (!Add(ability)) return;
            Changed?.Invoke();
            Unlocked?.Invoke(ability);
        }

        /// <summary>ダンジョンの中だけで使えるように、能力を借りる。もう使えるなら何もしない</summary>
        public void Borrow(CameraAbilityData ability)
        {
            if (ability == null || Has(ability)) return;
            borrowed.Add(ability);
            Changed?.Invoke();
            Unlocked?.Invoke(ability);
        }

        /// <summary>借りている能力を、全部自分のものにする（ダンジョンをクリアしたとき）</summary>
        public void KeepBorrowed()
        {
            List<CameraAbilityData> earned = new List<CameraAbilityData>(borrowed);
            borrowed.Clear();
            foreach (CameraAbilityData ability in earned)
            {
                if (Add(ability)) Kept?.Invoke(ability);
            }
        }

        /// <summary>セーブから戻す</summary>
        public void Restore(IEnumerable<CameraAbilityData> abilities)
        {
            foreach (CameraAbilityData ability in abilities) Add(ability);
            Changed?.Invoke();
        }

        /// <summary>今使える能力のうち、写真のモードになるものを result に足す</summary>
        public void CollectModes(List<CameraAbilityData> result)
        {
            CollectModes(owned, result);
            CollectModes(borrowed, result);
            CollectModes(startingAbilities, result);
        }

        static void CollectModes(List<CameraAbilityData> source, List<CameraAbilityData> result)
        {
            foreach (CameraAbilityData ability in source)
                if (ability != null && ability.IsMode && !result.Contains(ability)) result.Add(ability);
        }

        bool Add(CameraAbilityData ability)
        {
            if (ability == null || owned.Contains(ability)) return false;
            owned.Add(ability);
            return true;
        }
    }
}
