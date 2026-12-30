using System.Collections.Generic;
using FrameBlast.Audio;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.CameraSkills
{
    /// <summary>
    /// 置きカメ。敵を撮った場所に、三脚のカメラが残る。次に敵を撮ると、残っていたカメラからも写真の写しが飛ぶ。
    /// 強さは、写しの威力の割合。敵の後ろに残っていれば、さらに強くなる。
    /// </summary>
    public class TripodSkill : CameraSkill
    {
        [Tooltip("三脚の見た目。根元が地面に着く")]
        [SerializeField] Transform body;
        [Tooltip("カメラの部分。敵の方を向く")]
        [SerializeField] Transform head;
        [Tooltip("立っていた場所から、横にずらす距離（m）")]
        [SerializeField, Min(0f)] float side = 0.9f;
        [Tooltip("残ったカメラから届く距離（m）")]
        [SerializeField, Min(1f)] float range = 25f;
        [Tooltip("敵の後ろから撃ったときの、威力の倍率")]
        [SerializeField, Min(1f)] float backScale = 1.5f;
        [Tooltip("これより離れたら、しまう（m）")]
        [SerializeField, Min(5f)] float keepDistance = 45f;
        [SerializeField] OneShotEffect shotEffect;
        [SerializeField] SoundData shotSound;

        protected override void OnEquip() => body.gameObject.SetActive(false);

        void Update()
        {
            if (body.gameObject.activeSelf && Vector3.Distance(body.position, Owner.transform.position) > keepDistance) body.gameObject.SetActive(false);
        }

        public override void OnTaken(Photo photo, PhotoSubject subject, IReadOnlyList<PhotoSubject> exposed)
        {
            CombatTarget enemy = EnemyOf(subject);
            if (enemy == null || photo.Mode != null) return;
            if (body.gameObject.activeSelf) Shoot(photo, enemy);
            Place(enemy);
        }

        void Shoot(Photo photo, CombatTarget enemy)
        {
            Vector3 muzzle = head.position;
            if (Vector3.Distance(muzzle, enemy.AimPoint) > range || GroundProbe.IsBlocked(muzzle, enemy.AimPoint)) return;
            bool isBehind = PhotoAnalyzer.GetDirection(enemy.transform, muzzle) == ShotDirection.Back;
            EffectPlayer.PlayAt(shotEffect, muzzle, Quaternion.LookRotation(enemy.AimPoint - muzzle));
            SoundPlayer.PlayAt(shotSound, muzzle);
            Owner.Launcher.LaunchCopy(photo, muzzle, enemy, Owner.Launcher.HitOf(photo, Strength * (isBehind ? backScale : 1f)), 0);
        }

        void Place(CombatTarget enemy)
        {
            Transform player = Owner.transform;
            Vector3 spot = player.position + player.right * side;
            if (GroundProbe.IsBlocked(player.position + Vector3.up, spot + Vector3.up)) spot = player.position;
            if (GroundProbe.TryFind(spot + Vector3.up, 4f, out RaycastHit ground)) spot = ground.point;
            Vector3 to = enemy.AimPoint - spot;
            to.y = 0f;
            body.SetPositionAndRotation(spot, to.sqrMagnitude > 0.01f ? Quaternion.LookRotation(to) : player.rotation);
            body.gameObject.SetActive(true);
            head.LookAt(enemy.AimPoint);
        }
    }
}
