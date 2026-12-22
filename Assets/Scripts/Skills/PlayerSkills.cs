using System;
using FrameBlast.Equipment;
using FrameBlast.Photography;
using FrameBlast.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Skills
{
    /// <summary>
    /// 捕まえたモンスターから覚えたスキルを持ち、使う。持てるのは 1 つで、何度でも使えるが、使ったあとは待ち時間がある。
    /// 新しく覚えると、前のスキルと入れ替わる。手札の写真を合成すると、属性が変わる。
    /// </summary>
    [RequireComponent(typeof(PhotoAlbum), typeof(PhotoLauncher), typeof(PlayerMovement))]
    public class PlayerSkills : MonoBehaviour
    {
        [Header("入力")]
        [Tooltip("InputSystem_Actions の Player/Skill")]
        [SerializeField] InputActionReference skillAction;

        [Header("スキルの決まり")]
        [SerializeField] SkillRecipeBook recipes;

        PhotoAlbum album;
        PhotoLauncher launcher;
        PlayerMovement movement;
        PlayerAim aim;
        PlayerStats stats;
        SkillEffect effect;
        float readyTime = float.NegativeInfinity;
        float activeEndTime = float.NegativeInfinity;

        /// <summary>スキルが入れ替わったとき・使ったとき</summary>
        public event Action Changed;
        /// <summary>スキルを使ったとき</summary>
        public event Action Used;

        public SkillRecipeBook Recipes => recipes;
        /// <summary>今持っているスキル。なければ null</summary>
        public PhotoSkill Current { get; private set; }
        /// <summary>使った技が続いている残り時間（秒）。仲間がいる間など。続いていなければ 0</summary>
        public float ActiveLeft => Current != null ? Mathf.Max(0f, activeEndTime - Time.time) : 0f;
        /// <summary>待ち時間の残り（秒）。使えるなら 0。技が続いている間は減らない</summary>
        public float CooldownLeft => Current != null ? Mathf.Clamp(readyTime - Time.time, 0f, Current.Data.Cooldown) : 0f;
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

        /// <summary>捕まえた写真からスキルを覚えて、今のスキルと入れ替える。写真の持ち主になる</summary>
        public void Learn(Photo capture) => Exchange(recipes.Learn(capture));

        /// <summary>手札の photo を合成して、今のスキルの属性を変える</summary>
        public SynthesisResult Synthesize(Photo photo)
        {
            if (Current == null) return SynthesisResult.NeedSkill;
            if (photo == null) return SynthesisResult.NeedPhoto;
            PhotoSkill skill = recipes.ChangeElement(Current, photo);
            if (skill == null) return SynthesisResult.NoChange;

            // 絵はスキルの表示に使うので、消さずに受け取る
            album.Take(photo);
            Exchange(skill);
            return SynthesisResult.Ok;
        }

        /// <summary>入れ替えて続けて使うのを防ぐため、待ち時間は引き継ぐ</summary>
        void Exchange(PhotoSkill next) => Replace(next, Mathf.Min(CooldownLeft, next.Data.Cooldown));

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

            float damage = Current.Power * (stats != null ? stats.Current.AttackMultiplier(Current.Element) : 1f);
            movement.Face(launcher.GetAimPoint() - transform.position);
            effect = Instantiate(Current.Data.Effect, launcher.MuzzlePosition, transform.rotation);
            effect.Play(new SkillCast(damage, Current.Element, Current.Potency, transform, launcher.Muzzle, launcher.GetAimPoint));
            activeEndTime = Time.time + effect.ActiveTime;
            readyTime = activeEndTime + Current.Data.Cooldown;

            Used?.Invoke();
            Changed?.Invoke();
            return true;
        }

        void Replace(PhotoSkill next, float cooldownLeft)
        {
            if (effect != null) effect.Dismiss();
            activeEndTime = float.NegativeInfinity;
            PhotoSkill previous = Current;
            Current = next;
            readyTime = Time.time + cooldownLeft;
            Changed?.Invoke();
            // 表示の更新が終わってから、絵を消す
            previous?.ReleaseImages(next);
        }
    }
}
