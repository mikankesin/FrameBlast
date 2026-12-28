using FrameBlast.Gimmicks;

namespace FrameBlast.Residents
{
    /// <summary>住人の頼みごとが済むと入るスイッチ。済んだかどうかは、ほかの仕掛けと一緒にセーブされる</summary>
    public class RequestSwitch : GimmickSwitch
    {
        public void Complete() => TurnOn();
    }
}
