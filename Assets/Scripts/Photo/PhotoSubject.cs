using System;
using System.Collections.Generic;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Photography
{
    /// <summary>
    /// 写真に撮れるものの目印。モンスター・攻撃・環境のどれにも付ける。
    /// ・何かは SubjectData で決める
    /// ・写っている大きさは、この下の Renderer をまとめた範囲で測る
    /// ・モンスターの部位は、子に置いた PhotoSubjectPart で決める
    /// 有効な間だけ撮れる（攻撃なら、攻撃が出ている間だけ有効にする）。
    /// </summary>
    public class PhotoSubject : MonoBehaviour
    {
        static readonly List<PhotoSubject> active = new List<PhotoSubject>();

        /// <summary>今シーンにある、撮れる被写体の一覧</summary>
        public static IReadOnlyList<PhotoSubject> Active => active;

        [Tooltip("この被写体が何か（種類・属性）")]
        [SerializeField] SubjectData data;

        Renderer[] renderers;
        PhotoSubjectPart[] parts;
        IPhotoMotion motion;
        IPhotoQualityBoost boost;
        IAttackMoment attack;

        /// <summary>これを主役にした写真が撮れたとき（撮ると反応する仕掛けに使う）</summary>
        public event Action<Photo> Taken;
        /// <summary>写真に写ったとき。主役でなくても、写っていれば呼ぶ（写ったもの全部に働く、カメラの能力に使う）</summary>
        public event Action<Photo> Exposed;

        public SubjectData Data => data;

        /// <summary>今の動き。動かないもの・止まっているものは None</summary>
        public PhotoMotion Motion => motion != null ? motion.CurrentMotion : PhotoMotion.None;

        /// <summary>今、攻撃している瞬間か</summary>
        public bool IsAttacking => attack != null && attack.IsAttacking;

        /// <summary>今の状態で part を撮ったときの、写りの良さの倍率</summary>
        public float QualityScale(BodyPart part) => boost != null ? boost.PhotoQualityScale(part) : 1f;

        /// <summary>物のふりをしているか（宝箱のふりをしたミミック）。撮れるが、正体が分かるので、ファインダーには何も出さない</summary>
        public bool IsDisguised { get; set; }

        /// <summary>モンスターの部位の目印（子オブジェクトに置いたもの）</summary>
        public IReadOnlyList<PhotoSubjectPart> Parts => parts;

        void Awake()
        {
            // 撃つ前の溜めは体ではないので、写っている大きさに入れない
            renderers = Array.FindAll(GetComponentsInChildren<Renderer>(true), r => r.GetComponentInParent<ChargeEffect>(true) == null);
            parts = GetComponentsInChildren<PhotoSubjectPart>(true);
            motion = GetComponentInParent<IPhotoMotion>(true);
            boost = GetComponent<IPhotoQualityBoost>();
            attack = GetComponentInParent<IAttackMoment>(true);
        }

        /// <summary>写真に撮られたことを知らせる（PhotoCamera から呼ぶ）</summary>
        public void NotifyTaken(Photo photo) => Taken?.Invoke(photo);

        /// <summary>写真に写ったことを知らせる（PhotoCamera から呼ぶ）</summary>
        public void NotifyExposed(Photo photo) => Exposed?.Invoke(photo);

        void OnEnable()
        {
            if (!active.Contains(this)) active.Add(this);
        }

        void OnDisable()
        {
            active.Remove(this);
        }

        /// <summary>見えている Renderer をまとめた、ワールド空間の範囲。表示されていなければ false</summary>
        public bool TryGetWorldBounds(out Bounds bounds)
        {
            bounds = default;
            bool found = false;
            foreach (Renderer r in renderers)
            {
                if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                if (found) bounds.Encapsulate(r.bounds);
                else { bounds = r.bounds; found = true; }
            }
            return found;
        }

        /// <summary>この Collider がこの被写体の一部か（さえぎっているかの判定に使う）</summary>
        public bool Owns(Collider other)
        {
            return other != null && other.GetComponentInParent<PhotoSubject>() == this;
        }
    }
}
