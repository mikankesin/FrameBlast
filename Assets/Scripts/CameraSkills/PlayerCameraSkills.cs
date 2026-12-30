using System.Collections.Generic;
using FrameBlast.Equipment;
using FrameBlast.Photography;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.CameraSkills
{
    /// <summary>
    /// 付けているカメラスキルを働かせる。「カメラスキル」の場所の部品が変わるたびに、そのスキルを出し直す。
    /// PhotoCamera・PhotoLauncher と同じ GameObject に付ける。
    /// </summary>
    [RequireComponent(typeof(PlayerEquipment), typeof(PhotoLauncher), typeof(PlayerMovement))]
    public class PlayerCameraSkills : MonoBehaviour, IPhotoPassive
    {
        PlayerEquipment equipment;
        CameraSkill skill;
        bool hasStarted;
        CameraSkillPartData part;
        int level;

        public PhotoLauncher Launcher { get; private set; }
        public PlayerMovement Movement { get; private set; }
        public PlayerAim Aim { get; private set; }

        /// <summary>今付けているカメラスキル。なければ null</summary>
        public CameraSkill Current => skill;

        void Awake()
        {
            equipment = GetComponent<PlayerEquipment>();
            Launcher = GetComponent<PhotoLauncher>();
            Movement = GetComponent<PlayerMovement>();
            Aim = GetComponent<PlayerAim>();
        }

        void OnEnable()
        {
            equipment.Changed += Refresh;
            if (hasStarted) Refresh();
        }

        void Start()
        {
            // 装備の準備（Awake）が終わってから読む
            hasStarted = true;
            Refresh();
        }

        void OnDisable()
        {
            equipment.Changed -= Refresh;
            Remove();
        }

        void Refresh()
        {
            OwnedPart owned = equipment.PartAt(CameraPartSlot.Skill);
            CameraSkillPartData next = owned?.Data as CameraSkillPartData;
            int nextLevel = owned?.Level ?? 0;
            if (next == part && nextLevel == level) return;

            Remove();
            part = next;
            level = nextLevel;
            if (part == null || part.Skill == null) return;
            skill = Instantiate(part.Skill, transform.position, transform.rotation);
            skill.Equip(this, part.StrengthAt(level));
        }

        void Remove()
        {
            if (skill != null) Destroy(skill.gameObject);
            skill = null;
            part = null;
            level = 0;
        }

        public float QualityScale => skill != null ? skill.QualityScale : 1f;
        public float ShutterScale => skill != null ? skill.ShutterScale : 1f;
        public string FinderNote(PhotoPreview preview) => skill != null ? skill.FinderNote(preview) : null;
        public float DamageScale(Photo photo) => skill != null ? skill.DamageScale(photo) : 1f;

        public void OnTaken(Photo photo, PhotoSubject subject, IReadOnlyList<PhotoSubject> exposed)
        {
            if (skill != null) skill.OnTaken(photo, subject, exposed);
        }

        public void OnLaunched(PhotoShot shot)
        {
            if (skill != null) skill.OnLaunched(shot);
        }
    }
}
