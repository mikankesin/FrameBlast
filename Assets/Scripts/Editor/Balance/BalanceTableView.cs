using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace FrameBlast.EditorTools
{
    /// <summary>タブの中身。上に表、下に選んだ行の細かい数字を出す</summary>
    sealed class BalanceTableView : TwoPaneSplitView
    {
        const float NameWidth = 190f;
        const float RowHeight = 24f;
        const float DetailHeight = 260f;
        const string Hint = "行を選ぶと、表に出していない細かい数字も、ここで直せます。";

        readonly BalancePage page;
        readonly BalanceTracker tracker;
        readonly MultiColumnListView table;
        readonly BalanceDetailView detail;
        List<BalanceRow> shown;

        public BalanceTableView(BalancePage page, BalanceTracker tracker) : base(1, DetailHeight, TwoPaneSplitViewOrientation.Vertical)
        {
            this.page = page;
            this.tracker = tracker;
            viewDataKey = "balance-split";
            shown = page.Rows;

            table = new MultiColumnListView(CreateColumns())
            {
                itemsSource = shown,
                fixedItemHeight = RowHeight,
                selectionType = SelectionType.Single,
                showAlternatingRowBackgrounds = AlternatingRowBackground.All,
                horizontalScrollingEnabled = true,
            };
            table.AddToClassList("balance-table");
            detail = new BalanceDetailView(tracker);
            table.selectedIndicesChanged += _ => ShowDetail();
            table.itemsChosen += _ => BalanceDetailView.Select(shown[table.selectedIndex]);
            Add(table);
            Add(detail);
            ShowDetail();
        }

        /// <summary>名前に text を含む行だけを出す</summary>
        public void Filter(string text)
        {
            shown = string.IsNullOrWhiteSpace(text) ? page.Rows : page.Rows.Where(row => row.Name.Contains(text.Trim())).ToList();
            table.ClearSelection();
            table.itemsSource = shown;
            table.RefreshItems();
        }

        void ShowDetail()
        {
            int index = table.selectedIndex;
            detail.Show(index >= 0 && index < shown.Count ? new[] { shown[index] } : new BalanceRow[0], Hint);
        }

        Columns CreateColumns()
        {
            Columns columns = new Columns { stretchMode = Columns.StretchMode.Grow };
            columns.Add(new Column
            {
                name = "name",
                title = "名前",
                width = NameWidth,
                minWidth = 80f,
                stretchable = false,
                makeCell = () => CreateLabel("balance-name"),
                bindCell = (cell, index) => ((Label)cell).text = shown[index].Name,
            });
            for (int i = 0; i < page.Columns.Count; i++) columns.Add(CreateColumn(page.Columns[i], "column" + i));
            return columns;
        }

        Column CreateColumn(BalanceColumn source, string name)
        {
            Column column = new Column { name = name, title = source.Title, width = source.Width, minWidth = 40f, stretchable = false };
            // 見出しに、コードに書いてある説明を付ける
            column.makeHeader = () => CreateLabel("balance-column-title");
            column.bindHeader = header =>
            {
                ((Label)header).text = source.Title;
                header.tooltip = HeaderHelp(source);
            };
            if (source.Text != null)
            {
                column.makeCell = () => new BalanceTextCell(tracker);
                column.bindCell = (cell, index) =>
                {
                    BalanceRow row = shown[index];
                    ((BalanceTextCell)cell).Show(() => source.Text(row));
                };
                return column;
            }

            column.makeCell = () => new VisualElement();
            column.bindCell = (cell, index) =>
            {
                cell.Clear();
                SerializedProperty property = source.Find(shown[index]);
                if (property == null) cell.Add(CreateLabel("balance-none", "−"));
                else cell.Add(new BalanceField(property, tracker));
            };
            column.unbindCell = (cell, _) =>
            {
                cell.Unbind();
                cell.Clear();
            };
            return column;
        }

        string HeaderHelp(BalanceColumn source)
        {
            if (source.Find == null) return "";
            SerializedProperty sample = page.Rows.Select(source.Find).FirstOrDefault(property => property != null);
            return sample != null ? BalanceValue.Tooltip(sample) : "";
        }

        static Label CreateLabel(string className, string text = "")
        {
            Label label = new Label(text);
            label.AddToClassList(className);
            return label;
        }
    }
}
