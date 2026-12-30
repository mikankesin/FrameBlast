using FrameBlast.Combat;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Gimmicks
{
    /// <summary>
    /// 【5. 見せる門番】お題に合う写真を当てると入るスイッチ。お題は、額に入れた見本の写真で見せる（文字は使わない）。
    /// 合った写真は、となりの額に入って残る。合わなかったときは、見本が光って、写真が手札に戻る。
    /// </summary>
    [RequireComponent(typeof(GimmickTarget))]
    public class PhotoRequestSwitch : GimmickSwitch
    {
        [Header("お題")]
        [Tooltip("写っていてほしいもの。空なら何でもよい")]
        [SerializeField] SubjectData subject;
        [Tooltip("撮った方向も合わせるか（モンスターのとき）")]
        [SerializeField] bool matchDirection = true;
        [SerializeField] ShotDirection direction = ShotDirection.Front;
        [Tooltip("撮った高さも合わせるか（モンスターのとき）")]
        [SerializeField] bool matchElevation;
        [SerializeField] ShotElevation elevation = ShotElevation.Level;
        [Tooltip("必要な写りの良さ")]
        [SerializeField, Range(0f, 1f)] float minQuality = 0.3f;

        [Header("額")]
        [Tooltip("見本の写真を飾ってある額")]
        [SerializeField] GimmickPhotoFrame sampleFrame;
        [Tooltip("合った写真を入れる額。空なら入れない")]
        [SerializeField] GimmickPhotoFrame answerFrame;

        GimmickTarget target;
        RenderTexture answer;

        void Awake()
        {
            target = GetComponent<GimmickTarget>();
        }

        void OnEnable() => target.PhotoReceived += OnPhotoReceived;

        void OnDisable() => target.PhotoReceived -= OnPhotoReceived;

        void OnDestroy()
        {
            if (answer == null) return;
            answer.Release();
            Destroy(answer);
        }

        void OnPhotoReceived(Photo photo, Hit hit)
        {
            if (IsOn) return;
            if (!Accepts(photo))
            {
                Refuse();
                if (sampleFrame != null) sampleFrame.Flash();
                return;
            }
            Frame(photo.Image);
            TurnOn();
        }

        protected override void OnSwitched()
        {
            target.IsClosed = IsOn && StaysOn;
            // セーブから戻したときは、撃った写真が残っていないので、見本と同じ写真を入れておく
            if (IsOn && answer == null && answerFrame != null) answerFrame.Show(sampleFrame.Picture);
        }

        protected override bool Accepts(Photo photo)
        {
            if (subject != null && photo.Subject != subject) return false;
            if (photo.Quality < minQuality) return false;
            if (photo.Kind != SubjectKind.Monster) return true;
            return (!matchDirection || photo.Direction == direction) && (!matchElevation || photo.Elevation == elevation);
        }

        /// <summary>写真の絵を写し取って、額に入れる（元の絵は、写真の紙と一緒に消える）</summary>
        void Frame(RenderTexture image)
        {
            if (answerFrame == null || image == null) return;
            answer = new RenderTexture(image.descriptor);
            Graphics.CopyTexture(image, answer);
            answerFrame.Show(answer);
        }
    }
}
