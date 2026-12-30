using System.Collections.Generic;
using FrameBlast.Abilities;
using FrameBlast.Decorations;
using FrameBlast.Items;
using FrameBlast.Photography;
using FrameBlast.Skills;
using UnityEngine;

namespace FrameBlast.Saving
{
    /// <summary>
    /// セーブの id から、アイテム・被写体・スキル・能力のデータを探すための一覧。
    /// 中身は、Assets/Data のデータを足したり消したりすると自動でそろう（GameDataCatalogUpdater）。
    /// </summary>
    [CreateAssetMenu(fileName = "GameDataCatalog", menuName = "FrameBlast/データの一覧（セーブ用）")]
    public class GameDataCatalog : ScriptableObject
    {
        [SerializeField] List<ItemData> items = new List<ItemData>();
        [SerializeField] List<SubjectData> subjects = new List<SubjectData>();
        [SerializeField] List<SkillData> skills = new List<SkillData>();
        [SerializeField] List<CameraAbilityData> abilities = new List<CameraAbilityData>();

        [Tooltip("写真のデコに使うものの一覧")]
        [SerializeField] DecoSet decorations;

        public DecoSet Decorations => decorations;

        /// <summary>id のアイテム。種類が違う・見つからないときは null</summary>
        public T FindItem<T>(string id) where T : ItemData => Check(items.Find(i => i != null && i.Id == id) as T, id);
        public SubjectData FindSubject(string id) => Check(subjects.Find(s => s != null && s.Id == id), id);
        public SkillData FindSkill(string id) => Check(skills.Find(s => s != null && s.Id == id), id);
        public CameraAbilityData FindAbility(string id) => Check(abilities.Find(a => a != null && a.Id == id), id);

        static T Check<T>(T found, string id) where T : ScriptableObject
        {
            if (found == null) Debug.LogWarning($"[Save] セーブにある「{id}」のデータ（{typeof(T).Name}）が見つからないので、飛ばします");
            return found;
        }
    }
}
