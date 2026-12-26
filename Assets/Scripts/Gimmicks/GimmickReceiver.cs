using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>スイッチが全部入ると動くもの（扉など）の土台</summary>
    public abstract class GimmickReceiver : MonoBehaviour
    {
        [Tooltip("このスイッチが全部入ると動く")]
        [SerializeField] GimmickSwitch[] switches = new GimmickSwitch[0];
        [Tooltip("一度動いたら、スイッチが切れても戻らない")]
        [SerializeField] bool staysActive = true;

        public bool IsActive { get; private set; }

        protected virtual void OnEnable()
        {
            foreach (GimmickSwitch s in switches) if (s != null) s.Changed += OnSwitchChanged;
        }

        protected virtual void OnDisable()
        {
            foreach (GimmickSwitch s in switches) if (s != null) s.Changed -= OnSwitchChanged;
        }

        void OnSwitchChanged(GimmickSwitch changed)
        {
            bool all = AreAllOn();
            if (all == IsActive || (IsActive && staysActive)) return;
            IsActive = all;
            Apply(all);
        }

        bool AreAllOn()
        {
            bool any = false;
            foreach (GimmickSwitch s in switches)
            {
                if (s == null) continue;
                if (!s.IsOn) return false;
                any = true;
            }
            return any;
        }

        /// <summary>動かす・元に戻す</summary>
        protected abstract void Apply(bool active);
    }
}
