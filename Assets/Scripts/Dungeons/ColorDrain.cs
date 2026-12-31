using System.Collections;
using DG.Tweening;
using FrameBlast.Audio;
using FrameBlast.Saving;
using FrameBlast.UI;
using UnityEngine;
using UnityEngine.Rendering;

namespace FrameBlast.Dungeons
{
    /// <summary>
    /// 入ると、まわりの色がなくなっていく。画面の文字や体力バーの色は残る。
    /// ここをクリアするまでは、タイトルとロード画面の写真も白黒になる（GameSaver.IsColorless）。
    /// 色をなくす効果は、同じオブジェクトの Volume に入れておく。その効き目を、ゆっくり変える。
    /// </summary>
    [RequireComponent(typeof(Volume))]
    public class ColorDrain : MonoBehaviour
    {
        [Tooltip("ロード画面が消えてから、色が消え始めるまでの時間（秒）")]
        [SerializeField, Min(0f)] float delay = 0.8f;
        [Tooltip("色が消えきるまでの時間（秒）")]
        [SerializeField, Min(0.1f)] float drainTime = 3.5f;
        [SerializeField] SoundData drainSound;

        Volume volume;

        void Awake()
        {
            volume = GetComponent<Volume>();
            volume.weight = 0f;
        }

        IEnumerator Start()
        {
            while (FindFirstObjectByType<LoadingScreen>() != null) yield return null;
            yield return new WaitForSeconds(delay);
            SoundPlayer.Play(drainSound);
            if (GameSaver.Current != null) GameSaver.Current.MarkColorless();
            Change(1f, drainTime);
        }

        void OnDestroy() => DOTween.Kill(this);

        /// <summary>色を戻す。time が 0 なら、すぐに戻す</summary>
        public void Restore(float time)
        {
            StopAllCoroutines();
            Change(0f, time);
        }

        void Change(float weight, float time)
        {
            DOTween.Kill(this);
            if (time <= 0f) volume.weight = weight;
            else DOTween.To(() => volume.weight, w => volume.weight = w, weight, time).SetEase(Ease.InOutSine).SetId(this);
        }
    }
}
