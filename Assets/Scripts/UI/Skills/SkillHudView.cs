using FrameBlast.Skills;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>遊んでいるときの、スキルの表示。スキルが変わったとき・使ったときに作り直す</summary>
    public class SkillHudView : MonoBehaviour
    {
        [SerializeField] PlayerSkills skills;
        [SerializeField] SkillHudSlotView[] slots;

        void Start()
        {
            skills.Changed += Refresh;
            Refresh();
        }

        void OnDestroy()
        {
            if (skills != null) skills.Changed -= Refresh;
        }

        void Refresh()
        {
            for (int i = 0; i < slots.Length; i++) slots[i].Bind(skills.SkillAt(i), skills.ButtonName(i));
        }
    }
}
