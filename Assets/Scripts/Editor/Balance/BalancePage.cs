using System;
using System.Collections.Generic;

namespace FrameBlast.EditorTools
{
    /// <summary>タブ 1 つ分。列があれば表で、なければ全部の項目を並べて見せる</summary>
    sealed class BalancePage
    {
        readonly Func<List<BalanceRow>> build;
        List<BalanceRow> rows;

        public string Title { get; }
        public string Help { get; }
        public IReadOnlyList<BalanceColumn> Columns { get; }
        public bool IsTable => Columns.Count > 0;
        public List<BalanceRow> Rows => rows ??= build();

        public BalancePage(string title, string help, Func<List<BalanceRow>> build, params BalanceColumn[] columns)
        {
            Title = title;
            Help = help;
            this.build = build;
            Columns = columns;
        }
    }
}
