using FrameBlast.Combat;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>敵の攻撃が当たったときに、画面のふちを一瞬赤くする。体力が少ない間は、うっすら赤いままにする</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class HitFlash : MonoBehaviour
    {
        [SerializeField] PlayerHitReceiver player;
        [Tooltip("当たった瞬間の濃さ")]
        [SerializeField, Range(0f, 1f)] float peakAlpha = 0.55f;
        [Tooltip("消えるまでの時間（秒）")]
        [SerializeField, Min(0.01f)] float fadeTime = 0.5f;

        [Header("体力が少ないとき")]
        [SerializeField] Health health;
        [Tooltip("残りがこの割合を下回ったら、ふちを赤いままにする")]
        [SerializeField, Range(0f, 1f)] float lowRatio = 0.3f;
        [Tooltip("いちばん少ないときの濃さ")]
        [SerializeField, Range(0f, 1f)] float lowAlpha = 0.32f;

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
            // 少なくなるほど、濃くする
            float rest = Mathf.InverseLerp(lowRatio, 0f, health.Ratio) * lowAlpha;
            if (group.alpha != rest) group.alpha = Mathf.MoveTowards(group.alpha, rest, peakAlpha / fadeTime * Time.deltaTime);
        }
    }
}
