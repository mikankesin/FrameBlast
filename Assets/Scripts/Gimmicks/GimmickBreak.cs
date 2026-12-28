using DG.Tweening;
using FrameBlast.Audio;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>スイッチが入ると、砕けてなくなるもの（道をふさぐ結晶など）。1 つずつ、少しずらして砕ける</summary>
    public class GimmickBreak : GimmickReceiver
    {
        [Tooltip("砕けるもの。この順に砕ける")]
        [SerializeField] Transform[] pieces = new Transform[0];
        [Tooltip("1 つが縮んで消えるまでの時間（秒）")]
        [SerializeField, Min(0.01f)] float breakTime = 0.3f;
        [Tooltip("次のものが砕けるまでの間（秒）")]
        [SerializeField, Min(0f)] float stagger = 0.12f;
        [Tooltip("砕けたところに出すエフェクト。空なら出さない")]
        [SerializeField] OneShotEffect effect;
        [SerializeField, Min(0f)] float effectScale = 1f;
        [Tooltip("エフェクトを出す高さ（m）")]
        [SerializeField] float effectHeight = 1.2f;
        [SerializeField] SoundData sound;

        Vector3[] fullScales;

        void Awake()
        {
            fullScales = System.Array.ConvertAll(pieces, piece => piece.localScale);
        }

        void OnDestroy()
        {
            foreach (Transform piece in pieces) piece.DOKill();
        }

        protected override void Apply(bool active, bool instantly)
        {
            for (int i = 0; i < pieces.Length; i++)
            {
                Transform piece = pieces[i];
                piece.DOKill();
                piece.localScale = fullScales[i];
                piece.gameObject.SetActive(!active || !instantly);
                if (active && !instantly) Break(piece, i * stagger);
            }
        }

        void Break(Transform piece, float delay)
        {
            piece.DOScale(Vector3.zero, breakTime)
                .SetDelay(delay)
                .SetEase(Ease.InBack)
                .OnStart(() =>
                {
                    EffectPlayer.PlayAt(effect, piece.position + Vector3.up * effectHeight, Quaternion.identity, effectScale);
                    SoundPlayer.PlayAt(sound, piece.position);
                })
                .OnComplete(() => piece.gameObject.SetActive(false));
        }
    }
}
