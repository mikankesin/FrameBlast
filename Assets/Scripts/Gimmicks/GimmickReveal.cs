using DG.Tweening;
using FrameBlast.Audio;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>スイッチが入ると現れるもの（宝箱など）</summary>
    public class GimmickReveal : GimmickReceiver
    {
        [Tooltip("現れるもの。始まりは隠れている")]
        [SerializeField] Transform content;
        [Tooltip("大きくなりながら現れる時間（秒）")]
        [SerializeField, Min(0.01f)] float growTime = 0.45f;
        [Tooltip("現れるときに出すエフェクト。空なら出さない")]
        [SerializeField] OneShotEffect effect;
        [SerializeField, Min(0f)] float effectScale = 1f;
        [SerializeField] SoundData sound;

        Vector3 fullScale;

        void Awake()
        {
            fullScale = content.localScale;
            content.gameObject.SetActive(false);
        }

        void OnDestroy() => content.DOKill();

        protected override void Apply(bool active)
        {
            content.DOKill();
            if (!active)
            {
                content.gameObject.SetActive(false);
                return;
            }
            content.gameObject.SetActive(true);
            content.localScale = fullScale * 0.2f;
            content.DOScale(fullScale, growTime).SetEase(Ease.OutBack);
            EffectPlayer.PlayAt(effect, content.position + Vector3.up * 0.5f, Quaternion.identity, effectScale);
            SoundPlayer.PlayAt(sound, content.position);
        }
    }
}
