using FrameBlast.Player;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>体力がなくなったときの暗い画面。失ったコインを知らせる。暗さは PlayerDefeat に合わせる</summary>
    [RequireComponent(typeof(Canvas), typeof(CanvasGroup))]
    public class DefeatScreen : MonoBehaviour
    {
        [SerializeField] PlayerDefeat defeat;
        [Tooltip("失ったコイン")]
        [SerializeField] TMP_Text lostMoneyLabel;
        [Tooltip("コインを失わなかったら隠すもの")]
        [SerializeField] GameObject lostMoney;
        [Tooltip("どこに戻るかの説明")]
        [SerializeField] TMP_Text returnLabel;
        [SerializeField] string villageText = "村に戻ります";
        [Tooltip("ダンジョンの途中の場所（Checkpoint）に戻るとき")]
        [SerializeField] string checkpointText = "少し前の場所に戻ります";

        Canvas canvas;
        CanvasGroup group;

        void Awake()
        {
            canvas = GetComponent<Canvas>();
            group = GetComponent<CanvasGroup>();
            canvas.enabled = false;
        }

        void LateUpdate()
        {
            bool visible = defeat.Darkness > 0f;
            if (visible && !canvas.enabled)
            {
                lostMoneyLabel.text = $"コインを {defeat.LostMoney:N0} 失いました";
                lostMoney.SetActive(defeat.LostMoney > 0);
                returnLabel.text = defeat.HasCheckpoint ? checkpointText : villageText;
            }
            canvas.enabled = visible;
            group.alpha = defeat.Darkness;
        }
    }
}
