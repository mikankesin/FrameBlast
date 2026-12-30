using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.CameraSkills
{
    /// <summary>
    /// フラッシュ。よく写った写真を撮ると、前にいる敵がまぶしがって、一瞬ひるむ。強さは、ひるむ時間（秒）。
    /// 画面は白くせず、足元に扇形の光を出す。同じ敵には、しばらく効かない。
    /// </summary>
    public class FlashSkill : CameraSkill
    {
        [Tooltip("光るのに要る、写りの良さ")]
        [SerializeField, Range(0f, 1f)] float minQuality = 0.6f;
        [Tooltip("光が届く距離（m）")]
        [SerializeField, Min(1f)] float range = 9f;
        [Tooltip("光が届く角度（度）。前を中心に、左右を合わせた広さ")]
        [SerializeField, Range(10f, 360f)] float angle = 100f;
        [Tooltip("一度ひるんだ敵に、また効くまでの時間（秒）")]
        [SerializeField, Min(0f)] float immunity = 5f;
        [Tooltip("足元に出す、扇形の光")]
        [SerializeField] GroundMarker lightMarker;
        [SerializeField, ColorUsage(false, true)] Color lightColor = new Color(1.6f, 1.5f, 1.2f);
        [Tooltip("ひるんだ敵に出すエフェクト")]
        [SerializeField] OneShotEffect dazzleEffect;

        readonly Dictionary<EnemyBrain, float> readyTimes = new Dictionary<EnemyBrain, float>();
        readonly List<EnemyBrain> found = new List<EnemyBrain>();

        public override string FinderNote(PhotoPreview preview)
        {
            if (preview.Quality < minQuality) return null;
            Find();
            return found.Count > 0 ? "フラッシュ" : null;
        }

        public override void OnTaken(Photo photo, PhotoSubject subject, IReadOnlyList<PhotoSubject> exposed)
        {
            if (photo.Quality < minQuality) return;
            Transform player = Owner.transform;
            if (lightMarker != null)
                Instantiate(lightMarker).ShowSector(player.position, player.rotation, 0.6f, range, angle, lightColor, 0.12f, 0.12f);

            Find();
            foreach (EnemyBrain enemy in found)
            {
                readyTimes[enemy] = Time.time + immunity + Strength;
                enemy.Stagger(Strength);
                EffectPlayer.PlayAt(dazzleEffect, enemy.BodyBounds.center, Quaternion.identity, 1f, Color.white);
            }
        }

        /// <summary>光が届いて、ひるむ敵を found に入れる。ボス・守っている敵・気づいていない敵には効かない</summary>
        void Find()
        {
            found.Clear();
            Transform player = Owner.transform;
            foreach (CombatTarget target in CombatTarget.Active)
            {
                if (!IsAlive(target) || target.IsConcealed || !target.TryGetComponent(out EnemyBrain enemy)) continue;
                if (enemy.Data.steadfast || !enemy.CanBeStaggered) continue;
                if (readyTimes.TryGetValue(enemy, out float ready) && Time.time < ready) continue;
                Vector3 to = target.transform.position - player.position;
                if (Mathf.Abs(to.y) > range * 0.5f) continue;
                to.y = 0f;
                if (to.magnitude > range || Vector3.Angle(player.forward, to) > angle * 0.5f) continue;
                if (GroundProbe.IsBlocked(Owner.Launcher.MuzzlePosition, target.AimPoint)) continue;
                found.Add(enemy);
            }
        }
    }
}
