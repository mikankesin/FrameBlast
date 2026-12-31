using System.Collections.Generic;
using FrameBlast.Dungeons;
using FrameBlast.Saving;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// ワールドの入口（DungeonGate）に触ったときに開く、行き先を選ぶ画面。
    /// 左の一覧から選ぶと、右に写真と説明が出る。決めると、ワールドをセーブしてから、そのダンジョンに入る。
    /// </summary>
    public class DungeonMenu : GameMenu
    {
        const string ManyTitle = "ダンジョンを選ぶ";
        const string SingleTitle = "ダンジョンに入る";
        const string ProgressNote = "　続きから";
        const string FailedNote = "セーブできませんでした。もう一度選ぶと、セーブしないで入ります";

        /// <summary>最後に入ったダンジョン。戻ってきて開いたとき、そこから選べるようにする</summary>
        static string lastScene;

        [Tooltip("画面の題。行き先が 1 つだけの入口では、言葉が変わる")]
        [SerializeField] TMP_Text menuTitle;

        [Header("一覧")]
        [SerializeField] CanvasGroup listGroup;
        [SerializeField] RectTransform list;
        [SerializeField] DungeonRowView rowPrefab;
        [Tooltip("種類の変わり目にあける高さ")]
        [SerializeField, Min(0f)] float groupSpace = 18f;

        [Header("選んでいるダンジョン")]
        [SerializeField] Image picture;
        [SerializeField] TMP_Text headingLabel;
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TMP_Text summaryLabel;
        [Tooltip("セーブできなかったときのお知らせ")]
        [SerializeField] TMP_Text noteLabel;

        [Header("入る")]
        [SerializeField] PlayerSaver player;
        [SerializeField] LoadingScreen loadingScreenPrefab;

        readonly List<DungeonRowView> rows = new List<DungeonRowView>();
        DungeonGate gate;
        /// <summary>セーブできなくて、もう一度選ぶのを待っている行き先</summary>
        DungeonStage waiting;
        bool leaving;

        protected override void OnEnable()
        {
            base.OnEnable();
            DungeonGate.Touched += OnTouched;
        }

        protected override void OnDisable()
        {
            DungeonGate.Touched -= OnTouched;
            base.OnDisable();
        }

        void OnTouched(DungeonGate touched)
        {
            if (!CanOpen) return;
            IReadOnlyList<DungeonStage> stages = touched.Stages;
            if (stages.Count == 0) return;
            bool isSameGate = gate == touched;
            gate = touched;
            waiting = null;
            noteLabel.text = "";
            // 先に出しておかないと、行の準備（Awake）が動かない
            Open();
            if (!isSameGate) Build(stages);
            DungeonRowView first = rows.Find(row => row.Stage.Scene == lastScene);
            if (first == null) first = rows[0];
            ShowDetail(first);
            first.Select();
        }

        void Build(IReadOnlyList<DungeonStage> stages)
        {
            menuTitle.text = stages.Count == 1 ? SingleTitle : ManyTitle;
            foreach (Transform child in list) Destroy(child.gameObject);
            rows.Clear();
            foreach (DungeonStage stage in stages)
            {
                if (stage.StartsGroup && rows.Count > 0) AddSpace();
                DungeonRowView row = Instantiate(rowPrefab, list);
                row.Show(stage);
                row.Focused += ShowDetail;
                row.Chosen += Enter;
                rows.Add(row);
            }
        }

        void AddSpace()
        {
            GameObject space = new GameObject("Space", typeof(RectTransform), typeof(LayoutElement));
            space.transform.SetParent(list, false);
            space.GetComponent<LayoutElement>().preferredHeight = groupSpace;
        }

        void ShowDetail(DungeonRowView row)
        {
            DungeonStage stage = row.Stage;
            picture.sprite = stage.Picture;
            picture.enabled = stage.Picture != null;
            titleLabel.text = stage.Title;
            bool hasProgress = GameSaver.Current != null && GameSaver.Current.DungeonSectionOf(stage.Scene) > 0;
            headingLabel.text = hasProgress ? stage.Heading + ProgressNote : stage.Heading;
            summaryLabel.text = stage.Summary;
        }

        /// <summary>ワールドをセーブして、ダンジョンに入る。セーブできなければ知らせて、もう一度選ばれたら入る</summary>
        void Enter(DungeonRowView row)
        {
            if (leaving) return;
            DungeonStage stage = row.Stage;
            // 戻ってきたときに、光の中ではなく、入口の前に立つようにする
            player.StandAt(gate.ReturnPosition, gate.ReturnYaw);
            bool saved = GameSaver.Current == null || GameSaver.Current.Finish();
            if (!saved && waiting != stage)
            {
                waiting = stage;
                noteLabel.text = FailedNote;
                sounds.Play(UiSound.Error);
                return;
            }
            leaving = true;
            lastScene = stage.Scene;
            listGroup.interactable = false;
            sounds.Play(UiSound.Start);
            GameSaver.ContinueQuietly();
            Instantiate(loadingScreenPrefab).Load(stage.Scene);
        }

        // CursorLock が同じフレームの Esc を先に見終わるように、LateUpdate で閉じる
        void LateUpdate()
        {
            if (!IsOpen) return;
            if (CancelPressed && !leaving) Close();
            else KeepPlayerStopped();
        }
    }
}
