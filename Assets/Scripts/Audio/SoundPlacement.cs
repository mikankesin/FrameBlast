using UnityEngine;

namespace FrameBlast.Audio
{
    /// <summary>場所のある音の聞こえ方。効果音も鳴り続ける音も、ここでそろえる</summary>
    public static class SoundPlacement
    {
        /// <summary>
        /// 音の広がり（度）。0 だと、真横の音が片方の耳からしか聞こえず、ヘッドホンで不自然になる。
        /// 90 なら、反対の耳にも 3 割弱の大きさで聞こえ、方向もはっきり分かる。
        /// </summary>
        const float Spread = 90f;

        /// <summary>source を、sound の距離に合わせる</summary>
        /// <param name="hasPosition">場所のある音か。false なら、どこにいても同じ大きさで聞こえる</param>
        public static void Apply(AudioSource source, SoundData sound, bool hasPosition)
        {
            source.spatialBlend = hasPosition ? 1f : 0f;
            source.spread = Spread;
            source.dopplerLevel = 0f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = sound.NearDistance;
            source.maxDistance = sound.FarDistance;
        }
    }
}
