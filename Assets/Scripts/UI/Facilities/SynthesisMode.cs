using FrameBlast.Abilities;
using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Photography;
using FrameBlast.Skills;

namespace FrameBlast.UI
{
    /// <summary>作業台の「合成」。今のスキルに手札の写真を足して、属性を変える</summary>
    public class SynthesisMode : TradeMode
    {
        readonly PlayerSkills skills;
        readonly PhotoAlbum album;

        public override string Title => "合成";
        public override string Note => "今のスキルに写真を足すと、属性が変わる。使った写真はなくなる";
        public override string EmptyText => "手札に写真がありません。撮ってくると、ここに並びます";
        public override UiSound DoneSound => UiSound.Fuse;

        public SynthesisMode(PlayerSkills skills, PhotoAlbum album)
        {
            this.skills = skills;
            this.album = album;
        }

        public override void Collect(List<TradeEntry> entries)
        {
            foreach (Photo photo in album.Photos) entries.Add(CreateEntry(photo));
        }

        TradeEntry CreateEntry(Photo photo)
        {
            // 属性を使えるようになるまでは、合成しても何も変わらない
            PhotoSkill next = PlayerAbilities.AllowsElements ? skills.Recipes.ChangeElement(skills.Current, photo) : null;
            SynthesisResult check = skills.Current == null ? SynthesisResult.NeedSkill
                : next == null ? SynthesisResult.NoChange
                : SynthesisResult.Ok;
            return new TradeEntry
            {
                Photo = photo,
                Caption = $"写り {photo.Quality * 100f:0}%",
                Status = $"手札　{album.Photos.Count} / {album.Capacity} 枚",
                Effects = SkillLabels.SynthesisLines(skills.Current, next),
                MaxCount = check == SynthesisResult.Ok ? 1 : 0,
                BlockedReason = !PlayerAbilities.AllowsElements ? "まだ属性を使えません" : check == SynthesisResult.NoChange && photo.Element == Element.None
                    ? "属性のない写真では、変わりません"
                    : SkillLabels.Message(check),
                ActionLabel = "合成する",
                Execute = _ => Synthesize(photo),
            };
        }

        string Synthesize(Photo photo)
        {
            if (skills.Synthesize(photo) != SynthesisResult.Ok) return "";
            return MessageText.Success($"スキルが「{SkillLabels.Name(skills.Current)}」になりました");
        }
    }
}
