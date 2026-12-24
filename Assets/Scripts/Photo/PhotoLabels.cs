using FrameBlast.Combat;

namespace FrameBlast.Photography
{
    /// <summary>写真の中身を、画面に出す日本語にする</summary>
    public static class PhotoLabels
    {
        public static string KindName(SubjectKind kind)
        {
            switch (kind)
            {
                case SubjectKind.Monster: return "モンスター";
                case SubjectKind.Attack: return "攻撃";
                default: return "環境";
            }
        }

        public static string PartName(BodyPart part)
        {
            switch (part)
            {
                case BodyPart.Head: return "頭";
                case BodyPart.Body: return "胴";
                case BodyPart.Arms: return "腕";
                case BodyPart.Legs: return "脚";
                case BodyPart.Tail: return "尾";
                case BodyPart.Wings: return "翼";
                default: return "";
            }
        }

        public static string DirectionName(ShotDirection direction, ShotElevation elevation)
        {
            if (elevation == ShotElevation.High) return "上から";
            if (elevation == ShotElevation.Low) return "下から";
            switch (direction)
            {
                case ShotDirection.Back: return "後ろから";
                case ShotDirection.Left: return "左から";
                case ShotDirection.Right: return "右から";
                default: return "正面から";
            }
        }

        public static string ComboName(ComboKind combo)
        {
            switch (combo)
            {
                case ComboKind.Press: return "プレス";
                case ComboKind.Topple: return "転倒";
                default: return "集中砲火";
            }
        }

        public static string ConditionName(ElementCondition condition)
        {
            switch (condition)
            {
                case ElementCondition.Soaked: return "水びたし";
                case ElementCondition.Burning: return "燃焼";
                case ElementCondition.Frozen: return "凍結";
                case ElementCondition.Shocked: return "感電";
                default: return "";
            }
        }

        /// <summary>ファインダーの枠に付ける説明。例：「スライム［頭・右から］88%」</summary>
        public static string FocusTag(PhotoPreview preview)
        {
            SubjectData data = preview.Subject.Data;
            string text = data.DisplayName;
            if (data.Kind == SubjectKind.Monster)
            {
                string part = PartName(preview.Part);
                string direction = DirectionName(preview.Direction, preview.Elevation);
                text += part.Length > 0 ? $"［{part}・{direction}］" : $"［{direction}］";
            }
            else
            {
                text += "　";
            }
            return text + $"{preview.Quality * 100f:0}%";
        }

        /// <summary>手札のカードに出す説明。例：「写り 38%・頭・右から」。属性は、カードの色の印で出す</summary>
        public static string Detail(Photo photo)
        {
            string text = $"写り {photo.Quality * 100f:0}%";
            if (photo.Kind == SubjectKind.Monster)
            {
                string part = PartName(photo.Part);
                if (part.Length > 0) text += "・" + part;
                text += "・" + DirectionName(photo.Direction, photo.Elevation);
            }
            else
            {
                text += "・" + KindName(photo.Kind);
            }
            return text;
        }
    }
}
