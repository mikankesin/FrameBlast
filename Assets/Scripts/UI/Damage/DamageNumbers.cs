using System.Collections.Generic;
using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>
    /// 敵に当てたダメージを、敵の体の上に数字で出す。色は属性（反応なら、混ざって生まれた色）、大きさは一撃の強さで変わる。
    /// 一度作った数字は使い回す。
    /// </summary>
    public class DamageNumbers : MonoBehaviour
    {
        /// <summary>同じ敵に続けて当てたときに、数字が重ならないようにずらす場所。空いているところを前から使う（1920×1080 の画面で）</summary>
        static readonly Vector2[] Spread =
        {
            new Vector2(0f, 0f), new Vector2(72f, 26f), new Vector2(-72f, 26f),
            new Vector2(40f, 74f), new Vector2(-40f, 74f), new Vector2(104f, 88f), new Vector2(-104f, 88f),
            new Vector2(76f, -40f), new Vector2(-76f, -40f), new Vector2(0f, 128f),
        };

        [SerializeField] DamageNumberView numberPrefab;
        [Tooltip("空なら Camera.main")]
        [SerializeField] Camera viewCamera;

        [Header("出す場所")]
        [Tooltip("体の中心から頭までの、どの高さに出すか（0 で中心、1 で頭）")]
        [SerializeField, Range(0f, 1f)] float bodyHeight = 0.45f;
        [Tooltip("この距離より遠い敵には出さない（m）")]
        [SerializeField, Min(1f)] float maxDistance = 45f;
        [Tooltip("いちばん遠いときの大きさの倍率")]
        [SerializeField, Range(0.1f, 1f)] float farScale = 0.65f;
        [Tooltip("同時に出す数。超えたら、古いものから消す")]
        [SerializeField, Min(1)] int maxCount = 24;

        [Header("色")]
        [Tooltip("属性の色を、どれだけ白に寄せるか。草や敵の体と重なっても読めるようにする")]
        [SerializeField, Range(0f, 1f)] float brighten = 0.25f;
        [Tooltip("守られて減ったときに混ぜる色")]
        [SerializeField] Color weakTint = new Color(0.55f, 0.58f, 0.65f);

        [Header("大きさ")]
        [Tooltip("1 回で、最大の体力のこの割合を減らしたら、強い一撃とみなす。とどめと、属性の反応で増えたときも強い一撃にする")]
        [SerializeField, Range(0f, 1f)] float strongRatio = 0.3f;
        [SerializeField, Min(0.1f)] float strongScale = 1.4f;
        [Tooltip("守られて減ったとき")]
        [SerializeField, Min(0.1f)] float weakScale = 0.75f;
        [Tooltip("燃えているときのように、少しずつ減ったとき")]
        [SerializeField, Min(0.1f)] float overTimeScale = 0.8f;

        readonly List<DamageNumberView> playing = new List<DamageNumberView>();
        readonly Stack<DamageNumberView> idle = new Stack<DamageNumberView>();

        /// <summary>今出ている数字の数</summary>
        public int PlayingCount => playing.Count;

        void OnEnable() => CombatTarget.DamageTaken += OnDamageTaken;

        void OnDisable()
        {
            CombatTarget.DamageTaken -= OnDamageTaken;
            for (int i = playing.Count - 1; i >= 0; i--) Recycle(i);
        }

        void LateUpdate()
        {
            Camera cam = ViewCamera;
            for (int i = playing.Count - 1; i >= 0; i--)
            {
                if (playing[i].IsFinished) Recycle(i);
                else playing[i].Follow(cam, maxDistance, farScale);
            }
        }

        Camera ViewCamera => viewCamera != null ? viewCamera : Camera.main;

        void OnDamageTaken(DamageReport report)
        {
            Camera cam = ViewCamera;
            if (cam == null || report.Amount <= 0f) return;
            Bounds bounds = report.Target.GetBounds();
            Vector3 point = bounds.center + Vector3.up * (bounds.extents.y * bodyHeight);
            if ((point - cam.transform.position).sqrMagnitude > maxDistance * maxDistance) return;

            if (playing.Count >= maxCount) Recycle(0);
            int slot = FreeSlot(report.Target);
            DamageNumberView view = idle.Count > 0 ? idle.Pop() : Instantiate(numberPrefab, transform);
            playing.Add(view);

            int amount = Mathf.Max(1, Mathf.RoundToInt(report.Amount));
            Color color = Color.Lerp(report.Reaction != null ? report.Reaction.Color : ElementColors.For(report.Element), Color.white, brighten);
            float size = 1f;
            bool hops = true;
            if (report.IsOverTime)
            {
                size = overTimeScale;
                hops = false;
            }
            else if (report.Multiplier < 0.99f)
            {
                size = weakScale;
                hops = false;
                color = Color.Lerp(color, weakTint, 0.6f);
            }
            else if (IsStrong(report)) size = strongScale;

            view.Target = report.Target;
            view.Slot = slot;
            view.Play(point, Spread[slot], amount, color, size, hops);
            view.Follow(cam, maxDistance, farScale);
        }

        bool IsStrong(in DamageReport report)
        {
            Health health = report.Target.Health;
            return report.Multiplier > 1.01f || health.IsDead || report.Amount >= health.Max * strongRatio;
        }

        /// <summary>この敵の数字が、まだ使っていない場所。全部使っていたら、前から順に重ねる</summary>
        int FreeSlot(CombatTarget target)
        {
            int used = 0;
            int count = 0;
            foreach (DamageNumberView view in playing)
            {
                if (view.Target != target) continue;
                used |= 1 << view.Slot;
                count++;
            }
            for (int i = 0; i < Spread.Length; i++)
            {
                if ((used & 1 << i) == 0) return i;
            }
            return count % Spread.Length;
        }

        void Recycle(int index)
        {
            DamageNumberView view = playing[index];
            playing.RemoveAt(index);
            // シーンが終わるときは、先に消えていることがある
            if (view == null) return;
            view.Stop();
            idle.Push(view);
        }
    }
}
