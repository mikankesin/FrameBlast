using System;
using System.Collections.Generic;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Equipment
{
    /// <summary>装備の効果を能力ごとに合計したもの</summary>
    public class StatSheet
    {
        /// <summary>割合の能力が、これより小さくならないようにする倍率</summary>
        const float MinMultiplier = 0.1f;

        static readonly PlayerStat[] all = (PlayerStat[])Enum.GetValues(typeof(PlayerStat));

        readonly Dictionary<PlayerStat, float> values = new Dictionary<PlayerStat, float>();

        /// <summary>すべての能力（表示の順）</summary>
        public static IReadOnlyList<PlayerStat> All => all;

        public void Clear() => values.Clear();

        public void Add(PlayerStat stat, float value) => values[stat] = Get(stat) + value;

        /// <summary>合計の値（割合なら 0.1 = +10%）</summary>
        public float Get(PlayerStat stat) => values.TryGetValue(stat, out float value) ? value : 0f;

        /// <summary>元の値にかける倍率（割合の能力用）</summary>
        public float Multiplier(PlayerStat stat) => Mathf.Max(MinMultiplier, 1f + Get(stat));

        /// <summary>element の写真の威力にかける倍率。すべての写真への効果と、属性ごとの効果を足し合わせる</summary>
        public float AttackMultiplier(Element element)
        {
            float bonus = Get(PlayerStat.Attack);
            switch (element)
            {
                case Element.Water: bonus += Get(PlayerStat.WaterAttack); break;
                case Element.Fire: bonus += Get(PlayerStat.FireAttack); break;
                case Element.Thunder: bonus += Get(PlayerStat.ThunderAttack); break;
                case Element.Ice: bonus += Get(PlayerStat.IceAttack); break;
                case Element.Leaf: bonus += Get(PlayerStat.LeafAttack); break;
                case Element.Gravity: bonus += Get(PlayerStat.GravityAttack); break;
                case Element.Light: bonus += Get(PlayerStat.LightAttack); break;
                case Element.Shadow: bonus += Get(PlayerStat.ShadowAttack); break;
            }
            return Mathf.Max(MinMultiplier, 1f + bonus);
        }
    }
}
