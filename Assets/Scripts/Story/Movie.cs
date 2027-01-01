using System.Collections;
using DG.Tweening;
using FrameBlast.Audio;
using FrameBlast.Player;
using FrameBlast.UI;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Story
{
    /// <summary>
    /// 物語の場面（ムービー）の土台。
    /// 場面の間は、プレイヤーの操作・ふだんの画面表示・敵の攻撃を止め、場面のカメラ（view）で見せる。
    /// 途中でいつでもとばせる。とばしても、見終わったときと同じ状態（ReturnView）になる。
    /// 何をどの順に見せるかは、派生したクラスの Run に書く。
    /// </summary>
    // 続きを読んだあと（GameSaver）で、曲が流れ始める（FieldMusic）より先に始める
    [DefaultExecutionOrder(-90)]
    public abstract class Movie : MonoBehaviour
    {
        /// <summary>場面のカメラの Priority。ほかのどのカメラよりも大きくする</summary>
        const int LivePriority = 100;

        [Header("プレイヤー")]
        [SerializeField] protected PlayerMovement player;
        [SerializeField] protected PlayerAim aim;
        [Tooltip("場面の間は、敵の攻撃を受けないようにする")]
        [SerializeField] PlayerHitReceiver hits;
        [Tooltip("ふだんの画面表示。場面の間は隠す")]
        [SerializeField] Canvas hud;
        [Tooltip("Player の操作のどれか 1 つ。場面の間、この操作が入っている Player マップを止める")]
        [SerializeField] InputActionReference anyPlayerAction;
        [Tooltip("InputSystem_Actions の UI/Cancel（とばす）")]
        [SerializeField] InputActionReference skipAction;

        [Header("場面のカメラと画面")]
        [SerializeField] protected CinemachineCamera view;
        [SerializeField] MovieScreen screen;
        [Tooltip("場面の間は、曲を流さない。空なら、そのまま流す")]
        [SerializeField] FieldMusic music;

        Renderer[] modelRenderers;
        Coroutine playing;
        float baseFieldOfView;
        bool canSkip;

        /// <summary>見せている間か（画面が明るく戻って、片付くまで）</summary>
        public bool IsPlaying { get; private set; }

        protected MovieScreen Screen => screen;

        /// <summary>場面の間も使える、プレイヤーの操作。なければ null</summary>
        protected virtual InputAction KeptAction => null;
        /// <summary>見終わったあとの、ふだんのカメラの向き（度）</summary>
        protected virtual float ReturnYaw => player.transform.eulerAngles.y;

        protected virtual void Awake()
        {
            baseFieldOfView = view.Lens.FieldOfView;
            view.gameObject.SetActive(false);
            screen.gameObject.SetActive(false);
        }

        protected virtual void OnDisable()
        {
            if (IsPlaying) Cutscene.InProgress = false;
            IsPlaying = false;
        }

        /// <summary>場面を始める</summary>
        protected void Begin()
        {
            IsPlaying = true;
            Cutscene.InProgress = true;
            hud.enabled = false;
            hits.enabled = false;
            if (music != null)
            {
                music.enabled = false;
                MusicPlayer.Stop(2.5f);
            }
            modelRenderers = aim.ModelRoot.GetComponentsInChildren<Renderer>(true);
            SetModelVisible(false);

            view.Lens.FieldOfView = baseFieldOfView;
            view.Priority = LivePriority;
            view.gameObject.SetActive(true);
            screen.gameObject.SetActive(true);
            skipAction.action.Enable();
            KeepPlayerStopped();
            OnBegin();
            playing = StartCoroutine(Run());
        }

        /// <summary>場面のカメラと画面が出たところ。始めの見え方を決める</summary>
        protected virtual void OnBegin() { }

        /// <summary>場面の中身。最後に Finish を呼ぶ</summary>
        protected abstract IEnumerator Run();

        void Update()
        {
            if (!IsPlaying || !Cutscene.InProgress) return;
            KeepPlayerStopped();
            if (!canSkip || !skipAction.action.WasPressedThisFrame()) return;
            StopCoroutine(playing);
            playing = StartCoroutine(Finish());
        }

        /// <summary>プレイヤーの操作を止める。Cinemachine などが有効に戻しても、止めておく</summary>
        void KeepPlayerStopped()
        {
            foreach (InputAction action in anyPlayerAction.action.actionMap)
            {
                if (action == KeptAction) action.Enable();
                else if (action.enabled) action.Disable();
            }
        }

        // ---- 場面の中で使う ----

        /// <summary>ロード画面が消えるまで待つ</summary>
        protected static IEnumerator WaitForLoading()
        {
            while (FindFirstObjectByType<LoadingScreen>() != null) yield return null;
        }

        protected void AllowSkip()
        {
            canSkip = true;
            screen.ShowSkip();
        }

        /// <summary>もうとばせないようにする</summary>
        protected void ForbidSkip() => canSkip = false;

        /// <summary>隠していた主人公のモデルを出す。場面の中で主人公を映すときは、終わる前に呼ぶ</summary>
        protected void ShowPlayer() => SetModelVisible(true);

        /// <summary>止めていた曲を流す。場面の中で流し始めるときは、終わる前に呼ぶ</summary>
        protected void StartMusic()
        {
            if (music != null) music.enabled = true;
        }

        protected void Place(Transform point) => view.transform.SetPositionAndRotation(point.position, point.rotation);

        /// <summary>今の見え方から next まで、ゆっくり動かす。着くまで待つ</summary>
        protected IEnumerator MoveTo(CutsceneView next)
        {
            StartMove(next);
            yield return new WaitForSeconds(next.MoveTime);
        }

        /// <summary>next まで動かし始める。待たない</summary>
        protected void StartMove(CutsceneView next)
        {
            StartMove(next.Point.position, next.Point.rotation, next.MoveTime);
        }

        protected void StartMove(Vector3 position, Quaternion rotation, float time)
        {
            Transform eye = view.transform;
            DOTween.Sequence().SetLink(gameObject).SetId(this)
                .Join(eye.DOMove(position, time).SetEase(Ease.InOutSine))
                .Join(eye.DORotateQuaternion(rotation, time).SetEase(Ease.InOutSine));
        }

        /// <summary>一度暗くして、遠くの見え方へ替える</summary>
        protected IEnumerator CutTo(Transform point, float darkTime = 0.5f, float lightTime = 0.8f)
        {
            yield return screen.Darken(darkTime);
            DOTween.Kill(this);
            Place(point);
            // 新しい場所を描く準備で、少しつっかえる。暗い間に済ませる
            yield return new WaitForSeconds(0.4f);
            yield return screen.Lighten(lightTime);
        }

        // ---- 終わり方 ----

        /// <summary>暗くしている間に元へ戻して、動けるようにする。とばしたときも、これで終わる</summary>
        protected virtual IEnumerator Finish()
        {
            canSkip = false;
            yield return screen.Darken(0.35f);
            DOTween.Kill(this);
            screen.Clear();
            ReturnView();
            yield return new WaitForSeconds(0.4f);
            End();
            yield return screen.Lighten(0.5f);
            Close();
        }

        /// <summary>見終わったら曲を流すか。false なら、静かなままにして、次の場面に任せる</summary>
        protected virtual bool PlaysMusicAfter => true;

        /// <summary>ふだんのカメラと曲に戻し、場面で変えたものを、見終わったあとの状態にする。画面をおおっている間に呼ぶ</summary>
        protected virtual void ReturnView()
        {
            ShowPlayer();
            aim.SnapThirdPerson(ReturnYaw);
            view.gameObject.SetActive(false);
            if (PlaysMusicAfter) StartMusic();
        }

        /// <summary>動けるようにする</summary>
        protected void End()
        {
            Cutscene.InProgress = false;
            anyPlayerAction.action.actionMap.Enable();
            hits.enabled = true;
            hud.enabled = true;
        }

        /// <summary>画面を暗くしたまま終える。続けて別の画面を出すとき（操作は止まったままなので、出した画面が受け持つ）</summary>
        protected void EndDark()
        {
            Cutscene.InProgress = false;
            playing = null;
            IsPlaying = false;
        }

        /// <summary>片付ける</summary>
        protected virtual void Close()
        {
            screen.gameObject.SetActive(false);
            playing = null;
            IsPlaying = false;
        }

        void SetModelVisible(bool visible)
        {
            foreach (Renderer part in modelRenderers) part.forceRenderingOff = !visible;
        }
    }
}
