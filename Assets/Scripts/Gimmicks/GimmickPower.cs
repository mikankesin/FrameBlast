using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>スイッチが入ると、止まっていたものが動き出す（止まった時計の針など）</summary>
    public class GimmickPower : GimmickReceiver
    {
        [Tooltip("動かすもの。始まりは止めておく")]
        [SerializeField] GimmickMotion[] motions = new GimmickMotion[0];

        protected override void Apply(bool active, bool instantly)
        {
            foreach (GimmickMotion motion in motions) motion.IsPowered = active;
        }
    }
}
