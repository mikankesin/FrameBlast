using System.Collections.Generic;
using FrameBlast.Items;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace FrameBlast.EditorTools
{
    /// <summary>行の数字を全部、説明を付けて縦に並べる。表に出していない細かいものも、ここで直せる</summary>
    sealed class BalanceDetailView : ScrollView
    {
        readonly BalanceTracker tracker;

        public BalanceDetailView(BalanceTracker tracker)
        {
            this.tracker = tracker;
            AddToClassList("balance-detail");
        }

        /// <summary>rows の数字を見せる。1 行も渡さなければ hint を出す</summary>
        public void Show(IEnumerable<BalanceRow> rows, string hint = "")
        {
            Clear();
            scrollOffset = Vector2.zero;
            foreach (BalanceRow row in rows)
            {
                Add(CreateTitle(row));
                foreach (BalancePart part in row.Parts) AddPart(part);
            }
            if (childCount == 0) Add(new Label(hint));
        }

        static VisualElement CreateTitle(BalanceRow row)
        {
            VisualElement title = new VisualElement();
            title.AddToClassList("balance-detail-title");
            title.Add(new Label(row.Name));
            title.Add(new Button(() => Select(row)) { text = "データを選ぶ", tooltip = "インスペクターで開いて、プロジェクトの中の場所も示す" });
            return title;
        }

        public static void Select(BalanceRow row)
        {
            Selection.activeObject = row.Asset;
            EditorGUIUtility.PingObject(row.Asset);
        }

        void AddPart(BalancePart part)
        {
            Foldout group = new Foldout { text = part.Title, value = true };
            group.AddToClassList("balance-part");
            SerializedProperty property = part.Serialized.GetIterator();
            bool enter = true;
            while (property.NextVisible(enter))
            {
                enter = property.propertyType == SerializedPropertyType.Generic;
                if (!part.Shows(property.propertyPath)) continue;
                if (BalanceValue.CanEdit(property)) AddField(group, part, property);
                else if (IsListedAsset(property)) AddLine(group, part.NumberOf(property.propertyPath) + BalanceValue.Label(property), new Label(NameOf(property.objectReferenceValue)));
            }
            if (group.childCount > 0) Add(group);
        }

        /// <summary>並びの中で、数字と組になっているもの（必要な素材など）か。数だけでは何の数か分からないので、見るだけで出す</summary>
        static bool IsListedAsset(SerializedProperty property)
        {
            return property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue != null
                && property.propertyPath.Contains("].");
        }

        static string NameOf(Object asset) => asset is ItemData item ? item.DisplayName : asset.name;

        void AddField(VisualElement group, BalancePart part, SerializedProperty property)
        {
            string header = BalanceValue.Header(property);
            if (header != null && !property.propertyPath.Contains("["))
            {
                Label label = new Label(header);
                label.AddToClassList("balance-header");
                group.Add(label);
            }
            VisualElement line = AddLine(group, part.NumberOf(property.propertyPath) + BalanceValue.Label(property), new BalanceField(property, tracker));
            line.tooltip = $"{BalanceValue.Tooltip(property)}\n（{property.propertyPath}）".TrimStart();
        }

        static VisualElement AddLine(VisualElement group, string name, VisualElement content)
        {
            VisualElement line = new VisualElement();
            line.AddToClassList("balance-line");
            Label label = new Label(name);
            label.AddToClassList("balance-line-label");
            line.Add(label);
            line.Add(content);
            group.Add(line);
            return line;
        }
    }
}
