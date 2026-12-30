using DG.Tweening;
using FrameBlast.Audio;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>
    /// 【思い出の守り人】初めて現れるところ。物語の場面（LastFrameMovie）が順に呼ぶ。
    /// 床から枠がせり上がり、4 つの石が光って、枠の前に目が現れる。
    /// </summary>
    public class FrameEntrance : MonoBehaviour
    {
        static readonly int EmissiveColorId = Shader.PropertyToID("_EmissiveColor");

        [Header("枠")]
        [SerializeField] Transform frame;
        [Tooltip("始まりに、枠を床の下へ隠しておく深さ（m）")]
        [SerializeField, Min(0f)] float hiddenDepth = 8f;
        [SerializeField, Min(0.1f)] float riseTime = 4f;
        [SerializeField] SoundData riseSound;
        [Tooltip("せり上がりきったときのエフェクト")]
        [SerializeField] OneShotEffect riseEffect;
        [SerializeField, Min(0.1f)] float effectScale = 1.5f;

        [Header("石")]
        [SerializeField] Renderer[] gems = new Renderer[0];
        [SerializeField, ColorUsage(false, true)] Color gemColor = new Color(6f, 3.4f, 0.9f);
        [SerializeField] SoundData gemSound;

        [Header("目")]
        [SerializeField] Transform eye;
        [SerializeField] Light eyeLight;
        [SerializeField, Min(0.1f)] float openTime = 1.4f;
        [SerializeField] SoundData openSound;

        MaterialPropertyBlock block;
        Vector3 framePosition;
        Vector3 eyeScale;
        float eyeIntensity;

        public float RiseTime => riseTime;
        public float OpenTime => openTime;
        public int GemCount => gems.Length;

        /// <summary>現れる前の状態にする</summary>
        public void Hide()
        {
            block = new MaterialPropertyBlock();
            framePosition = frame.localPosition;
            eyeScale = eye.localScale;
            eyeIntensity = eyeLight.intensity;
            frame.localPosition = framePosition + Vector3.down * hiddenDepth;
            eye.gameObject.SetActive(false);
            eyeLight.enabled = false;
            DarkenGems();
        }

        public void Rise()
        {
            SoundPlayer.Play(riseSound);
            frame.DOLocalMove(framePosition, riseTime).SetEase(Ease.InOutSine).SetId(this).SetLink(gameObject)
                .OnComplete(() => EffectPlayer.PlayAt(riseEffect, frame.position, Quaternion.identity, effectScale));
        }

        public void LightGem(int index)
        {
            SetGem(index, gemColor);
            SoundPlayer.Play(gemSound);
        }

        public void OpenEye()
        {
            SoundPlayer.Play(openSound);
            eye.gameObject.SetActive(true);
            eye.localScale = Vector3.zero;
            eye.DOScale(eyeScale, openTime).SetEase(Ease.OutCubic).SetId(this).SetLink(gameObject);
            eyeLight.enabled = true;
            eyeLight.intensity = 0f;
            eyeLight.DOIntensity(eyeIntensity, openTime).SetId(this).SetLink(gameObject);
        }

        /// <summary>現れきった、戦いの前の状態にする。石は、戦いが始まるまで消しておく</summary>
        public void Complete()
        {
            DOTween.Kill(this);
            frame.localPosition = framePosition;
            eye.gameObject.SetActive(true);
            eye.localScale = eyeScale;
            eyeLight.enabled = true;
            eyeLight.intensity = eyeIntensity;
            DarkenGems();
        }

        void DarkenGems()
        {
            for (int i = 0; i < gems.Length; i++) SetGem(i, gemColor * 0.03f);
        }

        void SetGem(int index, Color color)
        {
            gems[index].GetPropertyBlock(block);
            block.SetColor(EmissiveColorId, color);
            gems[index].SetPropertyBlock(block);
        }
    }
}
