using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace FrameBlast.EditorTools
{
    /// <summary>
    /// 値 1 つを直す欄。範囲を外れた数字は収め、保存したときの値から変わっていれば色を付ける。
    /// </summary>
    sealed class BalanceField : VisualElement
    {
        const string ChangedClass = "balance-field--changed";

        readonly BalanceTracker tracker;
        readonly SerializedProperty property;
        readonly string help;

        public BalanceField(SerializedProperty property, BalanceTracker tracker)
        {
            this.tracker = tracker;
            this.property = property.Copy();
            help = BalanceValue.Tooltip(this.property);
            AddToClassList("balance-field");
            AddInputs();
            this.TrackPropertyValue(this.property, OnValueChanged);
            RegisterCallback<AttachToPanelEvent>(_ =>
            {
                tracker.MarksChanged += UpdateMark;
                UpdateMark();
            });
            RegisterCallback<DetachFromPanelEvent>(_ => tracker.MarksChanged -= UpdateMark);
        }

        void AddInputs()
        {
            switch (property.propertyType)
            {
                // 打っている途中の数字が入らないように、確定してから入れる
                case SerializedPropertyType.Float: Bind(new FloatField { isDelayed = true }, property); break;
                case SerializedPropertyType.Integer: Bind(new IntegerField { isDelayed = true }, property); break;
                case SerializedPropertyType.Boolean: Bind(new Toggle(), property); break;
                case SerializedPropertyType.Vector2:
                    Bind(new FloatField { isDelayed = true }, property.FindPropertyRelative("x"));
                    Add(new Label("〜"));
                    Bind(new FloatField { isDelayed = true }, property.FindPropertyRelative("y"));
                    break;
                case SerializedPropertyType.Vector2Int:
                    Bind(new IntegerField { isDelayed = true }, property.FindPropertyRelative("x"));
                    Add(new Label("〜"));
                    Bind(new IntegerField { isDelayed = true }, property.FindPropertyRelative("y"));
                    break;
                case SerializedPropertyType.Vector3:
                    AddToClassList("balance-field--wide");
                    Bind(new Vector3Field(), property);
                    break;
                case SerializedPropertyType.Enum: AddChoices(); break;
            }
        }

        /// <summary>種類は、日本語の名前から選ぶ</summary>
        void AddChoices()
        {
            Dictionary<int, string> names = BalanceValue.EnumNames(property);
            PopupField<int> popup = new PopupField<int>(names.Keys.ToList(), 0, NameOf, NameOf);
            popup.AddToClassList("balance-input");
            popup.SetValueWithoutNotify(property.intValue);
            popup.RegisterValueChangedCallback(change =>
            {
                property.intValue = change.newValue;
                property.serializedObject.ApplyModifiedProperties();
            });
            this.TrackPropertyValue(property, changed => popup.SetValueWithoutNotify(changed.intValue));
            Add(popup);

            string NameOf(int value) => names.TryGetValue(value, out string name) ? name : value.ToString();
        }

        void Bind<T>(T input, SerializedProperty target) where T : VisualElement, IBindable
        {
            input.AddToClassList("balance-input");
            input.BindProperty(target);
            Add(input);
        }

        void OnValueChanged(SerializedProperty changed)
        {
            if (BalanceValue.Clamp(changed)) changed.serializedObject.ApplyModifiedProperties();
            tracker.Poll();
        }

        void UpdateMark()
        {
            string saved = tracker.SavedValue(property);
            EnableInClassList(ChangedClass, saved != null);
            string note = saved != null ? $"保存したときの値：{BalanceValue.Display(property, saved)}" : "";
            tooltip = help.Length > 0 && note.Length > 0 ? help + "\n" + note : help + note;
        }
    }
}
