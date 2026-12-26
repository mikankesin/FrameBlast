using FrameBlast.Gimmicks;
using UnityEditor;
using UnityEngine;

namespace FrameBlast.EditorTools
{
    /// <summary>「同じ構図」の仕掛けの Inspector に、見本の場所を決めるボタンと、見本を撮るボタンを足す</summary>
    [CustomEditor(typeof(SameFrameSwitch))]
    class SameFrameSwitchEditor : Editor
    {
        /// <summary>プレイヤーが構えたときの視野（度）</summary>
        const float FieldOfView = 60f;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            Transform viewpoint = ((SameFrameSwitch)target).Viewpoint;
            if (viewpoint == null) return;

            EditorGUILayout.Space();
            if (GUILayout.Button("今の Scene ビューの見え方を、見本の場所にする")) UseSceneView(viewpoint);
            if (GUILayout.Button("見本の写真を撮る（撮り直す）")) TakePhoto();
            EditorGUILayout.HelpBox("プレイヤーの目の高さは、足元から約 1.4 m。撮り終わったら、飾ってある写真（GimmickPhotoFrame）の Picture に入れる。", MessageType.Info);
        }

        static void UseSceneView(Transform viewpoint)
        {
            SceneView view = SceneView.lastActiveSceneView;
            if (view == null) return;
            Undo.RecordObject(viewpoint, "見本の場所を決める");
            viewpoint.SetPositionAndRotation(view.camera.transform.position, view.camera.transform.rotation);
        }

        void TakePhoto()
        {
            string path = EditorUtility.SaveFilePanelInProject("見本の写真を保存", target.name, "png", "見本の写真を保存する場所を選んでください", ReferencePhoto.DefaultFolder);
            if (string.IsNullOrEmpty(path)) return;
            Transform viewpoint = ((SameFrameSwitch)target).Viewpoint;
            EditorGUIUtility.PingObject(ReferencePhoto.Take(viewpoint.position, viewpoint.rotation, FieldOfView, path));
        }
    }
}
