using System.Collections;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>練習用の的。倒れても、しばらくすると体力が戻って起き上がる</summary>
    [RequireComponent(typeof(Health))]
    public class TrainingDummy : MonoBehaviour
    {
        [Tooltip("倒れてから起き上がるまでの時間（秒）")]
        [SerializeField, Min(0f)] float reviveDelay = 2f;

        Health health;

        void Awake()
        {
            health = GetComponent<Health>();
        }

        void OnEnable()
        {
            health.Died += OnDied;
        }

        void OnDisable()
        {
            health.Died -= OnDied;
        }

        void OnDied()
        {
            Debug.Log($"[Dummy] {name} が倒れました。{reviveDelay} 秒で起き上がります");
            StartCoroutine(Revive());
        }

        IEnumerator Revive()
        {
            yield return new WaitForSeconds(reviveDelay);
            health.Restore();
        }
    }
}
