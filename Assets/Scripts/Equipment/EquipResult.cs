namespace FrameBlast.Equipment
{
    /// <summary>装備を変えようとした結果</summary>
    public enum EquipResult
    {
        Ok,
        /// <summary>モンスターの写真ではないので、装備できない</summary>
        NotMonster,
        /// <summary>手札がいっぱいで、外した写真を戻せない</summary>
        HandFull,
        /// <summary>手札の枚数が、変えた後に持てる数より多い</summary>
        TooManyPhotos,
        /// <summary>これ以上強化できない、または強化するものがない</summary>
        CannotLevelUp,
        /// <summary>強化に必要な素材が足りない</summary>
        NotEnoughMaterials,
        /// <summary>強化に必要なコインが足りない</summary>
        NotEnoughMoney,
    }
}
