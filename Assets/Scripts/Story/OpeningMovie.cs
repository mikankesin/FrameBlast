using System.Collections;
using DG.Tweening;
using FrameBlast.Audio;
using FrameBlast.Photography;
using FrameBlast.Saving;
using FrameBlast.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Story
{
    /// <summary>
    /// 「はじめから」の始まりの場面。
    /// 丘の上で目を覚ます → 起き上がる → 落ちているカメラを拾う → 下に見える村を撮る →
    /// その写真が小さくなると、主人公の後ろから世界を見渡す。タイトルが出て、そのまま動けるようになる。
    /// 写真を撮るまでは、ずっと主人公の目線で見せる。言葉は出さない（何も覚えていないことは、村人の会話で気づく）。
    /// 見終わるまではセーブしないので、途中でゲームを終えたら、次も始めから見られる。
    /// </summary>
    public class OpeningMovie : Movie
    {
        [Header("始まりの場面")]
        [Tooltip("動けるようになったときに立っている場所と向き")]
        [SerializeField] Transform startPoint;
        [Tooltip("InputSystem_Actions の Player/Interact（拾う）")]
        [SerializeField] InputActionReference pickUpAction;

        [Header("見え方")]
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

        [Header("世界を見渡す")]
        [Tooltip("主人公の後ろ。ここから overlook へ、ゆっくり見渡す")]
        [SerializeField] Transform overlookStart;
        [SerializeField] CutsceneView overlook;
        [Tooltip("ふだんのカメラと同じ見え方。ここまで寄ってから、動けるようにする")]
        [SerializeField] CutsceneView handOver;
        [SerializeField, Range(10f, 90f)] float overlookFieldOfView = 55f;
        [Tooltip("ふだんのカメラの視野（度）")]
        [SerializeField, Range(10f, 90f)] float handOverFieldOfView = 60f;
        [Tooltip("見渡し始めてから、タイトルを出すまでの時間（秒）")]
        [SerializeField, Min(0f)] float titleDelay = 4.5f;

        [Header("拾うカメラ")]
        [SerializeField] Transform foundCamera;
        [Tooltip("拾ったカメラを、目の前まで持ち上げる場所と向き（view の子）")]
        [SerializeField] Transform raisedPoint;
        [SerializeField, Min(0.1f)] float raiseTime = 1.1f;

        [Header("写真と音")]
        [SerializeField] PhotoImageRecorder recorder;
        [SerializeField] SoundData raiseSound;
        [SerializeField] SoundData shutterSound;
        [SerializeField] SoundData photoSound;

        RenderTexture picture;

        /// <summary>まぶたや写真も出せる、始まりの場面の画面</summary>
        OpeningScreen Opening => (OpeningScreen)Screen;

        protected override InputAction KeptAction => pickUpAction.action;
        protected override float ReturnYaw => startPoint.eulerAngles.y;

        protected override void Awake()
        {
            base.Awake();
            foundCamera.gameObject.SetActive(false);
        }

        void Start()
        {
            if (GameSaver.Current == null || !GameSaver.Current.IsNewGame) return;
            GameSaver.Current.Hold();
            Begin();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            ReleasePicture();
        }

        protected override void OnBegin()
        {
            player.Teleport(startPoint.position, startPoint.eulerAngles.y);
            foundCamera.gameObject.SetActive(true);
            Place(lying.Point);
            Opening.CloseEyes();
        }

        protected override IEnumerator Run()
        {
            // ロード画面が消えるまで、目を閉じたまま待つ
            yield return WaitForLoading();
            AllowSkip();

            yield return new WaitForSeconds(0.8f);
            yield return Opening.WakeUp();
            yield return new WaitForSeconds(lying.HoldTime);
            yield return MoveTo(sitting);
            yield return new WaitForSeconds(sitting.HoldTime);
            yield return MoveTo(looking);
            yield return new WaitForSeconds(looking.HoldTime);

            Opening.ShowPrompt(InputLabels.Of(pickUpAction.action));
            while (!pickUpAction.action.WasPressedThisFrame()) yield return null;
            Opening.HidePrompt();
            yield return RaiseCamera();

            yield return new WaitForSeconds(framing.HoldTime);
            yield return TakePhoto();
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
            yield return Screen.Darken(raiseTime * 0.25f);

            foundCamera.gameObject.SetActive(false);
            Place(framing.Point);
            view.Lens.FieldOfView = framingFieldOfView;
            Opening.ShowFinder(true);
            yield return new WaitForSeconds(0.25f);
            yield return Screen.Lighten(0.4f);
        }

        /// <summary>撮った写真で画面をおおい、その裏で、主人公の後ろからの見え方に替える</summary>
        IEnumerator TakePhoto()
        {
            ForbidSkip();
            picture = recorder.Record(Camera.main);
            SoundPlayer.Play(shutterSound);
            // 写真の絵は、撮ったフレームを描き終わったときに入る
            yield return null;
            SoundPlayer.Play(photoSound);
            Opening.ShowFinder(false);
            Opening.ShowPhoto(picture);
            foundCamera.gameObject.SetActive(false);
            ShowPlayer();
            Place(overlookStart);
            view.Lens.FieldOfView = overlookFieldOfView;
            StartMusic();
            yield return new WaitForSeconds(0.45f);
            yield return Opening.ShrinkPhoto();
            AllowSkip();
            StartCoroutine(Opening.PutAwayPhoto());
            yield return Overlook();
        }

        /// <summary>世界をゆっくり見渡して、タイトルを出す。最後はふだんのカメラの場所まで寄って、そのまま動けるようにする</summary>
        IEnumerator Overlook()
        {
            StartMove(overlook);
            yield return new WaitForSeconds(titleDelay);
            Opening.ShowTitle();
            yield return new WaitForSeconds(Mathf.Max(0f, overlook.MoveTime - titleDelay) + overlook.HoldTime);

            ForbidSkip();
            Opening.HideSkip();
            Opening.HideTitle();
            DOVirtual.Float(overlookFieldOfView, handOverFieldOfView, handOver.MoveTime, SetFieldOfView).SetEase(Ease.InOutSine).SetId(this).SetLink(gameObject);
            yield return MoveTo(handOver);
            ReturnView();
            End();
            Close();
        }

        void SetFieldOfView(float value) => view.Lens.FieldOfView = value;

        protected override void ReturnView()
        {
            foundCamera.gameObject.SetActive(false);
            base.ReturnView();
        }

        /// <summary>片付けて、最初のセーブをする。書くときに少しつっかえるので、写真が動き終わってからにする</summary>
        protected override void Close()
        {
            GameSaver.Current.Release();
            base.Close();
            ReleasePicture();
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
