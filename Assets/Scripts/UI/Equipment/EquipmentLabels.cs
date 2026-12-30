using System.Collections.Generic;
using System.Text;
using FrameBlast.CameraSkills;
using FrameBlast.Equipment;
using FrameBlast.Items;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>装備の中身を、画面に出す日本語にする</summary>
    public static class EquipmentLabels
    {
        public static string StatName(PlayerStat stat)
        {
            switch (stat)
            {
                case PlayerStat.Attack: return "攻撃";
                case PlayerStat.Speed: return "速さ";
                case PlayerStat.WaterAttack: return "水の威力";
                case PlayerStat.FireAttack: return "火の威力";
                case PlayerStat.ThunderAttack: return "雷の威力";
                case PlayerStat.IceAttack: return "氷の威力";
                case PlayerStat.LeafAttack: return "草の威力";
                case PlayerStat.GravityAttack: return "重力の威力";
                case PlayerStat.LightAttack: return "光の威力";
                case PlayerStat.ShadowAttack: return "影の威力";
                case PlayerStat.ReactionDamage: return "反応の威力";
                case PlayerStat.PhotoQuality: return "写り";
                case PlayerStat.FieldOfView: return "視野";
                case PlayerStat.ShutterInterval: return "撮る間隔";
                case PlayerStat.AimSpeed: return "構え中の速さ";
                case PlayerStat.HandCapacity: return "手札";
                case PlayerStat.AbilityTime: return "能力の時間";
                case PlayerStat.TechniquePower: return "技の威力";
                case PlayerStat.DodgeDistance: return "回避の距離";
                case PlayerStat.Regeneration: return "自然回復";
                default: return "無敵時間";
            }
        }

        /// <summary>例：「+14%」「-5%」「+2枚」</summary>
        public static string Value(PlayerStat stat, float value)
        {
            bool isCount = stat == PlayerStat.HandCapacity;
            int number = Mathf.RoundToInt(isCount ? value : value * 100f);
            return (number >= 0 ? "+" : "") + number + (isCount ? "枚" : "%");
        }

        /// <summary>上がると損をする能力か（撮る間隔）</summary>
        public static bool LowerIsBetter(PlayerStat stat) => stat == PlayerStat.ShutterInterval;

        public static string SlotName(CameraPartSlot slot)
        {
            switch (slot)
            {
                case CameraPartSlot.Lens: return "レンズ";
                case CameraPartSlot.Film: return "フィルム";
                case CameraPartSlot.Skill: return "カメラスキル";
                default: return "ストラップ";
            }
        }

        /// <summary>部品の効果を並べたもの。例：「視野 -30%　写り +5%」。1 つの効果の途中では改行しない</summary>
        public static string Effects(CameraPartData part, int level)
        {
            List<string> texts = new List<string>();
            if (part is CameraSkillPartData skill) texts.Add($"<nobr>{skill.StrengthLabel} {skill.StrengthText(level)}</nobr>");
            foreach (PartEffect effect in part.Effects)
                texts.Add($"<nobr>{StatName(effect.Stat)} {Value(effect.Stat, effect.ValueAt(level))}</nobr>");
            return string.Join("　", texts);
        }

        /// <summary>効果を 1 行ずつ。nextLevel で変わるものは「今 → 強化した後」にする</summary>
        public static string EffectLines(CameraPartData part, int level, int nextLevel)
        {
            StringBuilder text = new StringBuilder();
            if (part is CameraSkillPartData skill) AppendLine(text, skill.StrengthLabel, skill.StrengthText(level), skill.StrengthText(nextLevel));
            foreach (PartEffect effect in part.Effects)
                AppendLine(text, StatName(effect.Stat), Value(effect.Stat, effect.ValueAt(level)), Value(effect.Stat, effect.ValueAt(nextLevel)));
            return text.ToString();
        }

        static void AppendLine(StringBuilder text, string name, string now, string next)
        {
            if (text.Length > 0) text.Append('\n');
            text.Append(name).Append(' ').Append(now);
            if (next != now) text.Append(" <color=#3F8A55>→ ").Append(next).Append("</color>");
        }

        /// <summary>次の強化で変わる効果（作業台の画面用）</summary>
        public static string EffectLines(OwnedPart part) =>
            EffectLines(part.Data, part.Level, part.IsMaxLevel ? part.Level : part.Level + 1);

        /// <summary>手に入れたときの効果や、使ったときの効果。素材なら空</summary>
        public static string EffectLines(ItemData item)
        {
            switch (item)
            {
                case CameraPartData part: return EffectLines(part, 1, 1);
                case HealingItemData healing: return $"体力を {healing.HealAmount:0} 回復";
                case FrameData frame: return $"還元率 {frame.Rate * 100f:0}%";
                default: return "";
            }
        }

        /// <summary>アイテムの種類。例：「素材」「レンズ」</summary>
        public static string KindName(ItemData item)
        {
            switch (item)
            {
                case CameraPartData part: return SlotName(part.Slot);
                case FrameData _: return "フレーム";
                case HealingItemData _: return "回復アイテム";
                default: return "素材";
            }
        }

        /// <summary>回復アイテムを使おうとした結果</summary>
        public static string Message(HealingResult result, HealingItemData item)
        {
            switch (result)
            {
                case HealingResult.Ok: return MessageText.Success($"「{item.DisplayName}」を使いました");
                case HealingResult.FullHealth: return "体力は満タンです";
                case HealingResult.NoItem: return $"「{item.DisplayName}」を持っていません";
                default: return "";
            }
        }

        public static string Message(EquipResult result)
        {
            switch (result)
            {
                case EquipResult.NotMonster: return "装備できるのは、モンスターの写真だけです";
                case EquipResult.HandFull: return "手札がいっぱいなので、写真を外せません";
                case EquipResult.TooManyPhotos: return "手札の写真が多すぎて、付け替えられません。先に写真を減らしてください";
                case EquipResult.CannotLevelUp: return "これ以上は強化できません";
                case EquipResult.NotEnoughMaterials: return "強化に必要な素材が足りません";
                case EquipResult.NotEnoughMoney: return "強化に必要なコインが足りません";
                default: return "";
            }
        }
    }
}
