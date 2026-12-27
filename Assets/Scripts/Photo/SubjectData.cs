using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>
    /// 被写体の情報（何か・種類・属性）。シーンの PhotoSubject から参照する。
    /// 同じモンスターが何体いても、データは 1 つを共有する。
    /// </summary>
    [CreateAssetMenu(fileName = "Subject", menuName = "FrameBlast/被写体データ")]
    public class SubjectData : ScriptableObject
    {
        [Tooltip("識別用の名前。セーブやアルバムに残るので、一度決めたら変えない")]
        [SerializeField] string id;
        [Tooltip("画面に出す名前")]
        [SerializeField] string displayName;
        [Tooltip("被写体の種類")]
        [SerializeField] SubjectKind kind = SubjectKind.Environment;
        [Tooltip("被写体の属性")]
        [SerializeField] Element element = Element.None;

        [Header("撃ったとき")]
        [Tooltip("写真を撃ったときの基本の威力。写りの良さで 0.5〜1.5 倍になる")]
        [SerializeField, Min(0f)] float power = 10f;
        [Tooltip("攻撃の写真のとき、コピーして撃つ弾。空なら写真の弾で撃つ")]
        [SerializeField] Projectile copiedAttack;
        [Tooltip("撃つと、ボスの守りを割るか（ボスが投げた岩など）")]
        [SerializeField] bool breaksArmor;

        [Header("装備したとき（モンスターのみ）")]
        [Tooltip("写真を装備したときに上がる攻撃（0.2 = +20%）。写りの良さとフレームの還元率をかける")]
        [SerializeField, Min(0f)] float equipAttack;
        [Tooltip("写真を装備したときに上がる速さ（0.1 = +10%）。写りの良さとフレームの還元率をかける")]
        [SerializeField, Min(0f)] float equipSpeed;

        [Header("売ったとき")]
        [Tooltip("写真を売ったときの値段（コイン）。写りの良さで 0.5〜1.5 倍になる。0 なら売れない")]
        [SerializeField, Min(0)] int sellPrice;

        public string Id => id;
        public string DisplayName => displayName;
        public SubjectKind Kind => kind;
        public Element Element => element;
        public float Power => power;
        public Projectile CopiedAttack => copiedAttack;
        public bool BreaksArmor => breaksArmor;
        public float EquipAttack => equipAttack;
        public float EquipSpeed => equipSpeed;
        public int SellPrice => sellPrice;
    }
}
