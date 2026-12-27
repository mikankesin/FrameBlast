using System.Collections;
using TMPro;
using UnityEngine;
using FrameBlast.Dungeons;

namespace FrameBlast.UI
{
    /// <summary>ダンジョンに入ったときに、名前を出す。ロード画面が消えるのを待ってから出し、しばらくすると消える</summary>
    public class StageTitleView : MonoBehaviour
    {
        [SerializeField] DungeonList dungeons;
        [SerializeField] CanvasGroup group;
        [SerializeField] TMP_Text headingLabel;
        [SerializeField] TMP_Text titleLabel;
        [Header("時間（秒）")]
        [SerializeField, Min(0f)] float delay = 0.4f;
        [SerializeField, Min(0.01f)] float fadeTime = 0.6f;
        [SerializeField, Min(0f)] float showTime = 2.2f;

        IEnumerator Start()
        {
            group.alpha = 0f;
            DungeonStage stage = dungeons.Find(gameObject.scene.name);
            if (stage == null) yield break;
            headingLabel.text = stage.Heading;
            titleLabel.text = stage.Title;

            while (FindFirstObjectByType<LoadingScreen>() != null) yield return null;
            yield return new WaitForSeconds(delay);
            yield return Fade(1f);
            yield return new WaitForSeconds(showTime);
            yield return Fade(0f);
        }

        IEnumerator Fade(float target)
        {
            while (!Mathf.Approximately(group.alpha, target))
            {
                group.alpha = Mathf.MoveTowards(group.alpha, target, Time.deltaTime / fadeTime);
                yield return null;
            }
        }
    }
}
