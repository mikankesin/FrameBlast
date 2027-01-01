using System;
using System.Collections.Generic;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>
    /// まとめて撃つ写真から、構図のコンボを見つける決まりと、その強さ。
    /// コンボはモンスターの写真だけで作る（攻撃・環境の写真は数えない）。
    /// ・プレス：左と右、または前と後ろから撮った写真がそろっている
    /// ・転倒：脚と頭を撮った写真がそろっている
    /// ・集中砲火：同じ向き（前後左右が同じ）から撮った写真が 3 枚以上。坂や段差でずれるので、上下は見ない
    /// 複数のコンボができたら、倍率はかけ合わせる。
    /// </summary>
    [Serializable]
    public class PhotoComboRules
    {
        [Tooltip("プレスのダメージ倍率")]
        [SerializeField, Min(1f)] float pressMultiplier = 1.5f;
        [Tooltip("転倒のダメージ倍率")]
        [SerializeField, Min(1f)] float toppleMultiplier = 1.3f;
        [Tooltip("集中砲火のダメージ倍率")]
        [SerializeField, Min(1f)] float focusFireMultiplier = 2f;
        [Tooltip("集中砲火に必要な、同じ向きの写真の枚数")]
        [SerializeField, Min(2)] int focusFireCount = 3;

        /// <summary>そのコンボだけができたときの、ダメージの倍率</summary>
        public float MultiplierOf(ComboKind combo)
        {
            switch (combo)
            {
                case ComboKind.Press: return pressMultiplier;
                case ComboKind.Topple: return toppleMultiplier;
                case ComboKind.FocusFire: return focusFireMultiplier;
                default: return 1f;
            }
        }

        /// <summary>
        /// photos の中のコンボを combos に入れ、モンスターの写真にかけるダメージ倍率を返す（コンボがなければ 1）
        /// </summary>
        public float Evaluate(IReadOnlyList<Photo> photos, List<ComboKind> combos)
        {
            combos.Clear();

            bool front = false, back = false, left = false, right = false, head = false, legs = false;
            Dictionary<ShotDirection, int> directions = new Dictionary<ShotDirection, int>();
            int monsterCount = 0;

            foreach (Photo photo in photos)
            {
                if (photo == null || photo.Kind != SubjectKind.Monster) continue;
                monsterCount++;

                switch (photo.Direction)
                {
                    case ShotDirection.Front: front = true; break;
                    case ShotDirection.Back: back = true; break;
                    case ShotDirection.Left: left = true; break;
                    case ShotDirection.Right: right = true; break;
                }
                if (photo.Part == BodyPart.Head) head = true;
                if (photo.Part == BodyPart.Legs) legs = true;

                directions.TryGetValue(photo.Direction, out int count);
                directions[photo.Direction] = count + 1;
            }

            if (monsterCount < 2) return 1f;

            float multiplier = 1f;
            if ((left && right) || (front && back))
            {
                combos.Add(ComboKind.Press);
                multiplier *= pressMultiplier;
            }
            if (head && legs)
            {
                combos.Add(ComboKind.Topple);
                multiplier *= toppleMultiplier;
            }
            foreach (int count in directions.Values)
            {
                if (count < focusFireCount) continue;
                combos.Add(ComboKind.FocusFire);
                multiplier *= focusFireMultiplier;
                break;
            }
            return multiplier;
        }
    }
}
