using System;
using FrameBlast.Equipment;
using FrameBlast.Photography;
using FrameBlast.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Skills
{
    /// <summary>
    /// 写真を合成したスキルを持ち、使う。持てるのは 1 つで、何度でも使えるが、使ったあとは待ち時間がある。
    /// 合成すると、材料の写真 2 枚は手札からなくなり、前のスキルと入れ替わる。
    /// </summary>
    [RequireComponent(typeof(PhotoAlbum), typeof(PhotoLauncher), typeof(PlayerMovement))]
    public class PlayerSkills : MonoBehaviour
    {
        [Header("入力")]
        [Tooltip("InputSystem_Actions の Player/Skill1")]
        [SerializeField] InputActionReference skillAction;

        [Header("合成")]
        [SerializeField] SkillRecipeBook recipes;

        PhotoAlbum album;
        PhotoLauncher launcher;
        PlayerMovement movement;
        PlayerAim aim;
        PlayerStats stats;
        SkillEffect effect;
        float readyTime = float.NegativeInfinity;

        /// <summary>スキルが入れ替わったとき・使ったとき</summary>
        public event Action Changed;
        /// <summary>スキルを使ったとき</summary>
        public event Action Used;

        public SkillRecipeBook Recipes => recipes;
        /// <summary>今持っているスキル。なければ null</summary>
        public PhotoSkill Current { get; private set; }
        /// <summary>次に使えるまでの残り時間（秒）。使えるなら 0</summary>
        public float CooldownLeft => Current != null ? Mathf.Max(0f, readyTime - Time.time) : 0f;
        /// <summary>使うボタンの名前（画面の表示用）</summary>
        public string ButtonName => skillAction.action.GetBindingDisplayString(0);

        void Awake()
        {
            album = GetComponent<PhotoAlbum>();
            launcher = GetComponent<PhotoLauncher>();
            movement = GetComponent<PlayerMovement>();
            aim = GetComponent<PlayerAim>();
            stats = GetComponent<PlayerStats>();
        }

        void OnEnable()
        {
            skillAction.action.Enable();
        }

        void OnDestroy()
        {
            Current?.ReleaseImages();
        }

        /// <summary>手札の 2 枚を合成して、今のスキルと入れ替える</summary>
        public SynthesisResult Synthesize(Photo first, Photo second)
        {
            if (first == null || second == null || first == second) return SynthesisResult.NeedTwoPhotos;
            PhotoSkill skill = recipes.Combine(first, second);
            if (skill == null) return SynthesisResult.NoShape;

            // 絵はスキルの表示に使うので、消さずに受け取る
            album.Take(first);
            album.Take(second);
            // 作り直して続けて使うのを防ぐため、待ち時間は引き継ぐ
            Replace(skill, Mathf.Min(CooldownLeft, skill.Data.Cooldown));
            return SynthesisResult.Ok;
        }

        /// <summary>セーブしてあったスキルに戻す</summary>
        public void Restore(PhotoSkill skill, float cooldownLeft) => Replace(skill, cooldownLeft);

        void Update()
        {
            if (skillAction.action.WasPressedThisFrame() && Cursor.lockState == CursorLockMode.Locked) TryUse();
        }

        /// <summary>スキルを使う。待っている間など、使えなければ false</summary>
        public bool TryUse()
        {
            if (Current == null || CooldownLeft > 0f) return false;
            if (effect != null && effect.IsBusy) return false;
            if (aim != null && aim.IsAiming || movement.IsDodging) return false;

            readyTime = Time.time + Current.Data.Cooldown;
            float damage = Current.Power * (stats != null ? stats.Current.AttackMultiplier(Current.Element) : 1f);
            movement.Face(launcher.GetAimPoint() - transform.position);
            effect = Instantiate(Current.Data.Effect, launcher.MuzzlePosition, transform.rotation);
            effect.Play(new SkillCast(damage, Current.Element, Current.Quality, transform, launcher.Muzzle, launcher.GetAimPoint));

            Used?.Invoke();
            Changed?.Invoke();
            return true;
        }

        void Replace(PhotoSkill next, float cooldownLeft)
        {
            PhotoSkill previous = Current;
            Current = next;
            readyTime = Time.time + cooldownLeft;
            Changed?.Invoke();
            // 表示の更新が終わってから、絵を消す
            previous?.ReleaseImages();
        }
    }
}
