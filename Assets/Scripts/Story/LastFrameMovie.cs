using System.Collections;
using FrameBlast.Audio;
using FrameBlast.Bosses;
using FrameBlast.Effects;
using FrameBlast.Saving;
using FrameBlast.UI;
using UnityEngine;

namespace FrameBlast.Story
{
    /// <summary>
    /// 大遺跡の額縁の中で、ヌシの舞台の手前（このオブジェクトの範囲）に、初めて着いたときの場面。
    /// 時計や額縁が浮かぶ舞台を見渡す → 床から大きな額縁がせり上がる → 思い出の光が集まって、最後の敵が目を開ける。
    /// 1 度見たら、もう出さない。
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class LastFrameMovie : Movie
    {
        const string Id = "lastFrame";

        [Header("最後の敵")]
        [SerializeField] BossEncounter encounter;
        [Tooltip("まわりから額縁へ集まる光")]
        [SerializeField] LightStream stream;
        [SerializeField, Min(0f)] float gemInterval = 0.7f;

        [Header("見え方")]
        [Tooltip("始まりの見え方。舞台の外を見渡す")]
        [SerializeField] CutsceneView around;
        [Tooltip("舞台の真ん中が見えるところ")]
        [SerializeField] CutsceneView stage;
        [Tooltip("せり上がった額縁を見上げるところ")]
        [SerializeField] CutsceneView front;
        [Tooltip("目が開くところ")]
        [SerializeField] CutsceneView eye;

        [Header("音")]
        [SerializeField] SoundData streamSound;

        FrameEntrance entrance;
        float viewField;

        static bool IsUnseen => GameSaver.Current != null && !GameSaver.Current.HasSeen(Id);

        protected override void Awake()
        {
            base.Awake();
            viewField = view.Lens.FieldOfView;
        }

        // 手前の足場からも舞台が見えるので、現れるまでは額縁を隠しておく
        IEnumerator Start()
        {
            if (!IsUnseen) yield break;
            while (encounter.Boss == null) yield return null;
            entrance = encounter.Boss.GetComponent<FrameEntrance>();
            entrance.Hide();
        }

        // 続きから始めると、始めからこの範囲の中に立っていることがあるので、入った瞬間だけでなく、いる間ずっと見る
        void OnTriggerStay(Collider other)
        {
            if (IsPlaying || entrance == null || !IsUnseen || other.gameObject != player.gameObject) return;
            if (FindFirstObjectByType<LoadingScreen>() != null) return;
            Begin();
        }

        /// <summary>今の見え方のまま始めて、暗くしてから舞台へ移る</summary>
        protected override void OnBegin()
        {
            Transform eye = Camera.main.transform;
            Place(eye);
            view.Lens.FieldOfView = Camera.main.fieldOfView;
        }

        protected override IEnumerator Run()
        {
            yield return Screen.Darken(0.4f);
            view.Lens.FieldOfView = viewField;
            Place(around.Point);
            yield return new WaitForSeconds(0.4f);
            Screen.ShowBars();
            AllowSkip();
            StartCoroutine(Screen.Lighten(1.2f));
            yield return new WaitForSeconds(around.HoldTime);
            yield return MoveTo(stage);
            yield return new WaitForSeconds(stage.HoldTime);

            entrance.Rise();
            StartMove(front);
            yield return new WaitForSeconds(Mathf.Max(entrance.RiseTime, front.MoveTime));

            stream.Play();
            SoundPlayer.Play(streamSound);
            for (int i = 0; i < entrance.GemCount; i++)
            {
                yield return new WaitForSeconds(gemInterval);
                entrance.LightGem(i);
            }
            stream.Stop();
            yield return new WaitForSeconds(front.HoldTime);

            StartMove(eye);
            yield return new WaitForSeconds(eye.MoveTime * 0.4f);
            entrance.OpenEye();
            yield return new WaitForSeconds(Mathf.Max(entrance.OpenTime, eye.MoveTime * 0.6f));
            yield return new WaitForSeconds(eye.HoldTime);
            yield return Finish();
        }

        protected override void ReturnView()
        {
            entrance.Complete();
            stream.Clear();
            GameSaver.Current.MarkSeen(Id);
            base.ReturnView();
        }
    }
}
