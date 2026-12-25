using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>弾が飛ぶ道すじ。渡さなければ、弾はまっすぐ（狙う相手がいれば曲がりながら）飛ぶ</summary>
    public interface IProjectilePath
    {
        /// <summary>今、物に当たるか。回り込んでいる途中は、手前のものに当てずに通り抜ける</summary>
        bool IsSolid { get; }
        /// <summary>岩や木など、攻撃の相手ではないものにも当たるか</summary>
        bool HitsScenery { get; }
        /// <summary>道すじの終わりまで来たか。終わったら、弾はそのままの向きに飛び続ける</summary>
        bool IsFinished { get; }
        /// <summary>時間を進めて、次の場所（ワールド座標）を返す</summary>
        Vector3 Advance(float deltaTime);
    }
}
