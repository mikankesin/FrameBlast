using System.Collections;
using DG.Tweening;
using FrameBlast.Audio;
using FrameBlast.Effects;
using FrameBlast.Gimmicks;
using FrameBlast.Photography;
using FrameBlast.Story;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace FrameBlast.Abilities
{
    /// <summary>
    /// カメラの能力が眠っている、昔の壁画。撮ると色がよみがえり、描かれている能力がカメラに宿る（画面は AbilityMenu が出す）。
    /// その能力をもう持っていれば、始めから色が付いている。
    /// </summary>
    [RequireComponent(typeof(PhotoSubject))]
    public class AbilityMural : MonoBehaviour
    {
        [Header("能力")]
        [SerializeField] CameraAbilityData ability;
        [Tooltip("ダンジョンをクリアするまでは、借りるだけにするか。クリアは DungeonClear が知らせる")]
        [SerializeField] bool keepsAfterClear;

        [Header("壁画")]
        [Tooltip("色の戻った顔料。色あせた壁に重ねて映す")]
        [SerializeField] DecalProjector paint;
        [Tooltip("描かれた線の光。撮ると、一度強く光ってから消える")]
        [SerializeField] GimmickGlow glow;

        [Header("撮ったとき")]
        [Tooltip("色が戻るのにかかる時間（秒）")]
        [SerializeField, Min(0.05f)] float colorTime = 1f;
        [Tooltip("撮ってから、能力が手に入るまでの時間（秒）")]
        [SerializeField, Min(0f)] float unlockDelay = 1.4f;
        [Tooltip("壁画を照らす光。色が戻ると強くなる")]
        [SerializeField] Light lamp;
        [Tooltip("色が戻ったあとの、光の強さの倍率")]
        [SerializeField, Min(1f)] float awakeLamp = 3f;
        [SerializeField] OneShotEffect effect;
        [SerializeField] SoundData colorSound;
        [Tooltip("撮ったときに見せる物語の場面。まだ見ていなければ、これに合わせて色が戻る。空なら見せない")]
        [SerializeField] MuralMovie movie;

        PhotoSubject subject;
        Tween colorTween;

        /// <summary>まだ撮られていなくて、能力が眠っているか</summary>
        public bool IsAsleep { get; private set; } = true;

        void Awake()
        {
            subject = GetComponent<PhotoSubject>();
        }

        void OnEnable() => subject.Taken += OnTaken;

        void OnDisable() => subject.Taken -= OnTaken;

        void Start()
        {
            IsAsleep = PlayerAbilities.Current == null || !PlayerAbilities.Current.Has(ability);
            SetColor(IsAsleep ? 0f : 1f);
            if (IsAsleep) return;
            glow.SetDormant(true);
            lamp.intensity *= awakeLamp;
        }

        void OnDestroy()
        {
            colorTween?.Kill();
            lamp.DOKill();
        }

        void OnTaken(Photo photo)
        {
            if (!IsAsleep) return;
            IsAsleep = false;
            StartCoroutine(Wake());
        }

        IEnumerator Wake()
        {
            bool isShown = movie != null && movie.TryPlay();
            float time = isShown ? movie.ColorTime : colorTime;
            // 線は、撮れたしるしに一度強く光ってから消える
            glow.SetLevel(1f);
            SoundPlayer.PlayAt(colorSound, transform.position);
            EffectPlayer.PlayAt(effect, paint.transform.position, Quaternion.identity);
            lamp.DOIntensity(lamp.intensity * awakeLamp, time);
            colorTween = DOVirtual.Float(0f, 1f, time, SetColor).SetEase(Ease.InOutSine);
            if (isShown)
            {
                while (movie.IsPlaying) yield return null;
                // 途中でとばしたときも、色を戻しきる
                lamp.DOComplete();
                colorTween.Complete();
            }
            else yield return new WaitForSeconds(unlockDelay);

            glow.SetDormant(true);
            PlayerAbilities player = PlayerAbilities.Current;
            if (player == null) yield break;
            if (keepsAfterClear) player.Borrow(ability);
            else player.Unlock(ability);
        }

        /// <summary>色の戻り具合（0〜1）</summary>
        void SetColor(float amount) => paint.fadeFactor = amount;
    }
}
