using FrameBlast.Combat;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 直線トラップ列。地面を、柱が手前から順に突き上がっていく。横によければ当たらない。
    /// 突き上がった柱は、しばらく残るので、その属性の写真に撮れる。
    /// </summary>
    public class EnemyLineTrailAttack : EnemyGroundAttack
    {
        [Header("列")]
        [Tooltip("柱。属性が体の属性と同じものを選ぶ。なければ先頭")]
        [SerializeField] RisingPillar[] pillars = new RisingPillar[0];
        [Tooltip("同時に伸びる列の数")]
        [SerializeField, Range(1, 5)] int lines = 1;
        [Tooltip("となりの列との角度（度）")]
        [SerializeField, Range(0f, 120f)] float lineAngle = 32f;
        [Tooltip("1 列の柱の数と、間隔（m）")]
        [SerializeField, Min(1)] int count = 7;
        [SerializeField, Min(0.2f)] float spacing = 1.5f;
        [Tooltip("最初の柱までの距離（m）")]
        [SerializeField, Min(0f)] float firstDistance = 1.8f;
        [Tooltip("最初の柱が出る時間（始まってからの秒）")]
        [SerializeField, Min(0f)] float startTime = 0.7f;
        [Tooltip("次の柱が出るまでの間隔（秒）")]
        [SerializeField, Min(0.02f)] float stepTime = 0.09f;
        [Tooltip("柱の大きさの倍率。手前から奥へ、少しずつ変える")]
        [SerializeField] Vector2 scales = new Vector2(0.8f, 1.25f);

        bool hasWarned;
        int raised;
        Vector3 origin;
        Quaternion heading;
        Vector3[] lastPoints;
        bool[] isBlocked;

        protected override void OnBegin()
        {
            base.OnBegin();
            hasWarned = false;
            raised = 0;
        }

        protected override void OnTick(PlayerHitReceiver target)
        {
            if (!hasWarned && Elapsed >= Mathf.Min(TrackTime, startTime * 0.7f)) Warn();
            while (hasWarned && raised < count && Elapsed >= startTime + stepTime * raised)
            {
                for (int i = 0; i < lines; i++) Raise(i);
                raised++;
            }
        }

        Vector3 DirectionOf(int line) => heading * Quaternion.Euler(0f, (line - (lines - 1) * 0.5f) * lineAngle, 0f) * Vector3.forward;

        void Warn()
        {
            hasWarned = true;
            origin = transform.position;
            heading = transform.rotation;
            lastPoints = new Vector3[lines];
            isBlocked = new bool[lines];
            for (int i = 0; i < lines; i++)
            {
                lastPoints[i] = origin + Vector3.up;
                Vector3 direction = DirectionOf(i);
                AddMarker().ShowRect(origin + direction * (firstDistance - spacing * 0.5f), Quaternion.LookRotation(direction), Prefab.Radius * 2f, count * spacing, WarningColor, startTime - Elapsed, stepTime * count);
            }
        }

        RisingPillar Prefab
        {
            get
            {
                foreach (RisingPillar pillar in pillars) if (pillar.Element == Element) return pillar;
                return pillars[0];
            }
        }

        void Raise(int line)
        {
            if (isBlocked[line]) return;
            Vector3 point = OnGround(origin + DirectionOf(line) * (firstDistance + spacing * raised));
            // 壁の向こうには伸びない
            if (GroundProbe.IsBlocked(lastPoints[line], point + Vector3.up))
            {
                isBlocked[line] = true;
                return;
            }
            lastPoints[line] = point + Vector3.up;
            float scale = Mathf.Lerp(scales.x, scales.y, count > 1 ? raised / (count - 1f) : 1f);
            Instantiate(Prefab, point, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f)).Rise(CreateHit(DirectionOf(line)), scale);
            Burst(point, 0.6f);
        }
    }
}
