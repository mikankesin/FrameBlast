using System.Collections;
using UnityEngine;
using FrameBlast.Player;
using FrameBlast.Saving;
using FrameBlast.Story;
using FrameBlast.Travel;

namespace FrameBlast.Guides
{
    /// <summary>
    /// 村の目印をまだ撮っていないとき、撮ると地図から移動できるようになることを、村で案内する。
    /// 村に着くまでの操作の案内（WayHints）が終わってから出す。撮らずに村を出たら、次に来たときも出す。
    /// </summary>
    public class VillageHints : MonoBehaviour
    {
        [Tooltip("村の目印")]
        [SerializeField] TravelPoint village;
        [Tooltip("案内の全部（画面と、出す場所）。ふだんは切っておく")]
        [SerializeField] GameObject hints;
        [Tooltip("目印を撮るところの案内")]
        [SerializeField] GuideZone photoZone;
        [Tooltip("撮ったあとの、地図の案内。目印を撮るまで出さない")]
        [SerializeField] GuideZone mapZone;
        [Tooltip("前の案内が消えてから、出し始めるまでの時間（秒）")]
        [SerializeField, Min(0f)] float startDelay = 1.2f;
        [Tooltip("全部終わってから、消えるまで待つ時間（秒）")]
        [SerializeField, Min(0f)] float endDelay = 1f;

        void Awake()
        {
            hints.SetActive(false);
            photoZone.gameObject.SetActive(false);
            mapZone.gameObject.SetActive(false);
        }

        IEnumerator Start()
        {
            // セーブを読んで、始まりの場面が始まるのを待つ
            yield return null;
            // 場面の間はプレイヤーが止めてあり、記録を調べられないので、終わってから調べる
            while (Cutscene.InProgress || PlayerHitReceiver.Current == null) yield return null;
            TravelLog log = PlayerHitReceiver.Current.GetComponent<TravelLog>();
            if (log == null || log.CanTravel(village)) yield break;
            while (GameSaver.Current != null && GameSaver.Current.IsHinting) yield return null;
            yield return new WaitForSeconds(startDelay);

            hints.SetActive(true);
            // 道の途中でもう撮っていたら、地図の案内だけを出す
            if (!log.CanTravel(village)) yield return Show(photoZone);
            yield return Show(mapZone);
            yield return new WaitForSeconds(endDelay);
            hints.SetActive(false);
        }

        /// <summary>zone の案内を出して、終わるまで待つ</summary>
        IEnumerator Show(GuideZone zone)
        {
            zone.gameObject.SetActive(true);
            while (zone.Current != null) yield return null;
            zone.gameObject.SetActive(false);
        }
    }
}
