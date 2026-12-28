using System;
using System.Collections.Generic;
using FrameBlast.Dungeons;
using FrameBlast.Gimmicks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FrameBlast.Saving
{
    /// <summary>
    /// マップの仕掛けの、解いたかどうかをセーブに出し入れする。残すのは、入ったままになるスイッチと、戻らない扉などだけ。
    /// 時間で切れるものは残さない。
    /// </summary>
    public class GimmickSaver
    {
        readonly Dictionary<string, GimmickSwitch> switches = new Dictionary<string, GimmickSwitch>();
        readonly Dictionary<string, GimmickReceiver> receivers = new Dictionary<string, GimmickReceiver>();

        /// <summary>残しておきたい変化があったとき</summary>
        public event Action Changed;

        /// <summary>今のシーンに置いてある仕掛けを集める。始まったときに 1 回作る</summary>
        public GimmickSaver()
        {
            foreach (GimmickSwitch s in Object.FindObjectsByType<GimmickSwitch>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!s.StaysOn) continue;
                switches[KeyOf(s)] = s;
                s.Changed += _ => Changed?.Invoke();
            }
            foreach (GimmickReceiver r in Object.FindObjectsByType<GimmickReceiver>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (r.StaysActive) receivers[KeyOf(r)] = r;
            }
        }

        public void Capture(SaveData data)
        {
            foreach (KeyValuePair<string, GimmickSwitch> pair in switches)
            {
                if (pair.Value != null && pair.Value.IsOn) data.solvedGimmicks.Add(pair.Key);
            }
            foreach (KeyValuePair<string, GimmickReceiver> pair in receivers)
            {
                if (pair.Value != null && pair.Value.IsActive) data.solvedGimmicks.Add(pair.Key);
            }
        }

        public void Restore(SaveData data)
        {
            HashSet<string> solved = new HashSet<string>(data.solvedGimmicks);
            foreach (KeyValuePair<string, GimmickSwitch> pair in switches)
            {
                bool isCleared = pair.Value is DungeonClearedSwitch dungeon && data.clearedDungeons.Contains(dungeon.Scene);
                if (isCleared || solved.Contains(pair.Key)) pair.Value.RestoreOn();
            }
            // 動く側だけを後から置き直しても、スイッチが全部入っていれば動いたあとになる
            foreach (KeyValuePair<string, GimmickReceiver> pair in receivers) pair.Value.Restore(solved.Contains(pair.Key));
        }

        /// <summary>種類と、置いた場所（cm）で見分ける。場所を動かした仕掛けは、まだ解いていないことになる</summary>
        static string KeyOf(Component gimmick)
        {
            Vector3 position = gimmick.transform.position;
            return $"{gimmick.GetType().Name}_{Mathf.RoundToInt(position.x * 100f)}_{Mathf.RoundToInt(position.y * 100f)}_{Mathf.RoundToInt(position.z * 100f)}";
        }
    }
}
