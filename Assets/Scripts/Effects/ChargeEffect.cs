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
        Vector3? aimPoint;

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

        /// <summary>
        /// 撃つ相手の方へ向ける。矢や針のように細長い玉の先が、飛んでいく方を指す。
        /// 呼ばなければ、置いた向きのまま
        /// </summary>
        public void AimAt(Vector3 point)
        {
            aimPoint = point;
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

        // 骨の子に置くので、アニメーションが骨を動かしたあとで向きを決める
        void LateUpdate()
        {
            if (!aimPoint.HasValue) return;
            Vector3 direction = aimPoint.Value - transform.position;
            if (direction.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(direction);
        }

        void Grow()
        {
            if (orb != null) orb.localScale = fullSize * growth.Evaluate(Mathf.Clamp01(age / duration));
        }
    }
}
