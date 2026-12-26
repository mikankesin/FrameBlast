using System;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Equipment
{
    /// <summary>
    /// 装備した写真から、上がる能力を決める計算。
    /// 上がる量 = モンスターのステータス × 写りの良さの倍率× フレームの還元率。
    /// 頭の写真は攻撃が、脚の写真は速さが多めに上がる。
    /// </summary>
    [Serializable]
    public class PhotoEquipRules
    {
        [Tooltip("写りの良さによる、上がる量の倍率（いちばん悪いとき、いちばん良いとき）")]
        [SerializeField] Vector2 qualityRange = new Vector2(0.5f, 1.5f);
        [Tooltip("フレームなしのときの還元率")]
        [SerializeField, Range(0f, 1f)] float noFrameRate = 0.5f;
        [Tooltip("頭の写真の、攻撃の倍率")]
        [SerializeField, Min(1f)] float headAttackScale = 1.3f;
        [Tooltip("脚の写真の、速さの倍率")]
        [SerializeField, Min(1f)] float legsSpeedScale = 1.3f;

        /// <summary>装備できる写真か（モンスターの写真だけ）</summary>
        public bool CanEquip(Photo photo) => photo != null && photo.Kind == SubjectKind.Monster;

        public float RateOf(FrameData frame) => frame != null ? frame.Rate : noFrameRate;

        public float Attack(Photo photo, FrameData frame)
        {
            if (!CanEquip(photo)) return 0f;
            return photo.Subject.EquipAttack * Scale(photo, frame) * (photo.Part == BodyPart.Head ? headAttackScale : 1f);
        }

        public float Speed(Photo photo, FrameData frame)
        {
            if (!CanEquip(photo)) return 0f;
            return photo.Subject.EquipSpeed * Scale(photo, frame) * (photo.Part == BodyPart.Legs ? legsSpeedScale : 1f);
        }

        float Scale(Photo photo, FrameData frame) => photo.QualityScale(qualityRange) * RateOf(frame);
    }
}
