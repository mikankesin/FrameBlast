using System.Collections.Generic;
using FrameBlast.Combat;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.CameraSkills
{
    /// <summary>
    /// カメラスキルの土台。プレハブに付け、PlayerCameraSkills が、付けている間だけ出しておく。
    /// 撮るとき・撮れたとき・撃つときのうち、要るところだけを継承して作る。
    /// </summary>
    public abstract class CameraSkill : MonoBehaviour
    {
        /// <summary>このスキルを付けているプレイヤー</summary>
        protected PlayerCameraSkills Owner { get; private set; }
        /// <summary>Lv で変わる強さ。何の数かは、スキルごとに決める</summary>
        protected float Strength { get; private set; }

        public void Equip(PlayerCameraSkills owner, float strength)
        {
            Owner = owner;
            Strength = strength;
            OnEquip();
        }

        /// <summary>付けたとき</summary>
        protected virtual void OnEquip() { }

        /// <summary>今撮ったときの、写りの良さの倍率</summary>
        public virtual float QualityScale => 1f;
        /// <summary>次に撮れるまでの時間の倍率</summary>
        public virtual float ShutterScale => 1f;
        /// <summary>今撮ると働くことを、ファインダーに短く出す言葉。なければ null</summary>
        public virtual string FinderNote(PhotoPreview preview) => null;
        /// <summary>写真が撮れたとき。手札に入る前に呼ばれる</summary>
        public virtual void OnTaken(Photo photo, PhotoSubject subject, IReadOnlyList<PhotoSubject> exposed) { }
        /// <summary>photo を撃つときの、威力の倍率</summary>
        public virtual float DamageScale(Photo photo) => 1f;
        /// <summary>写真 1 枚が、弾になって飛び出したとき</summary>
        public virtual void OnLaunched(PhotoShot shot) { }

        /// <summary>subject が、まだ戦える敵なら、それを返す。そうでなければ null</summary>
        protected static CombatTarget EnemyOf(PhotoSubject subject)
        {
            if (subject == null || subject.Data.Kind != SubjectKind.Monster) return null;
            CombatTarget enemy = subject.GetComponentInParent<CombatTarget>();
            return IsAlive(enemy) ? enemy : null;
        }

        protected static bool IsAlive(CombatTarget enemy) => enemy != null && enemy.isActiveAndEnabled && !enemy.Health.IsDead;
    }
}
