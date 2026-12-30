using FrameBlast.Equipment;
using UnityEngine;

namespace FrameBlast.CameraSkills
{
    /// <summary>
    /// 付けている間ずっと働く、カメラスキルの部品。
    /// ほかの部品と同じように作業台で作って強化し、「カメラスキル」の場所に 1 つだけ付ける。
    /// </summary>
    [CreateAssetMenu(fileName = "CameraSkillPart", menuName = "FrameBlast/カメラスキルの部品")]
    public class CameraSkillPartData : CameraPartData
    {
        [Header("カメラスキル")]
        [Tooltip("付けている間、プレイヤーに付いて働くもの")]
        [SerializeField] CameraSkill skill;
        [Tooltip("Lv で変わる強さの呼び名。例：ひるむ時間")]
        [SerializeField] string strengthLabel;
        [Tooltip("強さの書き方。例：{0:0.0}秒、{0:0%}")]
        [SerializeField] string strengthFormat = "{0:0%}";
        [Tooltip("Lv1 からの強さ")]
        [SerializeField] float[] strengths = { 1f };

        public CameraSkill Skill => skill;
        public string StrengthLabel => strengthLabel;

        /// <summary>level のときの強さ</summary>
        public float StrengthAt(int level) => strengths[Mathf.Clamp(level - 1, 0, strengths.Length - 1)];

        /// <summary>level のときの強さを、画面に出す文字にする</summary>
        public string StrengthText(int level) => string.Format(strengthFormat, StrengthAt(level));
    }
}
