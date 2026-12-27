using UnityEngine;
using FrameBlast.Abilities;
using FrameBlast.Capturing;
using FrameBlast.Combat;
using FrameBlast.Facilities;
using FrameBlast.Items;
using FrameBlast.Photography;
using FrameBlast.Player;
using FrameBlast.Skills;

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
        readonly CaptureCamera captureCamera;
        readonly PlayerSkills skills;
        readonly PlayerAbilities abilities;

        GuideLine line;
        bool isDone;
        float progress;
        int photoCount;

        public GuideGoalWatcher(GameObject player)
        {
            movement = player.GetComponent<PlayerMovement>();
            aim = player.GetComponent<PlayerAim>();
            photoCamera = player.GetComponent<PhotoCamera>();
            album = player.GetComponent<PhotoAlbum>();
            launcher = player.GetComponent<PhotoLauncher>();
            collector = player.GetComponent<ItemCollector>();
            captureCamera = player.GetComponent<CaptureCamera>();
            skills = player.GetComponent<PlayerSkills>();
            abilities = player.GetComponent<PlayerAbilities>();
        }

        public void Listen()
        {
            movement.Jumped += OnJumped;
            movement.Dodged += OnDodged;
            photoCamera.PhotoTaken += OnPhotoTaken;
            album.SelectionChanged += OnSelectionChanged;
            launcher.Fired += OnFired;
            collector.Collected += OnCollected;
            captureCamera.Switched += OnSwitched;
            captureCamera.Captured += OnCaptured;
            skills.Used += OnSkillUsed;
            abilities.Unlocked += OnUnlocked;
            CombatTarget.DamageTaken += OnDamageTaken;
        }

        public void StopListening()
        {
            movement.Jumped -= OnJumped;
            movement.Dodged -= OnDodged;
            photoCamera.PhotoTaken -= OnPhotoTaken;
            album.SelectionChanged -= OnSelectionChanged;
            launcher.Fired -= OnFired;
            collector.Collected -= OnCollected;
            captureCamera.Switched -= OnSwitched;
            captureCamera.Captured -= OnCaptured;
            skills.Used -= OnSkillUsed;
            abilities.Unlocked -= OnUnlocked;
            CombatTarget.DamageTaken -= OnDamageTaken;
        }

        /// <summary>next の目標を見張り始める</summary>
        public void Begin(GuideLine next)
        {
            line = next;
            // 前に来たときに手に入れていて、開ける宝箱がもうないなら、済んだことにする
            isDone = next.Goal == GuideGoal.UnlockAbility && !HasClosedChest();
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
                case GuideGoal.SwitchOn: return line.Target != null && line.Target.IsOn;
            }
            return isDone;
        }

        static bool HasClosedChest()
        {
            foreach (Facility facility in Facility.Active)
            {
                if (facility is AbilityChest) return true;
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
            if (line != null && line.Goal == goal) isDone = true;
        }

        void OnJumped() => Reach(GuideGoal.Jump);

        void OnDodged() => Reach(GuideGoal.Dodge);

        void OnPhotoTaken(Photo photo)
        {
            Reach(GuideGoal.TakePhoto);
            if (photo.Kind == SubjectKind.Monster) Reach(GuideGoal.TakeMonster);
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

        void OnSwitched(bool active)
        {
            if (active) Reach(GuideGoal.SwitchCamera);
        }

        void OnCaptured(Photo photo) => Reach(GuideGoal.Capture);

        void OnSkillUsed() => Reach(GuideGoal.UseSkill);

        void OnUnlocked(CameraAbilityData ability) => Reach(GuideGoal.UnlockAbility);

        void OnDamageTaken(DamageReport report)
        {
            if (report.Reaction != null) Reach(GuideGoal.React);
        }
    }
}
