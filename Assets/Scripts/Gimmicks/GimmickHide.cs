using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>スイッチが入ると、なくなるもの（割れた額の絵・晴れた暗がりなど）</summary>
    public class GimmickHide : GimmickReceiver
    {
        [SerializeField] GameObject[] contents = new GameObject[0];
        [Tooltip("なくなるときに出すエフェクト。空なら出さない")]
        [SerializeField] OneShotEffect effect;

        protected override void Apply(bool active, bool instantly)
        {
            foreach (GameObject content in contents)
            {
                if (active && !instantly) EffectPlayer.PlayAt(effect, content.transform.position, Quaternion.identity);
                content.SetActive(!active);
            }
        }
    }
}
