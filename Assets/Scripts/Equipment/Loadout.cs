using FrameBlast.Photography;

namespace FrameBlast.Equipment
{
    /// <summary>
    /// 装備の組み合わせ 1 つ分の写し。中身を差し替えて Evaluate すれば、付け替えたらどうなるかを試せる
    /// </summary>
    public class Loadout
    {
        public readonly Photo[] Photos;
        public readonly FrameData[] Frames;
        /// <summary>場所（CameraPartSlot）ごとの部品。なければ null</summary>
        public readonly CameraPartData[] Parts;
        public readonly int[] PartLevels;

        readonly PhotoEquipRules rules;

        public Loadout(PhotoEquipRules rules, int photoSlots, int partSlots)
        {
            this.rules = rules;
            Photos = new Photo[photoSlots];
            Frames = new FrameData[photoSlots];
            Parts = new CameraPartData[partSlots];
            PartLevels = new int[partSlots];
        }

        /// <summary>この組み合わせで上がる能力を合計する</summary>
        public StatSheet Evaluate()
        {
            StatSheet sheet = new StatSheet();

            for (int i = 0; i < Photos.Length; i++)
            {
                if (Photos[i] == null) continue;
                sheet.Add(PlayerStat.Attack, rules.Attack(Photos[i], Frames[i]));
                sheet.Add(PlayerStat.Speed, rules.Speed(Photos[i], Frames[i]));
            }

            for (int i = 0; i < Parts.Length; i++)
            {
                if (Parts[i] == null) continue;
                foreach (PartEffect effect in Parts[i].Effects) sheet.Add(effect.Stat, effect.ValueAt(PartLevels[i]));
            }
            return sheet;
        }
    }
}
