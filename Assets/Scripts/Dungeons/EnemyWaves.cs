using FrameBlast.Audio;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using UnityEngine;

namespace FrameBlast.Dungeons
{
    /// <summary>
    /// 敵を、組ごとに順番に出す。前の組が全部いなくなると、次の組が現れて、すぐに向かってくる。
    /// 1 つ目の組は、始めからいる。敵はシーンに置いておき、出番まで隠す。
    /// </summary>
    public class EnemyWaves : MonoBehaviour
    {
        [SerializeField] EnemyWave[] waves = new EnemyWave[0];
        [Tooltip("前の組がいなくなってから、次の組が出てくるまでの時間（秒）")]
        [SerializeField, Min(0f)] float interval = 1.5f;
        [Tooltip("出てくる場所に出すエフェクト")]
        [SerializeField] OneShotEffect appearEffect;
        [SerializeField] SoundData appearSound;

        int current;
        float nextTime = float.PositiveInfinity;

        void Awake()
        {
            for (int i = 1; i < waves.Length; i++)
                foreach (EnemyBrain enemy in waves[i].Enemies) enemy.gameObject.SetActive(false);
        }

        /// <summary>全部倒したあとの状態にする（続きから始めるとき）</summary>
        public void Clear()
        {
            enabled = false;
            foreach (EnemyWave wave in waves)
                foreach (EnemyBrain enemy in wave.Enemies)
                    if (enemy != null) Destroy(enemy.gameObject);
        }

        void Update()
        {
            if (current >= waves.Length - 1 || !waves[current].IsGone) return;
            if (float.IsPositiveInfinity(nextTime)) nextTime = Time.time + interval;
            if (Time.time < nextTime) return;

            nextTime = float.PositiveInfinity;
            current++;
            foreach (EnemyBrain enemy in waves[current].Enemies)
            {
                enemy.gameObject.SetActive(true);
                enemy.Alert();
                EffectPlayer.PlayAt(appearEffect, enemy.transform.position, Quaternion.identity);
                SoundPlayer.PlayAt(appearSound, enemy.transform.position);
            }
        }
    }
}
