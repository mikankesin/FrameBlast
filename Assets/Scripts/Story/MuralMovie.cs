using System.Collections;
using DG.Tweening;
using FrameBlast.Audio;
using FrameBlast.Effects;
using FrameBlast.Saving;
using UnityEngine;

namespace FrameBlast.Story
{
    /// <summary>
    /// 初めて能力の壁画を撮ったときの場面。
    /// 壁画に近づきながら、色が戻っていく → カメラを目の前に上げると、壁画の光がカメラに入っていく。
    /// 見終わると、AbilityMural が能力を渡す。1 度見たら、もう出さない。
    /// </summary>
    public class MuralMovie : Movie
    {
        const string Id = "mural";

        [Header("壁画の場面")]
        [Tooltip("壁画に色が戻りきるまでの時間（秒）")]
        [SerializeField, Min(0.1f)] float colorTime = 4.5f;
        [Tooltip("壁画の全体が見えるところ")]
        [SerializeField] CutsceneView near;
        [Tooltip("光がカメラに入るところを見る")]
        [SerializeField] CutsceneView holding;

        [Header("カメラに光が入る")]
        [Tooltip("目の前に上げるカメラ（view の子）。始まりは、画面の下に隠れている")]
        [SerializeField] Transform heldCamera;
        [Tooltip("目の前まで上げたときの場所と向き（view の子）")]
        [SerializeField] Transform raisedPoint;
        [SerializeField, Min(0.1f)] float raiseTime = 1.2f;
        [Tooltip("壁画からカメラへ流れる光")]
        [SerializeField] LightStream stream;
        [SerializeField, Min(0.1f)] float streamTime = 2.6f;
        [Tooltip("光が入っている間、カメラを照らす光")]
        [SerializeField] Light glow;
        [SerializeField, Min(0f)] float glowIntensity = 60f;

        [Header("言葉と音")]
        [SerializeField] string colorLine = "絵に、色が戻っていく";
        [SerializeField] string cameraLine = "カメラに、光が入ってきた";
        [SerializeField] SoundData raiseSound;
        [SerializeField] SoundData streamSound;
        [SerializeField] SoundData endSound;

        Transform eyeBefore;
        Vector3 loweredPosition;
        Quaternion loweredRotation;

        public float ColorTime => colorTime;

        protected override void Awake()
        {
            base.Awake();
            loweredPosition = heldCamera.localPosition;
            loweredRotation = heldCamera.localRotation;
            heldCamera.gameObject.SetActive(false);
            glow.enabled = false;
        }

        /// <summary>まだ見ていなければ、始める。始めたら true</summary>
        public bool TryPlay()
        {
            if (IsPlaying || GameSaver.Current == null || GameSaver.Current.HasSeen(Id)) return false;
            eyeBefore = Camera.main.transform;
            Begin();
            return true;
        }

        /// <summary>のぞいていた目線から、つなげて始める</summary>
        protected override void OnBegin()
        {
            Place(eyeBefore);
            view.Lens.FieldOfView = Camera.main.fieldOfView;
        }

        protected override IEnumerator Run()
        {
            // シャッターの演出が終わるまで、少し待つ
            yield return new WaitForSeconds(0.5f);
            Screen.ShowBars();
            AllowSkip();
            StartMove(near);
            yield return new WaitForSeconds(near.MoveTime * 0.4f);
            Screen.ShowLine(colorLine);
            yield return new WaitForSeconds(near.MoveTime * 0.6f + near.HoldTime);
            Screen.HideLine();

            StartMove(holding);
            heldCamera.gameObject.SetActive(true);
            SoundPlayer.Play(raiseSound);
            MoveCamera(raisedPoint.localPosition, raisedPoint.localRotation);
            yield return new WaitForSeconds(raiseTime);

            stream.Play();
            SoundPlayer.Play(streamSound);
            glow.enabled = true;
            glow.intensity = 0f;
            glow.DOIntensity(glowIntensity, streamTime * 0.7f).SetId(this).SetLink(gameObject);
            Screen.ShowLine(cameraLine);
            yield return new WaitForSeconds(streamTime);
            stream.Stop();
            yield return new WaitForSeconds(stream.Lifetime);
            SoundPlayer.Play(endSound);
            glow.DOIntensity(0f, 0.9f).SetId(this).SetLink(gameObject);
            yield return new WaitForSeconds(holding.HoldTime);

            Screen.HideLine();
            MoveCamera(loweredPosition, loweredRotation);
            yield return new WaitForSeconds(raiseTime * 0.6f);
            yield return Finish();
        }

        void MoveCamera(Vector3 position, Quaternion rotation)
        {
            DOTween.Sequence().SetId(this).SetLink(gameObject)
                .Join(heldCamera.DOLocalMove(position, raiseTime).SetEase(Ease.InOutSine))
                .Join(heldCamera.DOLocalRotateQuaternion(rotation, raiseTime).SetEase(Ease.InOutSine));
        }

        protected override void ReturnView()
        {
            stream.Clear();
            glow.enabled = false;
            heldCamera.gameObject.SetActive(false);
            GameSaver.Current.MarkSeen(Id);
            base.ReturnView();
        }
    }
}
