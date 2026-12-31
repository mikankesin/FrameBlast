using UnityEditor;

namespace FrameBlast.EditorTools
{
    /// <summary>
    /// Mixamo の動きから、主人公の動きを作る。
    /// 元の FBX（FBX for Unity・Without Skin・30 fps。歩きと走りは In Place）は、Mixamo での名前のまま Source に置く。
    /// RootT.y をずらしているのは、足が床にめり込まないようにするため。
    /// </summary>
    static class MixamoPlayerMotion
    {
        const string Source = "Assets/ThirdParty/Mixamo/Player/";
        const string Output = "Assets/ThirdParty/Mixamo/PlayerMotion/";

        public static PlayerMotionSet Build()
        {
            var set = new PlayerMotionSet(Output);
            set.Save("Idle", Idle(), true);
            set.Save("Walk", Walk(), true);
            set.Save("Run", Run(), true);
            set.Save("Sprint", InPlace(Load("Sprint")).Aligned().Moved("RootT.y", 0.03f), true);
            set.Save("Air", Air(), false);
            set.Save("Slide", Slide(), false);
            set.Save("Down", Fall(), false);
            set.Speeds = new[] { 1f, 1.4f, 1.24f, 1.4f };
            return set;
        }

        public static BodyMotion Idle() => Load("Breathing Idle").Moved("RootT.y", -0.02f);

        public static BodyMotion Walk() => Load("Standard Walk").Aligned();

        public static BodyMotion Run() => Load("Standard Run").Aligned().Moved("RootT.y", 0.07f);

        /// <summary>
        /// 空中。踏み切ってから足が着く前までを使う。
        /// 体を上げ下げするのは PlayerMovement なので、動きの側では高さを変えない。PlayerAnimator が 0.22〜0.55 を使う
        /// </summary>
        static BodyMotion Air() => InPlace(Load("Unarmed Jump")).Part(0.36f, 0.6f, 0.2f, 0.56f).Tuned("RootT.y", 0.97f, 0f);

        /// <summary>滑り込みの回避。滑って起き上がるところまでを使う。PlayerAnimator が 0.2〜0.95 を使う</summary>
        static BodyMotion Slide() => InPlace(Load("Running Slide")).Part(0.04f, 0.72f, 0.2f, 0.95f).Moved("RootT.y", 0.1f);

        /// <summary>倒れる。長くよろめくところを飛ばし、暗くなる前に倒れきるようにする</summary>
        static BodyMotion Fall() => Load("Standing React Death Backward").Part(0.4f, 0.97f).WithLength(1.5f).Moved("RootT.y", 0.04f);

        static BodyMotion InPlace(BodyMotion motion) => motion.Tuned("RootT.x", 0f, 0f).Tuned("RootT.z", 0f, 0f);

        static BodyMotion Load(string name)
        {
            string path = Source + name + ".fbx";
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer != null && importer.animationType != ModelImporterAnimationType.Human)
            {
                importer.animationType = ModelImporterAnimationType.Human;
                importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                importer.materialImportMode = ModelImporterMaterialImportMode.None;
                importer.SaveAndReimport();
            }
            return BodyMotion.Load(path);
        }
    }
}
