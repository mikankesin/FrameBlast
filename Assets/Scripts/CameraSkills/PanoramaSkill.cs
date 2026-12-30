using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.CameraSkills
{
    /// <summary>
    /// パノラマ。写真に一緒に写っていた敵にも、写真の写しが飛んでいく。強さは、写しの威力の割合。
    /// 広く写るのは、部品の効果（視野）で決める。
    /// </summary>
    public class PanoramaSkill : CameraSkill
    {
        [Tooltip("主役のほかに飛んでいく数")]
        [SerializeField, Min(1)] int maxOthers = 4;
        [Tooltip("撃つときに、これより遠くにいる敵には飛ばさない（m）")]
        [SerializeField, Min(1f)] float range = 40f;

        public override string FinderNote(PhotoPreview preview)
        {
            if (preview.Subject.Data.Kind != SubjectKind.Monster || PhotoCamera.Current == null) return null;
            int count = 0;
            foreach (SubjectFraming framed in PhotoCamera.Current.Visible) if (EnemyOf(framed.Subject) != null) count++;
            return count > 1 ? $"パノラマ　{Mathf.Min(count, maxOthers + 1)}体" : null;
        }

        public override void OnTaken(Photo photo, PhotoSubject subject, IReadOnlyList<PhotoSubject> exposed)
        {
            if (photo.Kind != SubjectKind.Monster) return;
            List<CombatTarget> others = new List<CombatTarget>();
            foreach (PhotoSubject shown in exposed)
            {
                if (shown == subject) continue;
                CombatTarget enemy = EnemyOf(shown);
                if (enemy != null && !others.Contains(enemy)) others.Add(enemy);
            }
            photo.Others = others;
        }

        public override void OnLaunched(PhotoShot shot)
        {
            if (!shot.IsSolo || shot.Photo.Others.Count == 0) return;
            int sent = 0;
            foreach (CombatTarget enemy in shot.Photo.Others)
            {
                if (sent >= maxOthers) return;
                if (enemy == shot.Target || !IsAlive(enemy) || Vector3.Distance(enemy.transform.position, Owner.transform.position) > range) continue;
                sent++;
                Owner.Launcher.LaunchCopy(shot.Photo, Owner.Launcher.MuzzlePosition, enemy, shot.Hit.WithDamage(shot.Hit.Damage * Strength), sent);
            }
        }
    }
}
