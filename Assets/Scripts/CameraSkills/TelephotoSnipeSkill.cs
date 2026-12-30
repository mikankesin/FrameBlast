using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.CameraSkills
{
    /// <summary>
    /// 望遠スナイプ。遠くから撮った写真ほど、強くなる。強さは、いちばん遠いときに増える威力の割合。
    /// 十分に遠くから撮った写真は、当たった敵の後ろまで突き抜ける。
    /// </summary>
    public class TelephotoSnipeSkill : CameraSkill
    {
        [Tooltip("威力が増え始める距離と、いちばん増える距離（m）")]
        [SerializeField] Vector2 distances = new Vector2(10f, 25f);
        [Tooltip("これより遠くから撮った写真は、突き抜ける（m）")]
        [SerializeField, Min(0f)] float pierceDistance = 15f;
        [Tooltip("突き抜けて届く長さと、太さ（m）")]
        [SerializeField] Vector2 pierceSize = new Vector2(12f, 0.9f);
        [Tooltip("突き抜けた先の敵に当たる、威力の割合")]
        [SerializeField, Range(0f, 1f)] float pierceDamage = 0.6f;
        [Tooltip("突き抜けた光の筋")]
        [SerializeField] LightStreak streak;

        static readonly RaycastHit[] hits = new RaycastHit[32];
        readonly HashSet<CombatTarget> struck = new HashSet<CombatTarget>();

        public override string FinderNote(PhotoPreview preview)
        {
            return preview.Subject.Data.Kind == SubjectKind.Monster && preview.Distance > distances.x ? $"望遠　{preview.Distance:0} m" : null;
        }

        public override float DamageScale(Photo photo)
        {
            if (photo.Kind != SubjectKind.Monster) return 1f;
            return 1f + Strength * Mathf.InverseLerp(distances.x, distances.y, photo.Distance);
        }

        public override void OnLaunched(PhotoShot shot)
        {
            if (!shot.IsSolo || shot.Photo.Kind != SubjectKind.Monster || shot.Photo.Distance < pierceDistance) return;
            shot.Projectile.Landed += (target, hit) => { if (target is CombatTarget enemy) Pierce(enemy, hit); };
        }

        void Pierce(CombatTarget first, Hit hit)
        {
            if (this == null) return;
            Vector3 start = hit.Point;
            Vector3 direction = hit.Direction.sqrMagnitude > 0.01f ? hit.Direction.normalized : Owner.transform.forward;
            struck.Clear();
            struck.Add(first);
            int count = Physics.SphereCastNonAlloc(start, pierceSize.y, direction, hits, pierceSize.x, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                CombatTarget enemy = hits[i].collider.GetComponentInParent<CombatTarget>();
                if (!IsAlive(enemy) || !struck.Add(enemy)) continue;
                enemy.ReceiveHit(hit.WithDamage(hit.Damage * pierceDamage));
            }
            if (streak != null) Instantiate(streak).Show(start, start + direction * pierceSize.x, ElementColors.For(hit.Element));
        }
    }
}
