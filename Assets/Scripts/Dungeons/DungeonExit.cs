using UnityEngine;
using FrameBlast.Audio;
using FrameBlast.Player;
using FrameBlast.Saving;
using FrameBlast.UI;

namespace FrameBlast.Dungeons
{
    /// <summary>ダンジョンの出口の光。入ると、手に入れたものをセーブして、ロード画面を出してワールドに戻る</summary>
    [RequireComponent(typeof(BoxCollider))]
    public class DungeonExit : MonoBehaviour
    {
        [Tooltip("ダンジョンの一覧。戻るシーンが書いてある")]
        [SerializeField] DungeonList dungeons;
        [SerializeField] LoadingScreen loadingScreenPrefab;
        [SerializeField] SoundData sound;

        bool isLeaving;
        /// <summary>セーブできないことを、もう知らせたか</summary>
        bool hasWarned;

        void OnTriggerEnter(Collider other)
        {
            if (isLeaving || PlayerDefeat.InProgress || !other.TryGetComponent(out PlayerMovement player)) return;
            if (GameSaver.Current != null && !GameSaver.Current.Finish() && !hasWarned)
            {
                // 失敗は画面に出る（SaveNoticeView）。もう一度入ったら、セーブしないで戻る
                hasWarned = true;
                return;
            }
            isLeaving = true;
            // 暗くなるまでの間に、光の向こうへ歩いていかないようにする
            player.enabled = false;
            SoundPlayer.PlayAt(sound, transform.position);
            GameSaver.ContinueQuietly();
            Instantiate(loadingScreenPrefab).Load(dungeons.WorldScene);
        }
    }
}
