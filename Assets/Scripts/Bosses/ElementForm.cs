using System;
using FrameBlast.Combat;
using FrameBlast.Enemies;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>属性を変えるヌシの、属性 1 つ分の姿</summary>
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
