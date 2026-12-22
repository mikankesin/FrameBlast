using System.Collections.Generic;
using FrameBlast.Items;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>近づいて拾えるアイテムの名前と、拾うボタンを出す。いちばん近いものが上</summary>
    public class ItemPromptView : MonoBehaviour
    {
        [SerializeField] ItemCollector collector;
        [Tooltip("上から順に使う行。これより多く落ちているときは、近いものだけ出す")]
        [SerializeField] ItemPromptRowView[] rows;
        [Tooltip("拾うボタンの表示。拾えるものがあるときだけ出す")]
        [SerializeField] GameObject key;
        [SerializeField] TMP_Text keyLabel;

        void Start()
        {
            keyLabel.text = collector.ButtonName;
        }

        void LateUpdate()
        {
            IReadOnlyList<ItemPickup> nearby = collector.Nearby;
            SetActive(key, nearby.Count > 0);
            for (int i = 0; i < rows.Length; i++)
            {
                bool used = i < nearby.Count;
                SetActive(rows[i].gameObject, used);
                if (used) rows[i].Show(nearby[i], i == 0);
            }
        }

        static void SetActive(GameObject target, bool active)
        {
            if (target.activeSelf != active) target.SetActive(active);
        }
    }
}
