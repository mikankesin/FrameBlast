using System;
using FrameBlast.Audio;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 仕掛けのスイッチの土台。入った・切れたを知らせる。
    /// 何で入るかは派生したクラスが決め、入ると何が起きるかは GimmickReceiver（扉など）が決める。
    /// </summary>
    public abstract class GimmickSwitch : MonoBehaviour
    {
        [Header("スイッチ")]
        [Tooltip("入ってから、ひとりでに切れるまでの時間（秒）。0 なら入ったまま")]
        [SerializeField, Min(0f)] float duration;
        [Tooltip("入っている間、光るところ。空なら光らない")]
        [SerializeField] GimmickGlow glow;
        [SerializeField] SoundData onSound;
        [SerializeField] SoundData offSound;
        [Tooltip("合わないものが当たったときの音")]
        [SerializeField] SoundData wrongSound;

        float offTime;

        /// <summary>入ったとき・切れたとき</summary>
        public event Action<GimmickSwitch> Changed;

        public bool IsOn { get; private set; }
        /// <summary>一度入ったら、ずっと入ったままか</summary>
        public bool StaysOn => duration <= 0f;
        protected GimmickGlow Glow => glow;

        /// <summary>photo を今撃つと、入るか</summary>
        public bool Wants(Photo photo) => !IsOn && Accepts(photo);

        /// <summary>photo を当てると入るか。写真を撃っても入らないスイッチは、いつも false</summary>
        protected virtual bool Accepts(Photo photo) => false;

        protected virtual void Update()
        {
            if (!IsOn || StaysOn) return;
            float left = offTime - Time.time;
            if (left <= 0f) TurnOff();
            else if (glow != null) glow.SetTimeLeft(left);
        }

        /// <summary>入れる。もう入っていたら、切れるまでの時間だけ延ばす</summary>
        protected void TurnOn()
        {
            offTime = Time.time + duration;
            if (IsOn) return;
            IsOn = true;
            if (glow != null) glow.SetLevel(1f);
            SoundPlayer.PlayAt(onSound, transform.position);
            OnSwitched();
            Changed?.Invoke(this);
        }

        /// <summary>セーブから、もう入っている状態に戻す。音は出さず、Changed も呼ばない（動く側は、動く側で戻す）</summary>
        public void RestoreOn()
        {
            if (IsOn || !StaysOn) return;
            IsOn = true;
            if (glow != null) glow.SetLevel(1f);
            OnSwitched();
        }

        protected void TurnOff()
        {
            if (!IsOn) return;
            IsOn = false;
            if (glow != null) glow.SetLevel(0f);
            SoundPlayer.PlayAt(offSound, transform.position);
            OnSwitched();
            Changed?.Invoke(this);
        }

        /// <summary>合わなかったことを、光と音で知らせる。当たったのが写真なら、手札に戻る</summary>
        protected void Refuse()
        {
            if (glow != null) glow.FlashWrong();
            SoundPlayer.PlayAt(wrongSound, transform.position);
            if (TryGetComponent(out GimmickTarget target)) target.Reject();
        }

        /// <summary>入った・切れた直後（見た目を変えるのに使う）</summary>
        protected virtual void OnSwitched() { }
    }
}
