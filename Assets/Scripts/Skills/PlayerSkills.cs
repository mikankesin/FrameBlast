using System;
using FrameBlast.Abilities;
using FrameBlast.Bestiary;
using FrameBlast.Equipment;
using FrameBlast.Photography;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Skills
{
    /// <summary>
    /// 技の写真を使う。モンスターが攻撃している瞬間を撮ると技の写真になり、撃つと、そのモンスターの技が 1 回出る。
    /// 図鑑（MonsterLog）をそろえるほど、そのモンスターの技は強くなる。
    /// </summary>
    [RequireComponent(typeof(PhotoAlbum), typeof(PhotoLauncher), typeof(PlayerMovement))]
    [RequireComponent(typeof(MonsterLog))]
    public class PlayerSkills : MonoBehaviour, IPhotoTechnique
    {
        [SerializeField] SkillRecipeBook recipes;
        [Tooltip("手札に持てる、技の写真の数。これより多くは、ふつうの写真になる")]
        [SerializeField, Min(1)] int handLimit = 2;

        PhotoAlbum album;
        PhotoLauncher launcher;
        PlayerMovement movement;
        PlayerStats stats;
        MonsterLog book;
        IPhotoPassive passive;
        SkillEffect effect;

        /// <summary>技を使ったとき</summary>
        public event Action Used;

        public SkillRecipeBook Recipes => recipes;

        void Awake()
        {
            album = GetComponent<PhotoAlbum>();
            launcher = GetComponent<PhotoLauncher>();
            movement = GetComponent<PlayerMovement>();
            stats = GetComponent<PlayerStats>();
            book = GetComponent<MonsterLog>();
            passive = GetComponent<IPhotoPassive>();
        }

        // 能力のモードの写真は、攻撃の瞬間でも、能力の方に使う
        public bool CanCapture(PhotoSubject subject, CameraAbilityData mode)
        {
            return mode == null && subject.IsAttacking && album.TechniqueCount < handLimit && recipes.SkillFrom(subject.Data) != null;
        }

        /// <summary>技の写真 photo を撃ったら出る技</summary>
        public PhotoSkill Read(Photo photo) => recipes.Read(photo, book.Find(photo.Subject.Id));

        public bool TryUse(Photo photo)
        {
            if (effect != null && effect.IsBusy) return false;
            if (movement.IsDodging) return false;

            PhotoSkill skill = Read(photo);
            float damage = skill.Power * (stats != null ? stats.Current.AttackMultiplier(skill.Element) * stats.Current.Multiplier(PlayerStat.TechniquePower) : 1f);
            if (passive != null) damage *= passive.DamageScale(photo);

            movement.Face(launcher.GetAimPoint() - transform.position);
            SkillEffect next = Instantiate(skill.Data.Effect, launcher.MuzzlePosition, transform.rotation);
            // 仲間は、1 組だけにする
            if (effect != null && next.IsLasting) effect.Dismiss();
            effect = next;
            float reaction = stats != null ? stats.Current.Multiplier(PlayerStat.ReactionDamage) : 1f;
            effect.Play(new SkillCast(damage, skill.Element, skill.Potency, reaction, skill.Reach, transform, launcher.Muzzle, launcher.GetAimPoint));
            Used?.Invoke();
            return true;
        }

        /// <summary>技の写真に material を合成して、属性を変える。material はなくなる。変わらなければ false</summary>
        public bool Synthesize(Photo technique, Photo material)
        {
            if (!recipes.CanFuse(technique, material)) return false;
            technique.Fuse(material.BaseElement, material.Quality);
            album.Remove(material);
            album.NotifyEdited(technique);
            return true;
        }
    }
}
