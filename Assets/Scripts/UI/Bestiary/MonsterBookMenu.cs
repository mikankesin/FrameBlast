using System.Collections;
using System.Collections.Generic;
using FrameBlast.Bestiary;
using FrameBlast.Skills;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.UI
{
    /// <summary>
    /// モンスター図鑑。左の一覧から選ぶと、右に条件と、撮った写真が出る。
    /// 条件がそろったモンスターに決めると、そのスキルを使うようになる。
    /// </summary>
    public class MonsterBookMenu : GameMenu
    {
        const string UnknownTitle = "？？？";
        const string UnknownDescription = "まだ撮ったことのないモンスター。写真に撮ると、条件が分かる。";

        [Header("入力")]
        [Tooltip("InputSystem_Actions の UI/Book（開く・閉じる）")]
        [SerializeField] InputActionReference bookAction;

        [Header("プレイヤー")]
        [SerializeField] MonsterLog log;
        [SerializeField] PlayerSkills skills;

        [Header("一覧")]
        [SerializeField] RectTransform list;
        [SerializeField] MonsterRowView rowPrefab;
        [SerializeField] TMP_Text countLabel;

        [Header("選んでいるモンスター")]
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TMP_Text descriptionLabel;
        [Tooltip("条件の札。モンスターの条件の数だけ使う")]
        [SerializeField] BookGoalView[] goals = new BookGoalView[0];

        [Header("スキル")]
        [Tooltip("覚えていれば中身を、まだなら「条件をそろえると」を出す")]
        [SerializeField] SkillSlotView skill;
        [Tooltip("今使っているか、決めると何が起きるか")]
        [SerializeField] TMP_Text actionLabel;

        readonly List<MonsterRowView> rows = new List<MonsterRowView>();

        protected override void OnEnable()
        {
            base.OnEnable();
            bookAction.action.Enable();
        }

        void LateUpdate()
        {
            bool pressed = bookAction.action.WasPressedThisFrame();
            if (!IsOpen)
            {
                if (pressed) TryOpen();
                return;
            }
            if (pressed || CancelPressed)
            {
                Close();
                return;
            }
            KeepPlayerStopped();
        }

        /// <summary>ほかのメニューを閉じたあとに開く（ポーズから）</summary>
        public void OpenAfterClose() => StartCoroutine(OpenNextFrame());

        IEnumerator OpenNextFrame()
        {
            yield return null;
            TryOpen();
        }

        void TryOpen()
        {
            if (!CanOpen) return;
            // 先に出しておかないと、行の準備（Awake）が動かない
            Open();
            if (rows.Count == 0) Build();
            RefreshRows();
            MonsterRowView first = rows.Find(row => row.Record == log.Equipped) ?? rows.Find(row => row.Record.IsKnown) ?? rows[0];
            ShowDetail(first);
            first.Select();
            log.NotifyOpened();
        }

        void Build()
        {
            foreach (MonsterRecord record in log.Records)
            {
                MonsterRowView row = Instantiate(rowPrefab, list);
                row.Show(record, false);
                row.Focused += ShowDetail;
                row.Chosen += Choose;
                rows.Add(row);
            }
        }

        void RefreshRows()
        {
            int learned = 0;
            foreach (MonsterRowView row in rows)
            {
                row.Show(row.Record, row.Record == log.Equipped);
                if (row.Record.Skill != null) learned++;
            }
            countLabel.text = $"覚えたスキル　{learned} / {rows.Count}";
        }

        void ShowDetail(MonsterRowView row)
        {
            MonsterRecord record = row.Record;
            titleLabel.text = record.IsKnown ? record.Page.Monster.DisplayName : UnknownTitle;
            descriptionLabel.text = record.IsKnown ? record.Page.Description : UnknownDescription;
            for (int i = 0; i < goals.Length; i++)
            {
                bool used = i < record.Page.Goals.Count;
                goals[i].gameObject.SetActive(used);
                if (used) goals[i].Show(record, i);
            }
            skill.Bind(record.Skill, record.Skill != null ? skills.CooldownOf(record.Skill) : 0f, skills.ButtonName);
            actionLabel.text = record.Skill == null ? "" : record == log.Equipped ? "このスキルを使っています" : "選ぶと、このスキルに替えます";
        }

        void Choose(MonsterRowView row)
        {
            if (row.Record == log.Equipped) return;
            if (!log.Equip(row.Record))
            {
                sounds.Play(UiSound.Error);
                return;
            }
            sounds.Play(UiSound.Equip);
            RefreshRows();
            ShowDetail(row);
        }
    }
}
