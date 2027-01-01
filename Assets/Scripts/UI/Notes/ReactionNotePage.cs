using System.Collections.Generic;
using FrameBlast.Combat;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// 遊び方メモの「属性」。属性どうしの反応を、表にして出す。中身は、実際に使っている決まり（ElementRules）から作る。
    /// 選ぶと、下に何が起きるかが出る。属性を使えるようになるまでは、伏せておく。
    /// </summary>
    public class ReactionNotePage : MonoBehaviour
    {
        [SerializeField] ElementRules rules;
        [Tooltip("表の、縦と横に並べる属性")]
        [SerializeField] Element[] elements = { Element.Fire, Element.Water, Element.Thunder, Element.Ice, Element.Leaf, Element.Gravity, Element.Light, Element.Shadow };
        [Tooltip("属性を使えるときに出すもの")]
        [SerializeField] GameObject content;
        [Tooltip("属性をまだ使えないときに出すもの")]
        [SerializeField] GameObject lockedNote;

        [Header("表")]
        [SerializeField] GridLayoutGroup table;
        [SerializeField] ReactionNoteHeader headerPrefab;
        [SerializeField] ReactionNoteCell cellPrefab;
        [Tooltip("3 色をまとめて撃つ技を並べるところ")]
        [SerializeField] RectTransform blendList;

        [Header("選んでいる反応")]
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text pairLabel;
        [SerializeField] TMP_Text effectLabel;

        ReactionNoteCell first;

        void OnEnable()
        {
            bool known = rules.AllowsReactions;
            content.SetActive(known);
            lockedNote.SetActive(!known);
            if (!known) return;
            if (first == null) Build();
            first.Select();
        }

        /// <summary>左上の角から、右下へ階段の形に並べる。同じ組み合わせは 1 度だけ出す</summary>
        void Build()
        {
            int size = elements.Length - 1;
            table.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            table.constraintCount = size + 1;
            Header(Element.None);
            for (int column = 0; column < size; column++) Header(elements[elements.Length - 1 - column]);
            for (int row = 0; row < size; row++)
            {
                Header(elements[row]);
                for (int column = 0; column < size; column++)
                {
                    int other = elements.Length - 1 - column;
                    AddCell(table.transform, other > row ? rules.Find(elements[row], elements[other]) : null);
                }
            }
            foreach (ElementReaction blend in new List<ElementReaction> { rules.WhiteBurst, rules.Blackout }) if (blend != null) AddCell(blendList, blend);
        }

        void Header(Element element) => Instantiate(headerPrefab, table.transform).Show(element);

        void AddCell(Transform parent, ElementReaction reaction)
        {
            ReactionNoteCell cell = Instantiate(cellPrefab, parent);
            cell.Show(reaction);
            if (reaction == null) return;
            cell.Focused += Describe;
            if (first == null) first = cell;
        }

        void Describe(ElementReaction reaction)
        {
            nameLabel.text = reaction.DisplayName;
            pairLabel.text = ReactionText.Pair(reaction);
            effectLabel.text = ReactionText.Effect(reaction);
        }
    }
}
