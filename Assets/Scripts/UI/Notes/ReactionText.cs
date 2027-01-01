using System.Collections.Generic;
using FrameBlast.Combat;

namespace FrameBlast.UI
{
    /// <summary>反応の説明を、データから短い文にする。数を調整しても、説明がずれない</summary>
    public static class ReactionText
    {
        /// <summary>このダメージの倍率から、「大ダメージ」と書く</summary>
        const float StrongDamage = 1.5f;

        public static string NameOf(Element element)
        {
            switch (element)
            {
                case Element.Water: return "水";
                case Element.Fire: return "火";
                case Element.Thunder: return "雷";
                case Element.Ice: return "氷";
                case Element.Leaf: return "草";
                case Element.Gravity: return "重力";
                case Element.Light: return "光";
                case Element.Shadow: return "影";
                default: return "なし";
            }
        }

        /// <summary>例：火 ＋ 水</summary>
        public static string Pair(ElementReaction reaction)
        {
            string pair = $"{NameOf(reaction.First)} ＋ {NameOf(reaction.Second)}";
            return reaction.Third == Element.None ? pair : $"{pair} ＋ {NameOf(reaction.Third)}（まとめて撃つ）";
        }

        /// <summary>例：爆発する・守りを崩す</summary>
        public static string Effect(ElementReaction reaction)
        {
            List<string> parts = new List<string>();
            if (reaction.DamageMultiplier >= StrongDamage) parts.Add("大ダメージ");
            if (reaction.PullRadius > 0f) parts.Add("まわりの敵を吸い寄せる");
            if (reaction.BurstRadius > 0f) parts.Add("爆発する");
            if (reaction.ChainCount > 0) parts.Add("近くの敵に伝わる");
            if (reaction.SpreadElement != Element.None) parts.Add($"まわりに{NameOf(reaction.SpreadElement)}が広がる");
            if (reaction.BreaksGuard) parts.Add("守りを崩す");
            if (reaction.ToppleTime > 0f) parts.Add("倒れる");
            if (reaction.EtchesBase) parts.Add("今の属性が、長く強く残る");
            foreach (ConditionGrant grant in reaction.Grants)
            {
                string text = TextOf(grant.condition);
                if (text != "") parts.Add(text);
            }
            return string.Join("・", parts);
        }

        static string TextOf(ElementCondition condition)
        {
            switch (condition)
            {
                case ElementCondition.Frozen: return "凍って動けない";
                case ElementCondition.Shocked: return "しびれて動けない";
                case ElementCondition.Snared: return "その場から動けない";
                case ElementCondition.Weakened: return "受けるダメージが増える";
                case ElementCondition.Dazzled: return "目がくらむ";
                case ElementCondition.Exposed: return "弱点が光る";
                case ElementCondition.Burning: return "燃える";
                case ElementCondition.Chilled: return "動きが遅くなる";
                default: return "";
            }
        }
    }
}
