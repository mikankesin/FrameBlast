using System.Collections;
using FrameBlast.Player;
using FrameBlast.Saving;
using FrameBlast.Story;
using UnityEngine;

namespace FrameBlast.Guides
{
    /// <summary>
    /// 村の練習用のかかしのそばで、「左右から撮って、まとめて撃つ」を案内する。
    /// やらなくてもよい。離れると消え、また近づくと続きが出る。最後までやったら、もう出さない。
    /// </summary>
    public class PracticeHints : MonoBehaviour
    {
        const string SeenId = "practice";

        [Tooltip("案内の全部（画面と、出す場所）。ふだんは切っておく")]
        [SerializeField] GameObject hints;
        [Tooltip("順番に出す案内")]
        [SerializeField] GuideZone[] zones = new GuideZone[0];
        [Tooltip("かかしからこの距離に入ったら出す（m）")]
        [SerializeField, Min(0.1f)] float showDistance = 9f;
        [Tooltip("かかしからこの距離より離れたら消す（m）")]
        [SerializeField, Min(0.1f)] float hideDistance = 13f;
        [Tooltip("最後の案内が終わってから、消えるまで待つ時間（秒）")]
        [SerializeField, Min(0f)] float endDelay = 1f;

        void Awake()
        {
            hints.SetActive(false);
            foreach (GuideZone zone in zones) zone.gameObject.SetActive(false);
        }

        IEnumerator Start()
        {
            // セーブを読むのを待つ
            yield return null;
            if (GameSaver.Current != null && GameSaver.Current.HasSeen(SeenId)) yield break;

            foreach (GuideZone zone in zones)
            {
                zone.gameObject.SetActive(true);
                while (zone.Current != null)
                {
                    bool visible = CanShow(hints.activeSelf ? hideDistance : showDistance);
                    if (hints.activeSelf != visible) hints.SetActive(visible);
                    yield return null;
                }
                zone.gameObject.SetActive(false);
            }
            if (GameSaver.Current != null) GameSaver.Current.MarkSeen(SeenId);
            yield return new WaitForSeconds(endDelay);
            hints.SetActive(false);
        }

        /// <summary>村に着くまでの操作の案内が終わっていて、プレイヤーが近くにいるか</summary>
        bool CanShow(float distance)
        {
            if (Cutscene.InProgress || PlayerHitReceiver.Current == null) return false;
            if (GameSaver.Current != null && GameSaver.Current.IsHinting) return false;
            return (PlayerHitReceiver.Current.transform.position - transform.position).sqrMagnitude < distance * distance;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.85f, 0.4f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, showDistance);
        }
    }
}
