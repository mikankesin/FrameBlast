using System.Linq;
using FrameBlast.Abilities;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.UI
{
    /// <summary>遊び方メモの「モード」。切り替え方と、手に入れた能力の説明を出す。まだの能力は伏せておく</summary>
    public class ModeNotePage : MonoBehaviour
    {
        [SerializeField] PlayerAbilities abilities;
        [Tooltip("並べる能力と、それを出す行")]
        [SerializeField] CameraAbilityData[] shown = new CameraAbilityData[0];
        [SerializeField] ModeNoteRow[] rows = new ModeNoteRow[0];
        [SerializeField] TMP_Text switchLabel;
        [SerializeField] InputActionReference aimAction;
        [SerializeField] InputActionReference switchAction;

        void OnEnable()
        {
            switchLabel.text = $"{InputLabels.InText(aimAction.action)}で構えている間に、{InputLabels.InText(switchAction.action)}で切り替える";
            for (int i = 0; i < rows.Length; i++) rows[i].Show(shown[i], abilities.Owned.Contains(shown[i]));
        }
    }
}
