using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace FrameBlast.EditorTools
{
    /// <summary>
    /// ゲームの数字を、1 つの画面で見比べながら直すウィンドウ（上のメニューの FrameBlast > バランス調整）。
    /// 数字は元のデータとプレハブを直接直すので、ここだけの控えは持たない。
    /// </summary>
    sealed class BalanceWindow : EditorWindow
    {
        const string StylePath = "Assets/Scripts/Editor/Balance/BalanceWindow.uss";
        /// <summary>ほかの場所での変更を調べる間隔（ミリ秒）</summary>
        const long PollInterval = 200;

        [SerializeField] int pageIndex;

        BalanceTracker tracker;
        List<BalancePage> pages;
        readonly List<ToolbarToggle> tabs = new List<ToolbarToggle>();
        ToolbarSearchField search;
        ToolbarButton saveButton;
        ToolbarButton revertButton;
        Label help;
        VisualElement content;

        [MenuItem("FrameBlast/バランス調整", priority = 0)]
        static void Open() => GetWindow<BalanceWindow>().Show();

        void OnEnable()
        {
            titleContent = new GUIContent("バランス調整");
            minSize = new Vector2(560f, 320f);
            tracker = new BalanceTracker();
            tracker.ValuesChanged += BalanceLiveSync.Apply;
            tracker.MarksChanged += UpdateButtons;
            EditorApplication.projectChanged += Rebuild;
        }

        void OnDisable()
        {
            // 閉じる直前の変更も覚えておく
            tracker.Poll();
            tracker.ValuesChanged -= BalanceLiveSync.Apply;
            tracker.MarksChanged -= UpdateButtons;
            tracker.Dispose();
            EditorApplication.projectChanged -= Rebuild;
        }

        void CreateGUI()
        {
            rootVisualElement.styleSheets.Add(AssetDatabase.LoadAssetAtPath<StyleSheet>(StylePath));
            rootVisualElement.Add(CreateToolbar());
            help = new Label();
            help.AddToClassList("balance-help");
            rootVisualElement.Add(help);
            content = new VisualElement();
            content.AddToClassList("balance-content");
            rootVisualElement.Add(content);

            Rebuild();
            rootVisualElement.schedule.Execute(tracker.Poll).Every(PollInterval);
        }

        VisualElement CreateToolbar()
        {
            pages = BalancePages.Create();
            Toolbar toolbar = new Toolbar();
            tabs.Clear();
            for (int i = 0; i < pages.Count; i++)
            {
                int index = i;
                ToolbarToggle tab = new ToolbarToggle { text = pages[i].Title };
                tab.RegisterValueChangedCallback(_ => ShowPage(index));
                tabs.Add(tab);
                toolbar.Add(tab);
            }
            toolbar.Add(new ToolbarSpacer { flex = true });
            search = new ToolbarSearchField { tooltip = "名前で絞りこむ" };
            search.RegisterValueChangedCallback(_ => ApplySearch());
            toolbar.Add(search);
            revertButton = new ToolbarButton(Revert) { text = "保存した値に戻す" };
            toolbar.Add(revertButton);
            saveButton = new ToolbarButton(tracker.Save);
            toolbar.Add(saveButton);
            return toolbar;
        }

        /// <summary>データが増えたり減ったりしたときに、一覧から作り直す</summary>
        void Rebuild()
        {
            if (content == null) return;
            pages = BalancePages.Create();
            foreach (BalancePage page in pages)
            {
                foreach (BalanceRow row in page.Rows)
                    foreach (BalancePart part in row.Parts) tracker.Track(part.Target);
            }
            ShowPage(Mathf.Clamp(pageIndex, 0, pages.Count - 1));
            UpdateButtons();
        }

        void ShowPage(int index)
        {
            pageIndex = index;
            for (int i = 0; i < tabs.Count; i++) tabs[i].SetValueWithoutNotify(i == index);
            BalancePage page = pages[index];
            help.text = page.Help;
            content.Clear();
            if (page.IsTable) content.Add(new BalanceTableView(page, tracker));
            else
            {
                BalanceDetailView detail = new BalanceDetailView(tracker);
                detail.Show(page.Rows);
                content.Add(detail);
            }
            search.SetEnabled(page.IsTable);
            ApplySearch();
        }

        void ApplySearch()
        {
            if (content.childCount > 0 && content[0] is BalanceTableView table) table.Filter(search.value);
        }

        void Revert()
        {
            if (EditorUtility.DisplayDialog("保存した値に戻す", $"変えた数字 {tracker.ChangeCount} か所を、保存したときの値に戻します。", "戻す", "やめる")) tracker.Revert();
        }

        void UpdateButtons()
        {
            if (saveButton == null) return;
            int count = tracker.ChangeCount;
            saveButton.text = count > 0 ? $"保存（{count} か所）" : "保存";
            saveButton.SetEnabled(count > 0);
            revertButton.SetEnabled(count > 0);
        }
    }
}
