using System;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>属性を変える敵の、属性 1 つ分の姿</summary>
    [Serializable]
    public class ElementForm
    {
        public Element element = Element.Fire;
        [Tooltip("この属性のときの、体の色")]
        public Material body;
        [Tooltip("この属性のときだけ使う攻撃")]
        public EnemyAttack[] attacks = new EnemyAttack[0];
    }
}
