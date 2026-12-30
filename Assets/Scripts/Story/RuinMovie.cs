using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using FrameBlast.Abilities;
using FrameBlast.Audio;
using FrameBlast.Effects;
using FrameBlast.Gimmicks;
using FrameBlast.Saving;
using UnityEngine;

namespace FrameBlast.Story
{
    /// <summary>
    /// 能力が全部そろって、ワールドに戻ってきたときの場面。
    /// 大遺跡の石碑が 1 つずつ光る → その光が大きな額縁に集まる → 額縁の中に、入口が開く。
    /// 1 度見たら、もう出さない。
    /// </summary>
    public class RuinMovie : Movie
    {
        const string Id = "ruin";

        [Header("いつ見せるか")]
        [Tooltip("全部自分のものになっていたら見せる")]
        [SerializeField] CameraAbilityData[] abilities = new CameraAbilityData[0];
        [Tooltip("このダンジョンをクリアしていたら、もう見せない（額縁がなくなっているため）")]
        [SerializeField] string lastScene = "LastFrame";

        [Header("見え方")]
        [Tooltip("大遺跡の全体が見えるところ")]
        [SerializeField] CutsceneView far;
        [Tooltip("石碑を写しはじめるところ。ここから stonesView へゆっくり近づく")]
        [SerializeField] Transform stonesStart;
        [Tooltip("石碑が並んで見えるところ")]
        [SerializeField] CutsceneView stonesView;
        [Tooltip("額縁を見上げるところ")]
        [SerializeField] CutsceneView frameView;

        [Header("石碑と額縁")]
        [SerializeField] GimmickGlow[] stones = new GimmickGlow[0];
        [Tooltip("石碑から額縁へ流れる光。stones と同じ順")]
        [SerializeField] LightStream[] streams = new LightStream[0];
        [Tooltip("石碑を 1 つ光らせてから、次を光らせるまでの時間（秒）")]
        [SerializeField, Min(0f)] float stoneInterval = 0.9f;
        [SerializeField, Min(0f)] float streamTime = 2.5f;
        [Tooltip("額縁の中に開く入口（GimmickReveal の content）")]
        [SerializeField] Transform gate;
        [SerializeField, Min(0.1f)] float gateTime = 2.2f;

        [Header("言葉と音")]
        [SerializeField] string stoneLine = "遠くの遺跡で、何かが光っている";
        [SerializeField] string frameLine = "この額縁は、自分が作ったものだ";
        [SerializeField] SoundData stoneSound;
        [SerializeField] SoundData streamSound;
        [SerializeField] SoundData gateSound;

        Vector3 gateScale;

        protected override void Awake()
        {
            base.Awake();
            gateScale = gate.localScale;
        }

        void Start()
        {
            GameSaver saver = GameSaver.Current;
            if (saver == null || saver.HasSeen(Id) || saver.HasCleared(lastScene) || !HasAll()) return;
            Begin();
        }

        bool HasAll()
        {
            if (PlayerAbilities.Current == null) return false;
            IReadOnlyList<CameraAbilityData> owned = PlayerAbilities.Current.Owned;
            foreach (CameraAbilityData ability in abilities)
            {
                bool found = false;
                foreach (CameraAbilityData one in owned) if (one == ability) found = true;
                if (!found) return false;
            }
            return true;
        }

        protected override void OnBegin()
        {
            Place(far.Point);
            Screen.SetDark();
        }

        protected override IEnumerator Run()
        {
            // 石碑のスイッチ（AbilitySwitch）が全部入って、入口が開くのを待ってから、開く前の見た目に戻す
            yield return null;
            yield return null;
            foreach (GimmickGlow stone in stones) stone.SetLevel(0f);
            gate.DOKill();
            gate.gameObject.SetActive(false);

            yield return WaitForLoading();
            yield return new WaitForSeconds(0.6f);
            Screen.ShowBars();
            AllowSkip();
            StartCoroutine(Screen.Lighten(1.2f));
            yield return new WaitForSeconds(far.HoldTime * 0.4f);
            Screen.ShowLine(stoneLine);
            yield return new WaitForSeconds(far.HoldTime * 0.6f);
            Screen.HideLine();

            // 遠くから一気に近づくと酔うので、暗転でつなぐ
            yield return CutTo(stonesStart);
            StartMove(stonesView);
            yield return new WaitForSeconds(0.6f);
            for (int i = 0; i < stones.Length; i++)
            {
                stones[i].SetLevel(1f);
                SoundPlayer.Play(stoneSound);
                yield return new WaitForSeconds(stoneInterval);
            }
            yield return new WaitForSeconds(stonesView.HoldTime);

            foreach (LightStream stream in streams) stream.Play();
            SoundPlayer.Play(streamSound);
            StartMove(frameView);
            yield return new WaitForSeconds(streamTime);
            foreach (LightStream stream in streams) stream.Stop();

            gate.gameObject.SetActive(true);
            gate.localScale = Vector3.zero;
            gate.DOScale(gateScale, gateTime).SetEase(Ease.OutCubic).SetId(this).SetLink(gameObject);
            SoundPlayer.Play(gateSound);
            yield return new WaitForSeconds(gateTime * 0.6f);
            Screen.ShowLine(frameLine);
            yield return new WaitForSeconds(frameView.HoldTime);
            Screen.HideLine();
            yield return new WaitForSeconds(0.4f);
            yield return Finish();
        }

        protected override void ReturnView()
        {
            foreach (GimmickGlow stone in stones) stone.SetLevel(1f);
            foreach (LightStream stream in streams) stream.Clear();
            gate.gameObject.SetActive(true);
            gate.localScale = gateScale;
            GameSaver.Current.MarkSeen(Id);
            base.ReturnView();
        }
    }
}
