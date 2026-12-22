using FrameBlast.Combat;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>体力が 0 になったら、コインを出す。コインは自動でプレイヤーに集まる。敵のプレハブに付ける</summary>
    [RequireComponent(typeof(Health), typeof(CombatTarget))]
    public class MoneyDropper : MonoBehaviour
    {
        [SerializeField] MoneyBurst burstPrefab;
        [Tooltip("もらえるコインの範囲（少ない数、多い数）")]
        [SerializeField] Vector2Int amount = new Vector2Int(8, 12);

        Health health;
        CombatTarget target;

        void Awake()
        {
            health = GetComponent<Health>();
            target = GetComponent<CombatTarget>();
        }

        void OnEnable()
        {
            health.Died += Drop;
        }

        void OnDisable()
        {
            health.Died -= Drop;
        }

        void Drop()
        {
            PlayerHitReceiver player = PlayerHitReceiver.Current;
            if (player == null || !player.TryGetComponent(out PlayerWallet wallet)) return;

            MoneyBurst burst = Instantiate(burstPrefab, target.AimPoint, Quaternion.identity);
            burst.Play(Random.Range(amount.x, amount.y + 1), transform.position.y, player, wallet);
        }
    }
}
