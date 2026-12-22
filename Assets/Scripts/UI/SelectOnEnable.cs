using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>出てきたときに、target を選んだ状態にする（キーやスティックですぐ動かせるように）</summary>
    public class SelectOnEnable : MonoBehaviour
    {
        [SerializeField] Selectable target;

        bool waiting;

        void OnEnable()
        {
            waiting = true;
        }

        // 同じときに出てくる target の準備が終わってから選ぶ
        void Update()
        {
            if (!waiting) return;
            waiting = false;
            target.Select();
        }
    }
}
