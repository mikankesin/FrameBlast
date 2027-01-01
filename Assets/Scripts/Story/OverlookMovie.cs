using System.Collections;
using DG.Tweening;
using FrameBlast.Saving;
using FrameBlast.UI;
using UnityEngine;

namespace FrameBlast.Story
{
    /// <summary>
    /// 世界を見渡す場面。始まりの丘を少し歩いたところで、ふだんの見え方からゆっくり上がって見渡し、タイトルを出す。
    /// 終わると、元の見え方に戻って、そのまま歩き続けられる。1 度だけ見せる。
    /// </summary>
    public class OverlookMovie : Movie
    {
        const string SeenId = "overlook";

        [Header("始めるとき")]
        [Tooltip("始まりの丘の、立っていた場所")]
        [SerializeField] Transform startPoint;
        [Tooltip("そこからこれだけ離れたら見せる（m）")]
        [SerializeField, Min(1f)] float walkDistance = 13f;
        [Tooltip("動けるようになってから、これより前には見せない（秒）")]
        [SerializeField, Min(0f)] float minWait = 3f;
        [Tooltip("これより離れていたら、もう見せない（前のセーブの続きなど。m）")]
        [SerializeField, Min(1f)] float maxDistance = 60f;

        [Header("世界を見渡す")]
        [Tooltip("見渡し始めるところ。ふだんの見え方から、まずここを向く")]
        [SerializeField] CutsceneView sweepStart;
        [Tooltip("見渡し終わるところ。タイトルを出す")]
        [SerializeField] CutsceneView overlook;
        [SerializeField, Range(10f, 90f)] float overlookFieldOfView = 55f;
        [Tooltip("overlook へ動き始めてから、タイトルを出すまでの時間（秒）")]
        [SerializeField, Min(0f)] float titleDelay = 5f;
        [Tooltip("元の見え方に戻る時間（秒）。短いと酔いやすい")]
        [SerializeField, Min(0.1f)] float returnTime = 5f;

        Vector3 basePosition;
        Quaternion baseRotation;
        float baseFieldOfView;

        OpeningScreen Opening => (OpeningScreen)Screen;

        /// <summary>これから見せるか。まだ歩き出していないときも true</summary>
        public static bool IsPending => GameSaver.Current != null && GameSaver.Current.IsHinting && !GameSaver.Current.HasSeen(SeenId);

        IEnumerator Start()
        {
            if (!IsPending) yield break;
            // 始まりの場面が始まるのを待ってから、終わるまで待つ
            yield return null;
            while (Cutscene.InProgress) yield return null;

            float startTime = Time.time;
            while (Time.time - startTime < minWait || Distance() < walkDistance || !CanBegin()) yield return null;
            if (Distance() > maxDistance) yield break;
            Begin();
        }

        float Distance()
        {
            Vector3 offset = player.transform.position - startPoint.position;
            offset.y = 0f;
            return offset.magnitude;
        }

        /// <summary>ジャンプ・回避・構え・メニューの途中では始めない</summary>
        bool CanBegin() => Time.timeScale > 0f && player.IsGrounded && !player.IsDodging && !aim.IsAiming && !Cutscene.InProgress;

        protected override void OnBegin()
        {
            ShowPlayer();
            Opening.Clear();
            Camera camera = Camera.main;
            basePosition = camera.transform.position;
            baseRotation = camera.transform.rotation;
            baseFieldOfView = camera.fieldOfView;
            view.transform.SetPositionAndRotation(basePosition, baseRotation);
            view.Lens.FieldOfView = baseFieldOfView;
        }

        protected override IEnumerator Run()
        {
            AllowSkip();
            StartMusic();
            Zoom(overlookFieldOfView, sweepStart.MoveTime);
            yield return MoveTo(sweepStart);
            yield return new WaitForSeconds(sweepStart.HoldTime);
            StartMove(overlook);
            yield return new WaitForSeconds(titleDelay);
            Opening.ShowTitle();
            yield return new WaitForSeconds(Mathf.Max(0f, overlook.MoveTime - titleDelay) + overlook.HoldTime);

            Opening.HideTitle();
            Zoom(baseFieldOfView, returnTime);
            StartMove(basePosition, baseRotation, returnTime);
            yield return new WaitForSeconds(returnTime);
            ForbidSkip();
            Opening.HideSkip();
            ReturnView();
            End();
            Close();
        }

        void Zoom(float fieldOfView, float time)
        {
            DOVirtual.Float(view.Lens.FieldOfView, fieldOfView, time, value => view.Lens.FieldOfView = value).SetEase(Ease.InOutSine).SetId(this).SetLink(gameObject);
        }

        /// <summary>ふだんのカメラは、始まる前のままで待っているので、向きはそろえ直さない</summary>
        protected override void ReturnView()
        {
            view.gameObject.SetActive(false);
            StartMusic();
        }

        protected override void Close()
        {
            GameSaver.Current.MarkSeen(SeenId);
            base.Close();
        }
    }
}
