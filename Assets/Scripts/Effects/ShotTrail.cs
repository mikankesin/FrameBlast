using UnityEngine;

namespace FrameBlast.Effects
{
    /// <summary>
    /// 弾が引く尾（炎・火の粉・煙・光の線）。弾の子に置く。
    /// 弾が消えるときに切り離すと、新しく出すのをやめ、残った分が自然に消えてから片付く。
    /// </summary>
    public class ShotTrail : MonoBehaviour
    {
        [Tooltip("切り離してから片付けるまでの時間（秒）。いちばん長く残る粒子より長くする")]
        [SerializeField, Min(0f)] float lingerTime = 1f;
        [Tooltip("弾と一緒に、すぐ消すもの（弾を包む光など）")]
        [SerializeField] GameObject[] removeWithShot = new GameObject[0];

        /// <summary>弾から切り離す</summary>
        public void Detach()
        {
            transform.SetParent(null, true);
            foreach (GameObject item in removeWithShot)
                if (item != null) item.SetActive(false);
            foreach (ParticleSystem particle in GetComponentsInChildren<ParticleSystem>())
                particle.Stop(false, ParticleSystemStopBehavior.StopEmitting);
            foreach (TrailRenderer line in GetComponentsInChildren<TrailRenderer>())
                line.emitting = false;
            Destroy(gameObject, lingerTime);
        }
    }
}
