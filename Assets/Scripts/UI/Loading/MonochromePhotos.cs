using UnityEngine;
using UnityEngine.UI;

namespace FrameBlast.UI
{
    /// <summary>
    /// タイトルとロード画面の写真を、ふだんは元の色で、世界の色がなくなっている間（GameSaver.IsColorless）だけ白黒で出す
    /// </summary>
    public class MonochromePhotos : MonoBehaviour
    {
        [Tooltip("白黒にするマテリアル（M_MonochromePhoto）")]
        [SerializeField] Material monochrome;
        [Tooltip("白黒にする写真と背景")]
        [SerializeField] Graphic[] photos = new Graphic[0];

        public void Show(bool colorless)
        {
            foreach (Graphic photo in photos) photo.material = colorless ? monochrome : null;
        }
    }
}
