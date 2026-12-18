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

        public string Id => id;
        public string DisplayName => displayName;
        public SubjectKind Kind => kind;
        public Element Element => element;
    }
}
