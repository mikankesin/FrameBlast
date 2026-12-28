using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 扉の上に並べる明かり。つないだスイッチが入ると光る。
    /// 扉を開けるのにいくつ動かせばよいか、あといくつ残っているかを、文字を使わずに伝える。
    /// </summary>
    [RequireComponent(typeof(GimmickGlow))]
    public class SwitchLamp : MonoBehaviour
    {
        [Tooltip("これが入っている間、光る")]
        [SerializeField] GimmickSwitch source;

        GimmickGlow glow;

        void Awake()
        {
            glow = GetComponent<GimmickGlow>();
        }

        void Start() => Refresh();

        void OnEnable()
        {
            if (source != null) source.Changed += OnChanged;
        }

        void OnDisable()
        {
            if (source != null) source.Changed -= OnChanged;
        }

        void OnChanged(GimmickSwitch changed) => Refresh();

        void Refresh() => glow.SetLevel(source != null && source.IsOn ? 1f : 0f);
    }
}
