using FrameBlast.Gimmicks;
using UnityEngine;

namespace FrameBlast.Abilities
{
    /// <summary>決まった能力を使えるようになると入るスイッチ。能力を取るまで、先へ進めないようにする扉につなぐ</summary>
    public class AbilitySwitch : GimmickSwitch
    {
        [Header("能力を手に入れると入る")]
        [SerializeField] CameraAbilityData ability;

        protected override void Update()
        {
            base.Update();
            if (!IsOn && PlayerAbilities.Allows(ability)) TurnOn();
        }
    }
}
