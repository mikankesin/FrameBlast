using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>状態ごとに、体に出すエフェクトのセット。全部の敵で共有する</summary>
    [CreateAssetMenu(fileName = "ConditionEffectSet", menuName = "FrameBlast/属性/状態のエフェクトのセット")]
    public class ConditionEffectSet : ScriptableObject
    {
        [SerializeField] ConditionEffect[] entries = new ConditionEffect[0];

        public IReadOnlyList<ConditionEffect> Entries => entries;
    }
}
