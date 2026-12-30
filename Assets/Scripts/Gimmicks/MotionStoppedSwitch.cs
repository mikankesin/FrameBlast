using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 【まとめて止める】動く仕掛けが、撮られて止まっている間だけ入るスイッチ。
    /// 何台か並べて全部を条件にすると、1 枚の写真に収めて、いっぺんに止める仕掛けになる。
    /// </summary>
    public class MotionStoppedSwitch : GimmickSwitch
    {
        [Header("止まっている間だけ入る")]
        [SerializeField] GimmickMotion motion;

        protected override void Update()
        {
            base.Update();
            if (motion.PauseLeft > 0f) TurnOn();
            else TurnOff();
        }
    }
}
