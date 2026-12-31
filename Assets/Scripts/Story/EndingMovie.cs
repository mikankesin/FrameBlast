using System.Collections;
using FrameBlast.Audio;
using FrameBlast.Dungeons;
using FrameBlast.Effects;
using FrameBlast.Gimmicks;
using UnityEngine;

namespace FrameBlast.Story
{
    /// <summary>
    /// 最後の敵を倒したときの場面。
    /// 額縁が倒れて割れる → 閉じ込められていた時間が空へ帰って、色が戻り、浮いた時計が動き出す → 村の時計塔の針が動き出す。
    /// 終わっても画面は暗いままにして、続けて終わりの画面（EndingMenu）を出す。
    /// </summary>
    public class EndingMovie : Movie
    {
        [Header("額縁が割れる")]
        [Tooltip("額縁が倒れるところ")]
        [SerializeField] CutsceneView fall;
        [Tooltip("光が空へ帰るところ")]
        [SerializeField] CutsceneView sky;
        [SerializeField] LightStream release;
        [SerializeField] SoundData releaseSound;
        [Tooltip("光が空へ帰るときに、この場所の色を戻す")]
        [SerializeField] ColorDrain colors;
        [Tooltip("動き出す、浮いた時計の針など")]
        [SerializeField] GimmickMotion[] floatingClocks = new GimmickMotion[0];

        [Header("時計塔")]
        [Tooltip("ワールドの時計塔を写した場所。ふだんは切っておく")]
        [SerializeField] GameObject tower;
        [Tooltip("時計塔を見せている間は消す、この場所の光")]
        [SerializeField] Light[] arenaLights = new Light[0];
        [SerializeField] ClockRestart clock;
        [SerializeField] CrowdLookUp crowd;
        [Tooltip("時計の針を見上げるところ")]
        [SerializeField] Transform dialStart;
        [SerializeField] CutsceneView dial;
        [Tooltip("広場の人たちと時計塔")]
        [SerializeField] Transform plazaStart;
        [SerializeField] CutsceneView plaza;
        [Tooltip("ベンチに置いたカメラと時計塔")]
        [SerializeField] Transform benchStart;
        [SerializeField] CutsceneView bench;

        protected override void Awake()
        {
            base.Awake();
            tower.SetActive(false);
        }

        public void Play()
        {
            if (!IsPlaying) Begin();
        }

        protected override void OnBegin() => Screen.SetDark();

        protected override IEnumerator Run()
        {
            Place(fall.Point);
            yield return new WaitForSeconds(0.15f);
            Screen.ShowBars();
            AllowSkip();
            yield return Screen.Lighten(0.35f);
            yield return new WaitForSeconds(fall.HoldTime);

            release.Play();
            SoundPlayer.Play(releaseSound);
            colors.Restore(sky.MoveTime);
            foreach (GimmickMotion motion in floatingClocks) motion.IsPowered = true;
            yield return MoveTo(sky);
            yield return new WaitForSeconds(sky.HoldTime);
            release.Stop();

            yield return Screen.Darken(1f);
            release.Clear();
            ShowTower(true);
            Place(dialStart);
            // 地面や木を初めて描くので、つっかえる。暗い間に済ませる
            yield return new WaitForSeconds(1.2f);
            yield return Screen.Lighten(1.2f);
            StartMove(dial);
            clock.Begin();
            yield return new WaitForSeconds(dial.MoveTime + dial.HoldTime);

            yield return CutTo(plazaStart);
            crowd.Begin();
            yield return MoveTo(plaza);
            yield return new WaitForSeconds(plaza.HoldTime);

            yield return CutTo(benchStart);
            yield return MoveTo(bench);
            yield return new WaitForSeconds(bench.HoldTime);
            yield return Finish();
        }

        /// <summary>時計塔を写した場所と、ヌシの舞台を入れ替える</summary>
        void ShowTower(bool show)
        {
            tower.SetActive(show);
            foreach (Light one in arenaLights) one.enabled = !show;
        }

        /// <summary>暗いまま終える。このあと、終わりの画面が上に重なって出る</summary>
        protected override IEnumerator Finish()
        {
            ForbidSkip();
            yield return Screen.Darken(1f);
            Screen.Clear();
            ShowTower(false);
            colors.Restore(0f);
            release.Clear();
            ReturnView();
            EndDark();
        }
    }
}
