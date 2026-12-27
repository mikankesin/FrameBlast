using FrameBlast.Gimmicks;

namespace FrameBlast.Bosses
{
    /// <summary>ボス戦の進み具合で入り切りするスイッチ。扉につなぐ。BossEncounter が動かす</summary>
    public class BossSwitch : GimmickSwitch
    {
        public void Set(bool on)
        {
            if (on) TurnOn();
            else TurnOff();
        }
    }
}
