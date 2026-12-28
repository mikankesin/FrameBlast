using FrameBlast.Effects;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>
    /// 今の状態（水びたし・燃焼・凍結など）を、体のエフェクトで見せる。CombatTarget と同じところに付ける。
    /// エフェクトは、初めて必要になったときに作って、あとは使い回す。
    /// </summary>
    [RequireComponent(typeof(CombatTarget), typeof(ElementStatus))]
    public class ConditionVisuals : MonoBehaviour
    {
        /// <summary>エフェクトを作るときに合わせた体の大きさ（m）</summary>
        const float DesignRadius = 0.5f;
        const float DesignHeight = 1.2f;

        [SerializeField] ConditionEffectSet effects;

        CombatTarget target;
        Health health;
        ElementStatus status;
        Collider body;
        LoopEffect[] playing;

        void Awake()
        {
            target = GetComponent<CombatTarget>();
            health = GetComponent<Health>();
            status = GetComponent<ElementStatus>();
            body = GetComponent<Collider>();
            playing = new LoopEffect[effects.Entries.Count];
        }

        void OnEnable()
        {
            status.ConditionChanged += OnConditionChanged;
            health.Died += StopAll;
        }

        void OnDisable()
        {
            status.ConditionChanged -= OnConditionChanged;
            health.Died -= StopAll;
        }

        void OnConditionChanged(ElementCondition previous, ElementCondition next)
        {
            // 倒れたあとは出さない
            if (health.IsDead || !target.enabled) return;
            for (int i = 0; i < playing.Length; i++)
            {
                ConditionEffect entry = effects.Entries[i];
                if ((next & entry.condition) != 0)
                {
                    if (playing[i] == null) playing[i] = Create(entry);
                    playing[i].Play();
                }
                else if (playing[i] != null) playing[i].Stop();
            }
        }

        /// <summary>出ているものを全部止める（倒れたとき）</summary>
        public void StopAll()
        {
            foreach (LoopEffect effect in playing)
            {
                if (effect != null) effect.Stop();
            }
        }

        bool TryFindHead(out Transform head)
        {
            head = null;
            foreach (PhotoSubjectPart part in GetComponentsInChildren<PhotoSubjectPart>(true))
                if (part.Part == BodyPart.Head) head = part.transform;
            return head != null;
        }

        /// <summary>体の大きさに合わせて作る</summary>
        LoopEffect Create(ConditionEffect entry)
        {
            if (entry.atHead && TryFindHead(out Transform head))
            {
                LoopEffect mark = Instantiate(entry.effect, head.position, transform.rotation, head);
                Vector3 headScale = head.lossyScale;
                mark.transform.localScale = new Vector3(1f / headScale.x, 1f / headScale.y, 1f / headScale.z);
                return mark;
            }

            Bounds bounds = body.bounds;
            Vector3 position = bounds.center;
            if (entry.atFeet) position.y = bounds.min.y;
            float width = (bounds.extents.x + bounds.extents.z) * 0.5f / DesignRadius;
            float height = bounds.size.y / DesignHeight;

            LoopEffect effect = Instantiate(entry.effect, position, transform.rotation, transform);
            Vector3 parentScale = transform.lossyScale;
            effect.transform.localScale = new Vector3(width / parentScale.x, height / parentScale.y, width / parentScale.z);
            return effect;
        }
    }
}
