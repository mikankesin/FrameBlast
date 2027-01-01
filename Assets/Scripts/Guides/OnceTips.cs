using System;
using System.Collections.Generic;
using FrameBlast.Facilities;
using FrameBlast.Photography;
using FrameBlast.Player;
using FrameBlast.Saving;
using UnityEngine;

namespace FrameBlast.Guides
{
    /// <summary>
    /// そのときが来たら 1 度だけ出す、1 行の案内。
    /// ・初めて、敵の攻撃の瞬間がファインダーに入ったとき（技の写真）
    /// ・初めて、技の写真を持って作業台に近づいたとき（合成）
    /// </summary>
    [RequireComponent(typeof(PlayerAim), typeof(PhotoCamera), typeof(PhotoAlbum))]
    [RequireComponent(typeof(FacilityUser))]
    public class OnceTips : MonoBehaviour
    {
        const string TechniqueId = "tip_technique";
        const string SynthesisId = "tip_synthesis";

        [SerializeField, TextArea(1, 2)] string techniqueText = "攻撃の瞬間を撮ると、技の写真になる";
        [SerializeField, TextArea(1, 2)] string synthesisText = "作業台の「合成」で、技の写真の属性を変えられる";

        readonly HashSet<string> shown = new HashSet<string>();
        PlayerAim aim;
        PhotoCamera photoCamera;
        PhotoAlbum album;
        FacilityUser facilities;

        /// <summary>案内を出すとき。文を渡す</summary>
        public event Action<string> Shown;

        void Awake()
        {
            aim = GetComponent<PlayerAim>();
            photoCamera = GetComponent<PhotoCamera>();
            album = GetComponent<PhotoAlbum>();
            facilities = GetComponent<FacilityUser>();
        }

        void LateUpdate()
        {
            if (aim.IsAiming)
            {
                if (!HasShown(TechniqueId) && photoCamera.IsReady && photoCamera.TryPreview(out PhotoPreview preview) && preview.IsTechnique) Show(TechniqueId, techniqueText);
            }
            else if (facilities.Current is Workbench && !HasShown(SynthesisId) && album.TechniqueCount > 0) Show(SynthesisId, synthesisText);
        }

        bool HasShown(string id) => shown.Contains(id) || (GameSaver.Current != null && GameSaver.Current.HasSeen(id));

        void Show(string id, string text)
        {
            shown.Add(id);
            if (GameSaver.Current != null) GameSaver.Current.MarkSeen(id);
            Shown?.Invoke(text);
        }
    }
}
