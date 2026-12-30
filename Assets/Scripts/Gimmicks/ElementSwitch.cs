using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 【1. 属性で動かす】決まった属性が当たると入るスイッチ（火で灯る火鉢、雷で動く機械など）。
    /// 写真だけでなく、敵の攻撃でも入る。灯っている間は、被写体にもなれる（灯った火鉢を撮って、次の火鉢に火を移す）。
    /// </summary>
    [RequireComponent(typeof(GimmickTarget))]
    public class ElementSwitch : GimmickSwitch
    {
        [Header("属性")]
        [Tooltip("これが当たると入る")]
        [SerializeField] Element onElement = Element.Fire;
        [Tooltip("これが当たると切れる（火に水など）。無属性なら、どれが当たっても切れない")]
        [SerializeField] Element offElement = Element.None;
        [Tooltip("始まりから入っているか")]
        [SerializeField] bool startsOn;

        [Header("入っている間")]
        [Tooltip("出し続けるエフェクト（炎など）")]
        [SerializeField] LoopEffect effect;
        [Tooltip("表示するもの（灯りなど）")]
        [SerializeField] GameObject[] shownWhileOn = new GameObject[0];
        [Tooltip("撮れるようにする被写体。空なら撮れない")]
        [SerializeField] PhotoSubject subject;

        GimmickTarget target;

        void Awake()
        {
            target = GetComponent<GimmickTarget>();
            if (effect != null) effect.gameObject.SetActive(false);
            Show();
        }

        void Start()
        {
            if (startsOn) TurnOn();
        }

        void OnEnable() => target.Struck += OnStruck;

        void OnDisable() => target.Struck -= OnStruck;

        void OnStruck(Hit hit)
        {
            if (hit.Element == onElement) TurnOn();
            else if (IsOn && offElement != Element.None && hit.Element == offElement) TurnOff();
            else if (!IsOn) Refuse();
        }

        protected override bool Accepts(Photo photo) => photo.Element == onElement;

        protected override void OnSwitched()
        {
            // 消える心配のない仕掛けは、灯ったあとは狙わなくてよい
            target.IsClosed = IsOn && StaysOn && offElement == Element.None;
            Show();
        }

        void Show()
        {
            if (effect != null)
            {
                if (IsOn) effect.Play();
                else effect.Stop();
            }
            foreach (GameObject shown in shownWhileOn) shown.SetActive(IsOn);
            if (subject != null) subject.enabled = IsOn;
        }
    }
}
