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
        /// <summary>一度動いたら、戻らないか</summary>
        public bool StaysActive => staysActive;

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
            Apply(all, false);
        }

        /// <summary>セーブから、もう動いたあとの状態に戻す。wasActive が false でも、スイッチが全部入っていれば動いたことにする</summary>
        public void Restore(bool wasActive)
        {
            if (IsActive || (!wasActive && !AreAllOn())) return;
            IsActive = true;
            Apply(true, true);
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

        /// <summary>動かす・元に戻す。instantly なら、動きや音を出さずに、すぐにその状態にする（セーブから戻すとき）</summary>
        protected abstract void Apply(bool active, bool instantly);
    }
}
