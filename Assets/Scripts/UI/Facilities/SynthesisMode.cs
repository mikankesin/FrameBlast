using System.Collections.Generic;
using FrameBlast.Abilities;
using FrameBlast.Combat;
using FrameBlast.Photography;
using FrameBlast.Skills;

namespace FrameBlast.UI
{
    /// <summary>作業台の「合成」。技の写真に手札の写真を足して、属性を変える</summary>
    public class SynthesisMode : TradeMode
    {
        readonly PlayerSkills skills;
        readonly PhotoAlbum album;

        public override string Title => "合成";
        public override string Note => "技の写真に別の写真を足すと、技の属性が変わる。足した写真はなくなる";
        public override string EmptyText => "技の写真と、足す写真がいります。技の写真は、モンスターが攻撃する瞬間を撮ると手に入ります";
        public override UiSound DoneSound => UiSound.Fuse;

        public SynthesisMode(PlayerSkills skills, PhotoAlbum album)
        {
            this.skills = skills;
            this.album = album;
        }

        /// <summary>技の写真ごとに、足せる写真を並べる</summary>
        public override void Collect(List<TradeEntry> entries)
        {
            foreach (Photo technique in album.Photos)
            {
                if (!technique.IsTechnique) continue;
                foreach (Photo material in album.Photos) if (!material.IsTechnique) entries.Add(CreateEntry(technique, material));
            }
        }

        TradeEntry CreateEntry(Photo technique, Photo material)
        {
            // 属性を使えるようになるまでは、合成しても何も変わらない
            bool canFuse = PlayerAbilities.AllowsElements && skills.Recipes.CanFuse(technique, material);
            PhotoSkill skill = skills.Read(technique);
            return new TradeEntry
            {
                Photo = material,
                Key = (technique, material),
                Caption = $"{skill.Data.DisplayName}へ",
                Status = $"足す写真　{material.Subject.DisplayName}　写り {material.Quality * 100f:0}%",
                Effects = SkillLabels.SynthesisLines(skill, material, canFuse),
                MaxCount = canFuse ? 1 : 0,
                BlockedReason = canFuse ? "" : !PlayerAbilities.AllowsElements ? "まだ属性を使えません"
                    : material.Element == Element.None ? "どちらも属性がないので、変わりません"
                    : "同じ属性なら、もっとよく写った写真が必要です",
                ActionLabel = "合成する",
                Execute = _ => Synthesize(technique, material),
            };
        }

        string Synthesize(Photo technique, Photo material)
        {
            if (!skills.Synthesize(technique, material)) return "";
            return MessageText.Success($"「{SkillLabels.Name(skills.Read(technique))}」の写真になりました");
        }
    }
}
