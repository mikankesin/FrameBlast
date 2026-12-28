using System.Collections.Generic;
using FrameBlast.Abilities;
using FrameBlast.Photography;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>
    /// 構えている間に出す、写真のモード。「ふつう」と手に入れた能力を横に並べ、選んでいるものを目立たせる。
    /// 選べる能力がない間は出さない。
    /// </summary>
    public class PhotoModeView : MonoBehaviour
    {
        const string NormalTitle = "ふつう";

        [SerializeField] PhotoModes modes;
        [SerializeField] GameObject content;
        [Tooltip("切り替えるボタンの名前")]
        [SerializeField] TMP_Text keyLabel;
        [SerializeField] RectTransform tabContainer;
        [SerializeField] PhotoModeTabView tabPrefab;

        /// <summary>始めの 1 つは「ふつう」。そのあとは modes.Available の順</summary>
        readonly List<PhotoModeTabView> tabs = new List<PhotoModeTabView>();
        CameraAbilityData shown;

        void OnEnable()
        {
            modes.AvailableChanged += Build;
            keyLabel.text = InputLabels.Of(modes.SwitchAction);
            Build();
        }

        void OnDisable()
        {
            modes.AvailableChanged -= Build;
        }

        void Build()
        {
            foreach (PhotoModeTabView tab in tabs) Destroy(tab.gameObject);
            tabs.Clear();
            AddTab(NormalTitle);
            foreach (CameraAbilityData mode in modes.Available) AddTab(mode.ModeName);
            ShowSelected();
        }

        void AddTab(string title)
        {
            PhotoModeTabView tab = Instantiate(tabPrefab, tabContainer);
            tab.SetTitle(title);
            tabs.Add(tab);
        }

        void LateUpdate()
        {
            bool visible = modes.Available.Count > 0;
            if (content.activeSelf != visible) content.SetActive(visible);
            if (shown != modes.Mode) ShowSelected();
        }

        void ShowSelected()
        {
            shown = modes.Mode;
            tabs[0].SetSelected(shown == null);
            for (int i = 0; i < modes.Available.Count; i++) tabs[i + 1].SetSelected(modes.Available[i] == shown);
        }
    }
}
