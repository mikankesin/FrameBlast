using System.Collections.Generic;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>スキルの技の形 1 種類。どの写真から作れるかと、強さ・待ち時間・出す技を決める</summary>
    [CreateAssetMenu(fileName = "Skill", menuName = "FrameBlast/スキルデータ")]
    public class SkillData : ScriptableObject
    {
        [Tooltip("識別用の名前。セーブに残るので、一度決めたら変えない")]
        [SerializeField] string id;
        [Tooltip("技の名前。属性があれば、前に「炎の」などが付く")]
        [SerializeField] string displayName;
        [Tooltip("合成画面に出す説明")]
        [SerializeField, TextArea] string description;
        [Tooltip("1 枚目に使うと、この技になる被写体（モンスターと、その攻撃）")]
        [SerializeField] List<SubjectData> sources = new List<SubjectData>();

        [Header("強さ")]
        [Tooltip("2 枚の写真の威力の合計にかける倍率")]
        [SerializeField, Min(0f)] float powerScale = 1.2f;
        [Tooltip("使ってから、次に使えるようになるまでの時間（秒）")]
        [SerializeField, Min(0f)] float cooldown = 15f;

        [Tooltip("使ったときに出すもの")]
        [SerializeField] SkillEffect effect;

        public string Id => id;
        public string DisplayName => displayName;
        public string Description => description;
        public float PowerScale => powerScale;
        public float Cooldown => cooldown;
        public SkillEffect Effect => effect;

        public bool ComesFrom(SubjectData subject) => sources.Contains(subject);
    }
}
