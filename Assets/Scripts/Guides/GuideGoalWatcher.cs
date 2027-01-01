using System.Collections.Generic;
using UnityEngine;
using FrameBlast.Abilities;
using FrameBlast.Bestiary;
using FrameBlast.Combat;
using FrameBlast.Items;
using FrameBlast.Photography;
using FrameBlast.Player;
using FrameBlast.Skills;
using FrameBlast.Travel;

namespace FrameBlast.Guides
{
    /// <summary>案内の目標を、プレイヤーがやったかどうかを見張る</summary>
    public class GuideGoalWatcher
    {
        /// <summary>歩いたとみなす距離（m）</summary>
        const float MoveDistance = 3f;
        /// <summary>ダッシュ・構えを、やったとみなす時間（秒）</summary>
        const float HoldTime = 0.5f;

        readonly PlayerMovement movement;
        readonly PlayerAim aim;
        readonly PhotoCamera photoCamera;
        readonly PhotoAlbum album;
        readonly PhotoLauncher launcher;
        readonly ItemCollector collector;
        readonly MonsterLog book;
        readonly PlayerSkills skills;
        readonly PlayerAbilities abilities;
        readonly TravelLog travel;

        /// <summary>前にやったことの一覧。覚えておかないときは null</summary>
        readonly HashSet<GuideGoal> reached;

        GuideLine line;
        bool isDone;
        float progress;
        int photoCount;

        /// <param name="remembers">その行が出る前にやったことも、済んだことにするか</param>
        public GuideGoalWatcher(GameObject player, bool remembers)
        {
            if (remembers) reached = new HashSet<GuideGoal>();
            movement = player.GetComponent<PlayerMovement>();
            aim = player.GetComponent<PlayerAim>();
            photoCamera = player.GetComponent<PhotoCamera>();
            album = player.GetComponent<PhotoAlbum>();
            launcher = player.GetComponent<PhotoLauncher>();
            collector = player.GetComponent<ItemCollector>();
            book = player.GetComponent<MonsterLog>();
            skills = player.GetComponent<PlayerSkills>();
            abilities = player.GetComponent<PlayerAbilities>();
            travel = player.GetComponent<TravelLog>();
        }

        public void Listen()
        {
            movement.Jumped += OnJumped;
            movement.Dodged += OnDodged;
            photoCamera.PhotoTaken += OnPhotoTaken;
            album.SelectionChanged += OnSelectionChanged;
            launcher.Fired += OnFired;
            collector.Collected += OnCollected;
            book.Opened += OnBookOpened;
            book.Shot += OnBookShot;
            skills.Used += OnSkillUsed;
            abilities.Unlocked += OnUnlocked;
            travel.MapOpened += OnMapOpened;
            CombatTarget.DamageTaken += OnDamageTaken;
            CombatTarget.ComboLanded += OnComboLanded;
        }

        public void StopListening()
        {
            movement.Jumped -= OnJumped;
            movement.Dodged -= OnDodged;
            photoCamera.PhotoTaken -= OnPhotoTaken;
            album.SelectionChanged -= OnSelectionChanged;
            launcher.Fired -= OnFired;
            collector.Collected -= OnCollected;
            book.Opened -= OnBookOpened;
            book.Shot -= OnBookShot;
            skills.Used -= OnSkillUsed;
            abilities.Unlocked -= OnUnlocked;
            travel.MapOpened -= OnMapOpened;
            CombatTarget.DamageTaken -= OnDamageTaken;
            CombatTarget.ComboLanded -= OnComboLanded;
        }

        /// <summary>next の目標を見張り始める</summary>
        public void Begin(GuideLine next)
        {
            line = next;
            // 前に来たときに手に入れていて、能力の眠る壁画がもうないなら、済んだことにする
            isDone = (reached != null && reached.Contains(next.Goal)) || (next.Goal == GuideGoal.UnlockAbility && !HasSleepingMural());
            progress = 0f;
            photoCount = album.Photos.Count;
        }

        /// <summary>毎フレーム呼ぶ。目標をやり終えていれば true</summary>
        public bool Check(float deltaTime)
        {
            switch (line.Goal)
            {
                case GuideGoal.Move:
                    progress += movement.HorizontalVelocity.magnitude * deltaTime;
                    return progress >= MoveDistance;
                case GuideGoal.Dash: return Hold(movement.IsDashing, deltaTime) >= HoldTime;
                case GuideGoal.Aim: return Hold(aim.IsAiming, deltaTime) >= HoldTime;
                case GuideGoal.Wait: return Hold(true, deltaTime) >= line.Time;
                case GuideGoal.MarkTwo: return album.Marked.Count >= 2;
                case GuideGoal.SwitchOn: return line.Target != null && line.Target.IsOn;
                case GuideGoal.FindPoint: return line.Point != null && travel.CanTravel(line.Point);
            }
            return isDone;
        }

        static bool HasSleepingMural()
        {
            foreach (AbilityMural mural in Object.FindObjectsByType<AbilityMural>(FindObjectsSortMode.None))
            {
                if (mural.IsAsleep) return true;
            }
            return false;
        }

        float Hold(bool holding, float deltaTime)
        {
            if (holding) progress += deltaTime;
            return progress;
        }

        void Reach(GuideGoal goal)
        {
            reached?.Add(goal);
            if (line != null && line.Goal == goal) isDone = true;
        }

        void OnJumped() => Reach(GuideGoal.Jump);

        void OnDodged() => Reach(GuideGoal.Dodge);

        void OnPhotoTaken(Photo photo)
        {
            Reach(GuideGoal.TakePhoto);
            if (photo.Kind != SubjectKind.Monster) return;
            Reach(GuideGoal.TakeMonster);
            if (photo.Direction == ShotDirection.Left) Reach(GuideGoal.TakeLeft);
            if (photo.Direction == ShotDirection.Right) Reach(GuideGoal.TakeRight);
        }

        void OnSelectionChanged(Photo photo)
        {
            // 撮った・撃ったときにも選び直されるので、枚数が変わっていないときだけ数える
            if (album.Photos.Count == photoCount && photo != null) Reach(GuideGoal.SelectPhoto);
            photoCount = album.Photos.Count;
        }

        void OnFired(int count)
        {
            Reach(GuideGoal.Fire);
            if (count > 1) Reach(GuideGoal.FireMany);
        }

        void OnCollected(ItemData item, int count) => Reach(GuideGoal.PickUp);

        void OnBookOpened() => Reach(GuideGoal.OpenBook);

        void OnBookShot(MonsterRecord record, int goal) => Reach(GuideGoal.FillBook);

        void OnSkillUsed() => Reach(GuideGoal.UseSkill);

        void OnUnlocked(CameraAbilityData ability) => Reach(GuideGoal.UnlockAbility);

        void OnMapOpened() => Reach(GuideGoal.OpenMap);

        void OnComboLanded(IReadOnlyList<ComboKind> combos)
        {
            foreach (ComboKind combo in combos) if (combo == ComboKind.Press) Reach(GuideGoal.Press);
        }

        void OnDamageTaken(DamageReport report)
        {
            if (report.Reaction != null) Reach(GuideGoal.React);
        }
    }
}
