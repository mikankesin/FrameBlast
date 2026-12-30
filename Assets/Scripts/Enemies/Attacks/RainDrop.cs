using System;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>雨の 1 粒。予告の輪を出し、塗り終わるのに合わせて弾を落とす。落とした敵が倒れても、最後まで落ちる</summary>
    public class RainDrop : MonoBehaviour
    {
        /// <summary>弾が落ちるのにかかる時間（秒）</summary>
        const float FallTime = 0.55f;

        public struct Setup
        {
            public Projectile Shot;
            public GroundMarker Marker;
            public Color Color;
            public Hit Hit;
            public Transform Shooter;
            public float Height;
            public float Radius;
            public float Time;
            public Action<Vector3> Burst;
        }

        Setup setup;
        float age;

        public static void Create(Vector3 point, Setup setup)
        {
            RainDrop drop = new GameObject("RainDrop").AddComponent<RainDrop>();
            drop.transform.position = point;
            drop.setup = setup;
            Instantiate(setup.Marker).ShowSector(point, Quaternion.identity, 0f, setup.Radius, 360f, setup.Color, setup.Time, 0.05f);
        }

        void Update()
        {
            age += UnityEngine.Time.deltaTime;
            if (age < setup.Time - FallTime) return;
            Fall();
            Destroy(gameObject);
        }

        void Fall()
        {
            Vector3 point = transform.position;
            float height = GroundProbe.TryCast(point + Vector3.up * 0.5f, Vector3.up, setup.Height, out RaycastHit ceiling) ? Mathf.Max(1.5f, ceiling.distance) : setup.Height;
            Vector3 top = point + Vector3.up * height;
            Projectile shot = Instantiate(setup.Shot, top, Quaternion.LookRotation(Vector3.down));
            // 敵は、当たったあとすぐに消えることがあるので、要るものだけ写しておく
            Hit hit = setup.Hit;
            float radius = setup.Radius;
            Action<Vector3> burst = setup.Burst;
            Transform shooter = setup.Shooter;
            shot.Finished += place =>
            {
                if (EnemyGroundAttack.IsStandingIn(PlayerHitReceiver.Current, place, radius)) PlayerHitReceiver.Current.ReceiveHit(hit);
                if (shooter != null) burst?.Invoke(place);
            };
            shot.Launch(hit, Vector3.down, null, shooter, new FallPath(top, point, FallTime));
        }
    }
}
