using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>シーンが始まったとき、暗い画面からゆっくり明るくする</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class ScreenFadeIn : MonoBehaviour
    {
        /// <summary>1 フレームで進める時間の上限（秒）。始まりの読み込みで、いきなり明るくならないようにする</summary>
        const float MaxStep = 0.05f;

        [SerializeField, Min(0.01f)] float fadeTime = 1.2f;

        CanvasGroup group;

        void Awake()
        {
            group = GetComponent<CanvasGroup>();
            group.alpha = 1f;
            group.blocksRaycasts = false;
        }

        void Update()
        {
            group.alpha = Mathf.MoveTowards(group.alpha, 0f, Mathf.Min(Time.unscaledDeltaTime, MaxStep) / fadeTime);
            if (group.alpha <= 0f) gameObject.SetActive(false);
        }
    }
}
