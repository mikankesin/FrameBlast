using FrameBlast.Skills;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>スキルの絵。材料の 1 枚目を大きく、2 枚目を角に小さく重ねて出す</summary>
    public class SkillPictureView : MonoBehaviour
    {
        [SerializeField] RawImage first;
        [SerializeField] RawImage second;

        public void Show(PhotoSkill skill)
        {
            PhotoPictureFitter.Show(first, skill.First.Image);
            PhotoPictureFitter.Show(second, skill.Second.Image);
        }
    }
}
