using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>2 点の間に張った鎖。間の長さが変わると、見える輪の数が変わる（余った分は、巻き取った側に隠れる）</summary>
    [ExecuteAlways]
    public class HangingChain : MonoBehaviour
    {
        [Tooltip("巻き取る側（塔の滑車）")]
        [SerializeField] Transform from;
        [Tooltip("引っ張られる側（橋の先）")]
        [SerializeField] Transform to;
        [Tooltip("鎖の輪。いちばん長くなるときの分だけ用意する")]
        [SerializeField] Transform[] links = new Transform[0];
        [Tooltip("輪と輪の間（m）")]
        [SerializeField, Min(0.01f)] float spacing = 0.24f;

        Vector3 shownFrom;
        Vector3 shownTo;

        void OnEnable() => shownFrom = shownTo = Vector3.positiveInfinity;

        void LateUpdate()
        {
            if (from == null || to == null || (from.position == shownFrom && to.position == shownTo)) return;
            shownFrom = from.position;
            shownTo = to.position;

            // 引っ張られる側から並べる。橋が動くと、輪も一緒に動いて見える
            Vector3 along = shownFrom - shownTo;
            float length = along.magnitude;
            Quaternion rotation = length > 0.01f ? Quaternion.LookRotation(along) : Quaternion.identity;
            for (int i = 0; i < links.Length; i++)
            {
                float distance = spacing * i;
                bool used = distance <= length;
                if (links[i].gameObject.activeSelf != used) links[i].gameObject.SetActive(used);
                if (used) links[i].SetPositionAndRotation(shownTo + along.normalized * distance, rotation * Quaternion.Euler(0f, 0f, i % 2 * 90f));
            }
        }
    }
}
