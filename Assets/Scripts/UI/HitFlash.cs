using FrameBlast.Combat;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>敵の攻撃が当たったときに、画面のふちを一瞬赤くする</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class HitFlash : MonoBehaviour
    {
        [SerializeField] PlayerHitReceiver player;
        [Tooltip("当たった瞬間の濃さ")]
        [SerializeField, Range(0f, 1f)] float peakAlpha = 0.55f;
        [Tooltip("消えるまでの時間（秒）")]
        [SerializeField, Min(0.01f)] float fadeTime = 0.5f;

        CanvasGroup group;

        void Awake()
        {
            group = GetComponent<CanvasGroup>();
            group.alpha = 0f;
        }

        void OnEnable()
        {
            if (player != null) player.HitTaken += OnHitTaken;
        }

        void OnDisable()
        {
            if (player != null) player.HitTaken -= OnHitTaken;
        }

        void OnHitTaken(Hit hit)
        {
            group.alpha = peakAlpha;
        }

        void Update()
        {
            if (group.alpha > 0f) group.alpha = Mathf.MoveTowards(group.alpha, 0f, peakAlpha / fadeTime * Time.deltaTime);
        }
    }
}
