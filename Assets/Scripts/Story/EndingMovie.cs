using System.Collections;
using FrameBlast.Audio;
using FrameBlast.Effects;
using FrameBlast.Gimmicks;
using UnityEngine;

namespace FrameBlast.Story
{
    /// <summary>
    /// 最後の敵を倒したときの場面。
    /// 額縁が倒れて割れる → 閉じ込められていた時間が空へ帰り、浮いた時計が動き出す → 村の時計塔の針が動き出す。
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

        [Header("言葉")]
        [SerializeField] string releaseLine = "切り取った時間が、帰っていく";
        [SerializeField] string dialLine = "止まっていた時計が、動き出した";
        [SerializeField] string plazaLine = "町の人も、忘れていたことを思い出した";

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
            foreach (GimmickMotion motion in floatingClocks) motion.IsPowered = true;
            StartMove(sky);
            yield return new WaitForSeconds(sky.MoveTime * 0.4f);
            Screen.ShowLine(releaseLine);
            yield return new WaitForSeconds(sky.MoveTime * 0.6f + sky.HoldTime);
            Screen.HideLine();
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
            yield return new WaitForSeconds(dial.MoveTime * 0.45f);
            Screen.ShowLine(dialLine);
            yield return new WaitForSeconds(dial.MoveTime * 0.55f + dial.HoldTime);
            Screen.HideLine();

            yield return CutTo(plazaStart);
            crowd.Begin();
            StartMove(plaza);
            yield return new WaitForSeconds(plaza.MoveTime * 0.3f);
            Screen.ShowLine(plazaLine);
            yield return new WaitForSeconds(plaza.MoveTime * 0.7f + plaza.HoldTime);
            Screen.HideLine();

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
            release.Clear();
            ReturnView();
            EndDark();
        }
    }
}
