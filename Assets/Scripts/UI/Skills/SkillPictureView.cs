using FrameBlast.Skills;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>スキルの絵。捕まえたときの写真を大きく、属性を変えた写真があれば、角に小さく重ねて出す</summary>
    public class SkillPictureView : MonoBehaviour
    {
        [SerializeField] RawImage first;
        [SerializeField] RawImage second;
        [Tooltip("属性を変えた写真があるときだけ出すもの（小さい写真の枠）")]
        [SerializeField] GameObject secondFrame;

        public void Show(PhotoSkill skill)
        {
            PhotoPictureFitter.Show(first, skill.CapturePhoto.Image);
            secondFrame.SetActive(skill.ElementPhoto != null);
            if (skill.ElementPhoto != null) PhotoPictureFitter.Show(second, skill.ElementPhoto.Image);
        }
    }
}
