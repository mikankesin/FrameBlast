using FrameBlast.Bestiary;
using FrameBlast.Photography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>図鑑の条件 1 つの札。合う写真を撮ると、その写真が貼られる</summary>
    public class BookGoalView : MonoBehaviour
    {
        [SerializeField] RawImage picture;
        [Tooltip("まだ写真がないときに、絵の上に出すもの")]
        [SerializeField] GameObject emptyMark;
        [Tooltip("写真があるときに出す印")]
        [SerializeField] GameObject doneMark;
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TMP_Text noteLabel;

        /// <summary>record の index 番目の条件を出す。まだ撮ったことのないモンスターなら、中身を隠す</summary>
        public void Show(MonsterRecord record, int index)
        {
            Photo photo = record.PhotoAt(index);
            PhotoPictureFitter.Show(picture, photo != null ? photo.Image : null);
            emptyMark.SetActive(photo == null);
            doneMark.SetActive(photo != null);
            PhotoGoal goal = record.Page.Goals[index];
            titleLabel.text = record.IsKnown ? BookLabels.GoalName(goal) : "？？？";
            // 攻撃は小さくしか写らないので、写りの良さは出さない
            bool showsQuality = record.IsKnown && goal.MinQuality > 0f;
            noteLabel.text = !showsQuality ? "" : photo != null ? $"写り {photo.Quality * 100f:0}%" : BookLabels.QualityNote(goal);
        }
    }
}
