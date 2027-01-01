using System.Collections.Generic;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Enemies
{
    /// <summary>
    /// 分身。自分から分身（EnemyClone）が分かれて、相手を囲む。分身は攻撃してこない。
    /// 本体がひるむ・倒れる・動けなくなると、分身もみんな消える。残っている間は、もう分かれない。
    /// </summary>
    public class EnemySplitAttack : EnemyAttack
    {
        [Header("分身")]
        [SerializeField] EnemyClone clone;
        [SerializeField, Min(1)] int count = 2;
        [Tooltip("分かれる時間（始まってからの秒）")]
        [SerializeField, Min(0f)] float splitTime = 0.5f;
        [Tooltip("分身が残る時間（秒）")]
        [SerializeField, Min(1f)] float lifetime = 14f;

        readonly List<EnemyClone> clones = new List<EnemyClone>();
        EnemyBrain brain;
        bool hasSplit;

        void Awake() => brain = GetComponent<EnemyBrain>();

        void OnEnable() => brain.StateChanged += OnStateChanged;

        void OnDisable()
        {
            brain.StateChanged -= OnStateChanged;
            // シーンが閉じるときは、エフェクトを出さない
            if (gameObject.scene.isLoaded) PopAll();
        }

        void Update()
        {
            clones.RemoveAll(c => c == null);
            IsSuppressed = clones.Count > 0;
        }

        protected override void OnBegin() => hasSplit = false;

        protected override void OnTick(PlayerHitReceiver target)
        {
            if (hasSplit || Elapsed < splitTime || target == null) return;
            hasSplit = true;
            // 本体と分身で、相手のまわりを等しく分ける
            for (int i = 1; i <= count; i++)
            {
                EnemyClone made = Instantiate(clone, transform.position, transform.rotation);
                made.Follow(brain, 360f * i / (count + 1), lifetime);
                clones.Add(made);
            }
        }

        void OnStateChanged(EnemyState state)
        {
            switch (state)
            {
                case EnemyState.Attack:
                    foreach (EnemyClone made in clones) if (made != null) made.PretendAttack();
                    break;
                case EnemyState.Flinch:
                case EnemyState.Down:
                case EnemyState.Immobilized:
                case EnemyState.Return:
                case EnemyState.Dead:
                    PopAll();
                    break;
            }
        }

        void PopAll()
        {
            foreach (EnemyClone made in clones) if (made != null) made.Pop();
            clones.Clear();
        }
    }
}
