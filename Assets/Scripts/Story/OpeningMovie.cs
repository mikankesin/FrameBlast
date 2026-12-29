using System.Collections;
using DG.Tweening;
using FrameBlast.Audio;
using FrameBlast.Photography;
using FrameBlast.Player;
using FrameBlast.Saving;
using FrameBlast.UI;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Story
{
    /// <summary>
    /// 「はじめから」の始まりの場面。
    /// 野原で目を覚ます → 起き上がると村が見える → 落ちているカメラを拾う → 村を撮る → その写真が小さくなって、動けるようになる。
    /// ずっと主人公の目線で見せる。途中でいつでもとばせる。
    /// 見終わるまではセーブしないので、途中でゲームを終えたら、次も始めから見られる。
    /// </summary>
    // 続きを読んだあと（GameSaver）で、曲が流れ始める（FieldMusic）より先に始める
    [DefaultExecutionOrder(-90)]
    public class OpeningMovie : MonoBehaviour
    {
        /// <summary>場面のカメラの Priority。ほかのどのカメラよりも大きくする</summary>
        const int LivePriority = 100;

        [Header("プレイヤー")]
        [SerializeField] PlayerMovement player;
        [SerializeField] PlayerAim aim;
        [Tooltip("場面の間は、敵の攻撃を受けないようにする")]
        [SerializeField] PlayerHitReceiver hits;
        [Tooltip("目線で見せている間は隠すモデル")]
        [SerializeField] Transform playerModel;
        [Tooltip("動けるようになったときに立っている場所と向き")]
        [SerializeField] Transform startPoint;
        [Tooltip("ふだんの画面表示。場面の間は隠す")]
        [SerializeField] Canvas hud;
        [Tooltip("InputSystem_Actions の Player/Interact（拾う）")]
        [SerializeField] InputActionReference pickUpAction;
        [Tooltip("InputSystem_Actions の UI/Cancel（とばす）")]
        [SerializeField] InputActionReference skipAction;

        [Header("見え方")]
        [SerializeField] CinemachineCamera view;
        [Tooltip("寝ころんで空を見ている")]
        [SerializeField] CutsceneView lying;
        [Tooltip("起き上がって、村のほうを見る")]
        [SerializeField] CutsceneView sitting;
        [Tooltip("落ちているカメラを見る")]
        [SerializeField] CutsceneView looking;
        [Tooltip("カメラをのぞいて、村を見る")]
        [SerializeField] CutsceneView framing;
        [Tooltip("カメラをのぞいているときの視野（度）")]
        [SerializeField, Range(10f, 90f)] float framingFieldOfView = 42f;

        [Header("拾うカメラ")]
        [SerializeField] Transform foundCamera;
        [Tooltip("拾ったカメラを、目の前まで持ち上げる場所と向き（view の子）")]
        [SerializeField] Transform raisedPoint;
        [SerializeField, Min(0.1f)] float raiseTime = 1.1f;

        [Header("言葉")]
        [SerializeField] string wakeLine = "ここはどこだろう。何も思い出せない";
        [SerializeField] string villageLine = "向こうに村がある";
        [SerializeField] string cameraLine = "カメラが落ちている";
        [SerializeField] string framingLine = "使い方は、なぜか分かる";

        [Header("画面と音")]
        [SerializeField] OpeningScreen screen;
        [Tooltip("写真を撮って動けるようになるまで、曲を流さない")]
        [SerializeField] FieldMusic music;
        [SerializeField] PhotoImageRecorder recorder;
        [SerializeField] SoundData raiseSound;
        [SerializeField] SoundData shutterSound;
        [SerializeField] SoundData photoSound;

        Renderer[] modelRenderers;
        RenderTexture picture;
        Coroutine playing;
        bool canSkip;

        void Awake()
        {
            view.gameObject.SetActive(false);
            foundCamera.gameObject.SetActive(false);
            screen.gameObject.SetActive(false);
        }

        void Start()
        {
            if (GameSaver.Current == null || !GameSaver.Current.IsNewGame) return;
            Begin();
            playing = StartCoroutine(Play());
        }

        void OnDisable()
        {
            if (Cutscene.InProgress) Cutscene.InProgress = false;
            ReleasePicture();
        }

        void Begin()
        {
            Cutscene.InProgress = true;
            GameSaver.Current.Hold();
            hud.enabled = false;
            hits.enabled = false;
            music.enabled = false;
            MusicPlayer.Stop(2.5f);
            modelRenderers = playerModel.GetComponentsInChildren<Renderer>(true);
            SetModelVisible(false);
            player.Teleport(startPoint.position, startPoint.eulerAngles.y);

            foundCamera.gameObject.SetActive(true);
            view.gameObject.SetActive(true);
            view.Priority = LivePriority;
            Place(lying.Point);
            screen.gameObject.SetActive(true);
            skipAction.action.Enable();
        }

        void Update()
        {
            if (!Cutscene.InProgress) return;
            KeepPlayerStopped();
            if (canSkip && skipAction.action.WasPressedThisFrame())
            {
                canSkip = false;
                StopCoroutine(playing);
                playing = StartCoroutine(Skip());
            }
        }

        /// <summary>拾うボタンだけを残して、プレイヤーの操作を止める。Cinemachine などが有効に戻しても、止めておく</summary>
        void KeepPlayerStopped()
        {
            foreach (InputAction action in pickUpAction.action.actionMap)
            {
                if (action == pickUpAction.action) action.Enable();
                else if (action.enabled) action.Disable();
            }
        }

        IEnumerator Play()
        {
            // ロード画面が消えるまで、目を閉じたまま待つ
            while (FindFirstObjectByType<LoadingScreen>() != null) yield return null;
            canSkip = true;
            screen.ShowSkip();

            yield return new WaitForSeconds(0.8f);
            yield return screen.WakeUp();
            screen.ShowLine(wakeLine);
            yield return new WaitForSeconds(lying.HoldTime);

            screen.HideLine();
            yield return MoveTo(sitting);
            screen.ShowLine(villageLine);
            yield return new WaitForSeconds(sitting.HoldTime);

            screen.HideLine();
            yield return MoveTo(looking);
            screen.ShowLine(cameraLine);
            yield return new WaitForSeconds(looking.HoldTime);

            screen.ShowPrompt(InputLabels.Of(pickUpAction.action));
            while (!pickUpAction.action.WasPressedThisFrame()) yield return null;
            screen.HidePrompt();
            screen.HideLine();
            yield return RaiseCamera();

            yield return new WaitForSeconds(0.5f);
            screen.ShowLine(framingLine);
            yield return new WaitForSeconds(framing.HoldTime);
            screen.HideLine();
            yield return TakePhoto();
        }

        IEnumerator MoveTo(CutsceneView next)
        {
            Transform eye = view.transform;
            DOTween.Sequence().SetLink(gameObject).SetId(this)
                .Join(eye.DOMove(next.Point.position, next.MoveTime).SetEase(Ease.InOutSine))
                .Join(eye.DORotateQuaternion(next.Point.rotation, next.MoveTime).SetEase(Ease.InOutSine));
            yield return new WaitForSeconds(next.MoveTime);
        }

        /// <summary>拾ったカメラを目の前まで持ち上げ、暗くなっている間に、のぞいた見え方へ替える</summary>
        IEnumerator RaiseCamera()
        {
            SoundPlayer.Play(raiseSound);
            foundCamera.SetParent(raisedPoint, true);
            DOTween.Sequence().SetLink(gameObject).SetId(this)
                .Join(foundCamera.DOLocalMove(Vector3.zero, raiseTime).SetEase(Ease.InOutSine))
                .Join(foundCamera.DOLocalRotateQuaternion(Quaternion.identity, raiseTime).SetEase(Ease.InOutSine));
            yield return new WaitForSeconds(raiseTime * 0.75f);
            yield return screen.Darken(raiseTime * 0.25f);

            foundCamera.gameObject.SetActive(false);
            Place(framing.Point);
            view.Lens.FieldOfView = framingFieldOfView;
            screen.ShowFinder(true);
            yield return new WaitForSeconds(0.25f);
            yield return screen.Lighten(0.4f);
        }

        /// <summary>撮った写真で画面をおおい、その裏で、ふだんのカメラに戻す</summary>
        IEnumerator TakePhoto()
        {
            canSkip = false;
            picture = recorder.Record(Camera.main);
            SoundPlayer.Play(shutterSound);
            // 写真の絵は、撮ったフレームを描き終わったときに入る
            yield return null;
            SoundPlayer.Play(photoSound);
            screen.ShowFinder(false);
            screen.ShowPhoto(picture);
            ReturnView();
            yield return new WaitForSeconds(0.45f);
            yield return screen.ShrinkPhoto();
            End();
            yield return screen.PutAwayPhoto();
            Close();
        }

        IEnumerator Skip()
        {
            yield return screen.Darken(0.35f);
            DOTween.Kill(this);
            screen.Clear();
            ReturnView();
            yield return new WaitForSeconds(0.4f);
            End();
            yield return screen.Lighten(0.5f);
            Close();
        }

        /// <summary>ふだんのカメラと曲に戻す。画面をおおっている間に呼ぶ</summary>
        void ReturnView()
        {
            foundCamera.gameObject.SetActive(false);
            SetModelVisible(true);
            aim.SnapThirdPerson(startPoint.eulerAngles.y);
            view.gameObject.SetActive(false);
            music.enabled = true;
        }

        /// <summary>動けるようにする</summary>
        void End()
        {
            Cutscene.InProgress = false;
            pickUpAction.action.actionMap.Enable();
            hits.enabled = true;
            hud.enabled = true;
        }

        /// <summary>片付けて、最初のセーブをする。書くときに少しつっかえるので、写真が動き終わってからにする</summary>
        void Close()
        {
            GameSaver.Current.Release();
            screen.gameObject.SetActive(false);
            ReleasePicture();
            playing = null;
        }

        void Place(Transform point) => view.transform.SetPositionAndRotation(point.position, point.rotation);

        void SetModelVisible(bool visible)
        {
            foreach (Renderer part in modelRenderers) part.forceRenderingOff = !visible;
        }

        void ReleasePicture()
        {
            if (picture == null) return;
            picture.Release();
            Destroy(picture);
            picture = null;
        }
    }
}
