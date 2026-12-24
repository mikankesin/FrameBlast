using UnityEngine;

namespace FrameBlast.Effects
{
    /// <summary>
    /// 撃つ前の「溜め」。口元などの子に、消した状態で置いておく。
    /// 弾が出るまでの時間に合わせて玉が育つので、いつ撃ってくるかを見て分かる。
    /// </summary>
    public class ChargeEffect : MonoBehaviour
    {
        [Tooltip("だんだん大きくなる玉。大きさは、溜め終わったときのものにしておく")]
        [SerializeField] Transform orb;
        [Tooltip("時間（0〜1）ごとの、玉の大きさの割合")]
        [SerializeField] AnimationCurve growth = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        ParticleSystem[] particles;
        Vector3 fullSize;
        float duration;
        float age;

        void Awake()
        {
            particles = GetComponentsInChildren<ParticleSystem>(true);
            if (orb != null) fullSize = orb.localScale;
        }

        /// <summary>始める。seconds 秒で溜め終わる</summary>
        public void Play(float seconds)
        {
            // 消した状態で置くので、最初に表示したときに Awake が動く
            gameObject.SetActive(true);
            duration = Mathf.Max(0.01f, seconds);
            age = 0f;
            Grow();
            foreach (ParticleSystem particle in particles)
            {
                particle.Clear(false);
                particle.Play(false);
            }
        }

        /// <summary>消す（撃った・ひるんだ）</summary>
        public void Stop()
        {
            gameObject.SetActive(false);
        }

        void Update()
        {
            age += Time.deltaTime;
            Grow();
        }

        void Grow()
        {
            if (orb != null) orb.localScale = fullSize * growth.Evaluate(Mathf.Clamp01(age / duration));
        }
    }
}
