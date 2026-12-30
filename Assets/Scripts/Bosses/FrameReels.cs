using UnityEngine;

namespace FrameBlast.Bosses
{
    /// <summary>
    /// 【思い出の守り人】額縁に付いたフィルムのリール。
    /// ふだんはゆっくり回り、「動き」の思い出をまとうと速く回る。「止まる」の思い出の間は止まる。
    /// </summary>
    [RequireComponent(typeof(FrameArmor))]
    public class FrameReels : MonoBehaviour
    {
        [SerializeField] Transform[] reels = new Transform[0];
        [Tooltip("回す軸（リールから見た向き）")]
        [SerializeField] Vector3 axis = Vector3.forward;
        [Tooltip("ふだんの速さ（度/秒）")]
        [SerializeField, Min(0f)] float calmSpeed = 24f;
        [Tooltip("「動き」の思い出をまとっている間の速さ（度/秒）")]
        [SerializeField, Min(0f)] float fastSpeed = 260f;
        [Tooltip("速さの変わり方（度/秒²）")]
        [SerializeField, Min(1f)] float acceleration = 220f;

        FrameArmor armor;
        float speed;

        void Awake()
        {
            armor = GetComponent<FrameArmor>();
        }

        void Update()
        {
            speed = Mathf.MoveTowards(speed, TargetSpeed(), acceleration * Time.deltaTime);
            for (int i = 0; i < reels.Length; i++)
                reels[i].Rotate(axis, speed * (i % 2 == 0 ? 1f : -1f) * Time.deltaTime, Space.Self);
        }

        float TargetSpeed()
        {
            if (armor.IsDown || armor.Seal == FrameSeal.Still) return 0f;
            return armor.Seal == FrameSeal.Motion ? fastSpeed : calmSpeed;
        }
    }
}
