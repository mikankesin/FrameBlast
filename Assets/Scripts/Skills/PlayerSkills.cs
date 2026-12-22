using System;
using FrameBlast.Equipment;
using FrameBlast.Photography;
using FrameBlast.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Skills
{
    /// <summary>
    /// 写真を合成したスキルを持ち、使う。
    /// 合成すると、材料の写真 2 枚は手札からなくなる。スキルは回数を使い切るとなくなる。
    /// </summary>
    [RequireComponent(typeof(PhotoAlbum), typeof(PhotoLauncher), typeof(PlayerMovement))]
    public class PlayerSkills : MonoBehaviour
    {
        [Header("入力")]
        [Tooltip("InputSystem_Actions の Player/Skill1・Skill2（枠の順）")]
        [SerializeField] InputActionReference[] skillActions = new InputActionReference[0];

        [Header("合成")]
        [SerializeField] SkillRecipeBook recipes;

        [Header("使う")]
        [Tooltip("次のスキルを使えるまでの時間（秒）")]
        [SerializeField, Min(0f)] float useInterval = 0.5f;

        PhotoAlbum album;
        PhotoLauncher launcher;
        PlayerMovement movement;
        PlayerAim aim;
        PlayerStats stats;
        PhotoSkill[] slots;
        SkillEffect current;
        float lastUseTime = float.NegativeInfinity;

        /// <summary>スキルが変わったとき・使ったとき</summary>
        public event Action Changed;
        /// <summary>スキルを使ったとき</summary>
        public event Action Used;

        public SkillRecipeBook Recipes => recipes;
        public int SlotCount => skillActions.Length;

        void Awake()
        {
            album = GetComponent<PhotoAlbum>();
            launcher = GetComponent<PhotoLauncher>();
            movement = GetComponent<PlayerMovement>();
            aim = GetComponent<PlayerAim>();
            stats = GetComponent<PlayerStats>();
            slots = new PhotoSkill[skillActions.Length];
        }

        void OnEnable()
        {
            foreach (InputActionReference action in skillActions) action.action.Enable();
        }

        void OnDestroy()
        {
            if (slots == null) return;
            foreach (PhotoSkill skill in slots) skill?.ReleaseImages();
        }

        /// <summary>slot のスキル。なければ null</summary>
        public PhotoSkill SkillAt(int slot) => slots[slot];

        /// <summary>slot を使うボタンの名前（画面の表示用）</summary>
        public string ButtonName(int slot) => skillActions[slot].action.GetBindingDisplayString(0);

        /// <summary>手札の 2 枚を合成して slot に入れる。前のスキルはなくなる</summary>
        public SynthesisResult Synthesize(int slot, Photo first, Photo second)
        {
            if (first == null || second == null || first == second) return SynthesisResult.NeedTwoPhotos;
            PhotoSkill skill = recipes.Combine(first, second);
            if (skill == null) return SynthesisResult.NoShape;

            // 絵はスキルの表示に使うので、消さずに受け取る
            album.Take(first);
            album.Take(second);
            Replace(slot, skill);
            return SynthesisResult.Ok;
        }

        /// <summary>セーブしてあったスキルを slot に戻す</summary>
        public void Restore(int slot, PhotoSkill skill) => Replace(slot, skill);

        void Update()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (!skillActions[i].action.WasPressedThisFrame()) continue;
                if (Cursor.lockState == CursorLockMode.Locked) TryUse(i);
                return;
            }
        }

        /// <summary>slot のスキルを使う。使えなければ false（回数は減らない）</summary>
        public bool TryUse(int slot)
        {
            PhotoSkill skill = slots[slot];
            if (skill == null || Time.time - lastUseTime < useInterval) return false;
            if (current != null && current.IsBusy) return false;
            if (aim != null && aim.IsAiming || movement.IsDodging) return false;
            if (!skill.Spend()) return false;

            lastUseTime = Time.time;
            float damage = skill.Power * (stats != null ? stats.Current.AttackMultiplier(skill.Element) : 1f);
            movement.Face(launcher.GetAimPoint() - transform.position);
            current = Instantiate(skill.Data.Effect, launcher.MuzzlePosition, transform.rotation);
            current.Play(new SkillCast(damage, skill.Element, skill.Quality, transform, launcher.Muzzle, launcher.GetAimPoint));

            Used?.Invoke();
            if (skill.RemainingUses > 0) Changed?.Invoke();
            else Replace(slot, null);
            return true;
        }

        void Replace(int slot, PhotoSkill next)
        {
            PhotoSkill previous = slots[slot];
            slots[slot] = next;
            Changed?.Invoke();
            // 表示の更新が終わってから、絵を消す
            previous?.ReleaseImages();
        }
    }
}
