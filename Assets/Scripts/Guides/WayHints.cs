using System.Collections;
using UnityEngine;
using FrameBlast.Player;
using FrameBlast.Saving;
using FrameBlast.Story;

namespace FrameBlast.Guides
{
    /// <summary>
    /// 「はじめから」で始めたとき、村に着くまでの道で、操作の案内を出す。
    /// 始まりの場面が終わってから出し、村に着いたら、もう出さない。途中でゲームを終えたら、次も続きを出す。
    /// </summary>
    public class WayHints : MonoBehaviour
    {
        [Tooltip("案内の全部（画面と、出す場所）。ふだんは切っておく")]
        [SerializeField] GameObject hints;
        [Tooltip("消えるときに薄くする画面")]
        [SerializeField] CanvasGroup screen;
        [Tooltip("村の真ん中")]
        [SerializeField] Transform village;
        [Tooltip("村の真ん中からこの距離に入ったら、着いたことにする（m）")]
        [SerializeField, Min(1f)] float arriveDistance = 32f;
        [SerializeField, Min(0.01f)] float fadeTime = 0.5f;

        void Awake() => hints.SetActive(false);

        IEnumerator Start()
        {
            GameSaver saver = GameSaver.Current;
            if (saver == null || !saver.IsHinting) yield break;
            // 始まりの場面が始まるのを待ってから、終わるまで待つ
            yield return null;
            while (Cutscene.InProgress) yield return null;

            hints.SetActive(true);
            while (!HasArrived()) yield return null;
            saver.FinishHints();
            while (screen.alpha > 0f)
            {
                screen.alpha -= Time.deltaTime / fadeTime;
                yield return null;
            }
            hints.SetActive(false);
        }

        bool HasArrived()
        {
            PlayerHitReceiver player = PlayerHitReceiver.Current;
            if (player == null) return false;
            Vector3 to = village.position - player.transform.position;
            to.y = 0f;
            return to.sqrMagnitude < arriveDistance * arriveDistance;
        }

        void OnDrawGizmosSelected()
        {
            if (village == null) return;
            Gizmos.color = new Color(1f, 0.85f, 0.4f, 0.8f);
            Gizmos.DrawWireSphere(village.position, arriveDistance);
        }
    }
}
