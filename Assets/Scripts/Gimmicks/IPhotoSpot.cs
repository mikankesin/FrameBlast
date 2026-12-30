using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>写真を撃つと動く場所（的・火鉢・水面など）。どの写真で動くかを答える</summary>
    public interface IPhotoSpot
    {
        /// <summary>狙いの相手。狙いの補助が付かないもの（水面）は null</summary>
        AimTarget Target { get; }

        /// <summary>photo を今撃つと、動くか</summary>
        bool Wants(Photo photo);

        /// <summary>印を出す場所。広いものは、見ている人の近く</summary>
        Vector3 MarkPoint(Transform viewer);
    }

    /// <summary>今シーンにある、写真を撃つと動く場所の一覧</summary>
    public static class PhotoSpots
    {
        static readonly List<IPhotoSpot> all = new List<IPhotoSpot>();

        public static IReadOnlyList<IPhotoSpot> All => all;

        public static void Add(IPhotoSpot spot)
        {
            if (!all.Contains(spot)) all.Add(spot);
        }

        public static void Remove(IPhotoSpot spot) => all.Remove(spot);
    }
}
