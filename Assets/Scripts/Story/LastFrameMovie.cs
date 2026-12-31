using System.Collections;
using FrameBlast.Audio;
using FrameBlast.Bosses;
using FrameBlast.Effects;
using FrameBlast.Saving;
using UnityEngine;

namespace FrameBlast.Story
{
    /// <summary>
    /// 大遺跡の額縁の中に、初めて入ったときの場面。
    /// 時計や額縁が浮かぶ舞台を見渡す → 床から大きな額縁がせり上がる → 思い出の光が集まって、最後の敵が目を開ける。
    /// 1 度見たら、もう出さない。
    /// </summary>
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

        void Start()
        {
            if (GameSaver.Current == null || GameSaver.Current.HasSeen(Id)) return;
            Begin();
        }

        protected override void OnBegin()
        {
            Place(around.Point);
            Screen.SetDark();
        }

        protected override IEnumerator Run()
        {
            while (encounter.Boss == null) yield return null;
            entrance = encounter.Boss.GetComponent<FrameEntrance>();
            entrance.Hide();

            yield return WaitForLoading();
            yield return new WaitForSeconds(0.5f);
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
