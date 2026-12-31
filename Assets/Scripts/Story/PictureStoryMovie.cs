using System.Collections;
using FrameBlast.Audio;
using FrameBlast.Saving;
using FrameBlast.UI;
using UnityEngine;

namespace FrameBlast.Story
{
    /// <summary>
    /// ダンジョンをクリアして、ワールドに戻ってきたときの紙芝居。
    /// どのダンジョンかではなく、クリアした数で、1 話ずつ順に見せる。1 度見た話は、もう出さない。
    /// 最後の話のあとは、そのまま大遺跡の額縁が開く場面（RuinMovie）へつなぐ。
    /// </summary>
    public class PictureStoryMovie : Movie
    {
        const string IdPrefix = "picture";

        [Header("紙芝居")]
        [SerializeField] PictureStoryData story;
        [Tooltip("クリアした数を数えるダンジョン（シーンの名前）")]
        [SerializeField] string[] dungeonScenes = new string[0];
        [Tooltip("続けて見せる場面。見せる用意ができていなければ、ふつうに終わる")]
        [SerializeField] RuinMovie next;
        [Tooltip("絵を出すときの音")]
        [SerializeField] SoundData pageSound;

        PictureScreen Pictures => (PictureScreen)Screen;

        /// <summary>まだ見ていない話があるか</summary>
        public bool HasNew
        {
            get
            {
                for (int i = 0; i < ReachedCount; i++) if (IsNew(i)) return true;
                return false;
            }
        }

        /// <summary>見せてよい話の数。クリアしたダンジョンの数と同じ</summary>
        int ReachedCount
        {
            get
            {
                if (GameSaver.Current == null) return 0;
                int cleared = 0;
                foreach (string scene in dungeonScenes) if (GameSaver.Current.HasCleared(scene)) cleared++;
                return Mathf.Min(cleared, story.ChapterCount);
            }
        }

        static string IdOf(int chapter) => IdPrefix + (chapter + 1);

        static bool IsNew(int chapter) => !GameSaver.Current.HasSeen(IdOf(chapter));

        void Start()
        {
            if (HasNew) Begin();
        }

        protected override void OnBegin()
        {
            Place(Camera.main.transform);
            Pictures.Prepare();
        }

        protected override IEnumerator Run()
        {
            yield return WaitForLoading();
            yield return new WaitForSeconds(0.5f);
            AllowSkip();
            for (int i = 0; i < ReachedCount; i++)
            {
                if (!IsNew(i)) continue;
                foreach (PictureStoryData.Page page in story.PagesOf(i))
                {
                    SoundPlayer.Play(pageSound);
                    Pictures.Show(page.Picture, page.Line, page.Time);
                    yield return new WaitForSeconds(page.Time);
                }
            }
            yield return Finish();
        }

        protected override IEnumerator Finish()
        {
            if (!next.CanPlay)
            {
                yield return base.Finish();
                yield break;
            }
            ForbidSkip();
            yield return Screen.Darken(0.6f);
            ReturnView();
            EndDark();
            // 次の場面も真っ暗から始まるので、切れ目は見えない
            Screen.gameObject.SetActive(false);
            next.TryPlay();
        }

        protected override void ReturnView()
        {
            for (int i = 0; i < ReachedCount; i++) GameSaver.Current.MarkSeen(IdOf(i));
            base.ReturnView();
        }
    }
}
