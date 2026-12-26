using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace FrameBlast.EditorTools
{
    /// <summary>調整できる値（数字・オンオフ・種類）の読み書きと、コードに書いてある説明・範囲の取り出し</summary>
    static class BalanceValue
    {
        /// <summary>object の中の、調整できる値を順に返す。返したものは次に進むと変わるので、とっておくなら Copy する</summary>
        public static IEnumerable<SerializedProperty> All(SerializedObject serialized)
        {
            SerializedProperty property = serialized.GetIterator();
            bool enter = true;
            while (property.NextVisible(enter))
            {
                enter = property.propertyType == SerializedPropertyType.Generic;
                if (CanEdit(property)) yield return property;
            }
        }

        public static bool CanEdit(SerializedProperty property)
        {
            switch (property.propertyType)
            {
                case SerializedPropertyType.Float:
                case SerializedPropertyType.Integer:
                case SerializedPropertyType.Boolean:
                case SerializedPropertyType.Enum:
                case SerializedPropertyType.Vector2:
                case SerializedPropertyType.Vector2Int:
                case SerializedPropertyType.Vector3:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>値を文字にする。Write で元に戻せる</summary>
        public static string Read(SerializedProperty property)
        {
            switch (property.propertyType)
            {
                case SerializedPropertyType.Float: return Text(property.floatValue);
                case SerializedPropertyType.Integer:
                case SerializedPropertyType.Enum: return property.intValue.ToString(CultureInfo.InvariantCulture);
                case SerializedPropertyType.Boolean: return property.boolValue ? "1" : "0";
                case SerializedPropertyType.Vector2: return Text(property.vector2Value.x, property.vector2Value.y);
                case SerializedPropertyType.Vector2Int: return Text(property.vector2IntValue.x, property.vector2IntValue.y);
                case SerializedPropertyType.Vector3: return Text(property.vector3Value.x, property.vector3Value.y, property.vector3Value.z);
                default: return "";
            }
        }

        public static void Write(SerializedProperty property, string text)
        {
            float[] n = text.Split(' ').Select(part => float.Parse(part, CultureInfo.InvariantCulture)).ToArray();
            switch (property.propertyType)
            {
                case SerializedPropertyType.Float: property.floatValue = n[0]; break;
                case SerializedPropertyType.Integer:
                case SerializedPropertyType.Enum: property.intValue = int.Parse(text, CultureInfo.InvariantCulture); break;
                case SerializedPropertyType.Boolean: property.boolValue = n[0] != 0f; break;
                case SerializedPropertyType.Vector2: property.vector2Value = new Vector2(n[0], n[1]); break;
                case SerializedPropertyType.Vector2Int: property.vector2IntValue = new Vector2Int((int)n[0], (int)n[1]); break;
                case SerializedPropertyType.Vector3: property.vector3Value = new Vector3(n[0], n[1], n[2]); break;
            }
        }

        /// <summary>画面に出すときの書き方</summary>
        public static string Display(SerializedProperty property, string text)
        {
            switch (property.propertyType)
            {
                case SerializedPropertyType.Boolean: return text == "1" ? "オン" : "オフ";
                case SerializedPropertyType.Enum:
                    return EnumNames(property).TryGetValue(int.Parse(text, CultureInfo.InvariantCulture), out string name) ? name : text;
                default: return text.Replace(" ", " 〜 ");
            }
        }

        /// <summary>選べる種類の、値と名前。名前は [InspectorName] を使う</summary>
        public static Dictionary<int, string> EnumNames(SerializedProperty property)
        {
            Dictionary<int, string> names = new Dictionary<int, string>();
            Type type = FieldOf(property)?.FieldType;
            if (type != null && type.IsArray) type = type.GetElementType();
            if (type == null || !type.IsEnum) return names;
            foreach (FieldInfo field in type.GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                names[Convert.ToInt32(field.GetValue(null))] = NameOf(field);
            }
            return names;
        }

        public static string NameOf(Enum value) => NameOf(value.GetType().GetField(value.ToString()));

        static string NameOf(FieldInfo field) => field.GetCustomAttribute<InspectorNameAttribute>()?.displayName ?? field.Name;

        static string Text(params float[] values) => string.Join(" ", values.Select(v => v.ToString("R", CultureInfo.InvariantCulture)));

        // ---- コードに書いてある説明と範囲 ----

        /// <summary>[Min] や [Range] の範囲に収める。変えたら true</summary>
        public static bool Clamp(SerializedProperty property)
        {
            bool isFloat = property.propertyType == SerializedPropertyType.Float;
            if (!isFloat && property.propertyType != SerializedPropertyType.Integer) return false;
            FieldInfo field = FieldOf(property);
            if (field == null) return false;

            float value = isFloat ? property.floatValue : property.intValue;
            float clamped = value;
            RangeAttribute range = field.GetCustomAttribute<RangeAttribute>();
            MinAttribute min = field.GetCustomAttribute<MinAttribute>();
            if (range != null) clamped = Mathf.Clamp(value, range.min, range.max);
            else if (min != null) clamped = Mathf.Max(value, min.min);
            if (clamped == value) return false;

            if (isFloat) property.floatValue = clamped;
            else property.intValue = Mathf.RoundToInt(clamped);
            return true;
        }

        public static string Tooltip(SerializedProperty property) => FieldOf(property)?.GetCustomAttribute<TooltipAttribute>()?.tooltip ?? "";

        public static string Header(SerializedProperty property) => FieldOf(property)?.GetCustomAttribute<HeaderAttribute>()?.header;

        /// <summary>項目の名前。説明の最初の文を使い、なければ変数の名前にする</summary>
        public static string Label(SerializedProperty property)
        {
            string tooltip = Tooltip(property);
            if (tooltip.Length == 0) return property.displayName;
            int end = tooltip.IndexOf('。');
            return end < 0 ? tooltip : tooltip.Substring(0, end);
        }

        /// <summary>property のもとになっている変数。たどれなければ null</summary>
        public static FieldInfo FieldOf(SerializedProperty property)
        {
            Type type = property.serializedObject.targetObject.GetType();
            FieldInfo field = null;
            foreach (string part in property.propertyPath.Replace(".Array.data[", "[").Split('.'))
            {
                int bracket = part.IndexOf('[');
                field = FindField(type, bracket < 0 ? part : part.Substring(0, bracket));
                if (field == null) return null;
                type = field.FieldType;
                if (bracket >= 0) type = type.IsArray ? type.GetElementType() : type.GetGenericArguments()[0];
            }
            return field;
        }

        static FieldInfo FindField(Type type, string name)
        {
            const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            for (; type != null; type = type.BaseType)
            {
                FieldInfo field = type.GetField(name, Flags);
                if (field != null) return field;
            }
            return null;
        }
    }
}
