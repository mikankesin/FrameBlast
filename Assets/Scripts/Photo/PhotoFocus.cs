using System;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>
    /// オートフォーカス。構えている間、今撮ったら何がどう写るかを調べ続ける。
    /// さえぎる物を調べる処理が重いので、毎フレームではなく少し間をあけて調べる。
    /// 表示（ViewfinderAfHud）と音（PhotoSounds）は、ここを見る。CinemachineBrain より後で動かす。
    /// </summary>
    [DefaultExecutionOrder(1000)]
    [RequireComponent(typeof(PlayerAim), typeof(PhotoCamera))]
    public class PhotoFocus : MonoBehaviour
    {
        [Tooltip("調べる間隔（秒）")]
        [SerializeField, Range(0.02f, 0.3f)] float interval = 0.066f;
        [Tooltip("写りの良さがこれ以上なら「中」")]
        [SerializeField, Range(0f, 1f)] float middleQuality = 0.45f;
        [Tooltip("写りの良さがこれ以上なら「高」")]
        [SerializeField, Range(0f, 1f)] float highQuality = 0.8f;
        [Tooltip("下の段階に落ちるまでの余裕。境目で色がちらつくのを防ぐ")]
        [SerializeField, Range(0f, 0.2f)] float rankMargin = 0.04f;

        PhotoCamera photoCamera;
        PhotoPreview preview;
        PhotoSubject subject;
        bool isTechnique;
        float nextTime;

        /// <summary>ピントの合っている相手が替わったとき（いなくなったときは呼ばない）</summary>
        public event Action SubjectChanged;
        /// <summary>写りの良さが「高」になったとき</summary>
        public event Action ReachedHigh;
        /// <summary>今撮ると技の写真になる、攻撃の瞬間になったとき</summary>
        public event Action TechniqueReady;
        /// <summary>調べ直したとき（相手がいるときだけ）</summary>
        public event Action Refreshed;

        /// <summary>写る相手がいるか</summary>
        public bool HasSubject => subject != null;
        /// <summary>最後に調べた内容。HasSubject が true のときだけ使える</summary>
        public PhotoPreview Preview => preview;
        public QualityRank Rank { get; private set; }

        void Awake()
        {
            photoCamera = GetComponent<PhotoCamera>();
        }

        void OnDisable()
        {
            subject = null;
        }

        void LateUpdate()
        {
            if (!photoCamera.IsReady)
            {
                subject = null;
                nextTime = 0f;
                return;
            }
            // メニューを開いている間は調べない
            if (Time.timeScale == 0f || Time.unscaledTime < nextTime) return;
            nextTime = Time.unscaledTime + interval;
            Refresh();
        }

        void Refresh()
        {
            if (!photoCamera.TryPreview(out preview) || preview.Subject.IsDisguised)
            {
                subject = null;
                return;
            }

            bool wasTechnique = subject == preview.Subject && isTechnique;
            isTechnique = preview.IsTechnique;
            bool changed = preview.Subject != subject;
            subject = preview.Subject;
            QualityRank before = changed ? QualityRank.Low : Rank;
            Rank = RankOf(preview.Quality, before);

            if (changed) SubjectChanged?.Invoke();
            if (Rank == QualityRank.High && before != QualityRank.High) ReachedHigh?.Invoke();
            if (isTechnique && !wasTechnique) TechniqueReady?.Invoke();
            Refreshed?.Invoke();
        }

        QualityRank RankOf(float quality, QualityRank before)
        {
            if (quality >= highQuality - (before == QualityRank.High ? rankMargin : 0f)) return QualityRank.High;
            if (quality >= middleQuality - (before == QualityRank.Middle ? rankMargin : 0f)) return QualityRank.Middle;
            return QualityRank.Low;
        }
    }
}
