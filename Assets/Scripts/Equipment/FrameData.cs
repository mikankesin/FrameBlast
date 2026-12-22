using UnityEngine;

namespace FrameBlast.Equipment
{
    /// <summary>
    /// 装備した写真を入れるフレーム。還元率が高いほど、写真のモンスターの力をよく引き出せる。
    /// 1 つのフレームは 1 枚の写真にだけ使える。
    /// </summary>
    [CreateAssetMenu(fileName = "Frame", menuName = "FrameBlast/フレーム")]
    public class FrameData : ScriptableObject
    {
        [Tooltip("識別用の名前。セーブに残るので、一度決めたら変えない")]
        [SerializeField] string id;
        [Tooltip("画面に出す名前")]
        [SerializeField] string displayName;
        [Tooltip("還元率。モンスターのステータスを、どれだけ自分の力にできるか（1 = 100%）")]
        [SerializeField, Range(0f, 2f)] float rate = 0.7f;
        [Tooltip("装備画面での、フレームの色")]
        [SerializeField] Color color = Color.white;

        public string Id => id;
        public string DisplayName => displayName;
        public float Rate => rate;
        public Color Color => color;
    }
}
