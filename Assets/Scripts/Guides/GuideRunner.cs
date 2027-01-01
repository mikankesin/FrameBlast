using System;
using UnityEngine;
using FrameBlast.Player;

namespace FrameBlast.Guides
{
    /// <summary>
    /// 案内を進める。プレイヤーのいる場所（GuideZone）の行を出し、目標をやり終えたら次の行へ進む。
    /// 見た目は GuideView が受け持つ。
    /// </summary>
    public class GuideRunner : MonoBehaviour
    {
        [Tooltip("できてから、次の行に変わるまでの時間（秒）")]
        [SerializeField, Min(0f)] float doneTime = 1.1f;

        [Tooltip("その行が出る前に、もうやっていたことは言わない")]
        [SerializeField] bool skipsKnown;

        [Tooltip("この下にある GuideZone だけを出す。空なら、シーンの全部。案内がいくつかあるシーンで、混ざらないようにする")]
        [SerializeField] Transform zoneRoot;

        GuideGoalWatcher watcher;
        PlayerHitReceiver player;
        GuideZone zone;
        GuideLine line;
        float doneUntil;

        /// <summary>出す行が変わったとき。出すものがなければ null</summary>
        public event Action<GuideLine> LineChanged;
        /// <summary>今の行をやり終えたとき</summary>
        public event Action LineDone;

        /// <summary>今の行の場所。出すものがなければ null</summary>
        public GuideZone Zone => line != null ? zone : null;

        /// <summary>やり終えて、次の行を待っているところか</summary>
        bool IsDone { get; set; }

        void OnDisable()
        {
            if (watcher != null) watcher.StopListening();
            watcher = null;
            player = null;
            // また出したときに、今の行から見張り直す
            line = null;
            IsDone = false;
        }

        void Update()
        {
            if (player == null)
            {
                if (PlayerHitReceiver.Current == null) return;
                player = PlayerHitReceiver.Current;
                watcher = new GuideGoalWatcher(player.gameObject, skipsKnown);
                watcher.Listen();
            }
            if (IsDone)
            {
                if (Time.time < doneUntil) return;
                IsDone = false;
                zone.Advance();
            }
            // やった勢いで場所の外に出ても（後ろへよけるなど）、できたことにする
            else if (line != null && watcher.Check(Time.deltaTime))
            {
                IsDone = true;
                doneUntil = Time.time + doneTime;
                LineDone?.Invoke();
                return;
            }

            zone = FindZone(player.transform.position);
            GuideLine next = zone != null ? zone.Current : null;
            if (next != line)
            {
                line = next;
                if (line != null)
                {
                    watcher.Begin(line);
                    // もう済んでいること（解いた仕掛け・持っている能力など）は、出さずに次へ進む
                    if (watcher.Check(0f))
                    {
                        zone.Advance();
                        line = null;
                    }
                }
                LineChanged?.Invoke(line);
            }
        }

        /// <summary>point を含む、まだ出す行の残っている場所。重なっていれば、今の場所を優先する</summary>
        GuideZone FindZone(Vector3 point)
        {
            if (zone != null && zone.Current != null && zone.Contains(point)) return zone;
            foreach (GuideZone candidate in GuideZone.Active)
            {
                if (candidate.Current != null && (zoneRoot == null || candidate.transform.IsChildOf(zoneRoot)) && candidate.Contains(point)) return candidate;
            }
            return null;
        }
    }
}
