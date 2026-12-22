namespace FrameBlast.Equipment
{
    /// <summary>持っているカメラの部品と、その強化の段階</summary>
    public class OwnedPart
    {
        public CameraPartData Data { get; }
        /// <summary>強化の段階（1 から）</summary>
        public int Level { get; private set; } = 1;
        public bool IsMaxLevel => Level >= Data.MaxLevel;

        public OwnedPart(CameraPartData data)
        {
            Data = data;
        }

        /// <summary>1 段階強化する。上限なら false</summary>
        public bool LevelUp()
        {
            if (IsMaxLevel) return false;
            Level++;
            return true;
        }
    }
}
