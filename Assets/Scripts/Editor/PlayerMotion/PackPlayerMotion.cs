namespace FrameBlast.EditorTools
{
    /// <summary>
    /// Asset Store の「RPG Animations Pack FREE」（DoubleL）とユニティちゃんの動きから、主人公の動きを作る。
    /// 素材は、剣を持つ人やユニティちゃんのためのもの。腕の振り・足の開き・背すじを、カメラを下げた旅人に合わせて直す。
    /// </summary>
    static class PackPlayerMotion
    {
        const string Fighter = "Assets/ThirdParty/DoubleL/FBX Unity/";
        const string Chan = "Assets/ThirdParty/unity-chan!/Unity-chan! Model/Art/Animations/unitychan_";
        const string Output = "Assets/ThirdParty/DoubleL/PlayerMotion/";

        public static PlayerMotionSet Build()
        {
            var set = new PlayerMotionSet(Output);
            BodyMotion breath = BodyMotion.Load(Chan + "WAIT00.fbx");
            BodyMotion stand = BodyMotion.Load(Fighter + "NPC/Dialogue/Dialogue_1.fbx").StillAt(0f, breath);
            BodyMotion chanWalk = BodyMotion.Load(Chan + "WALK00_F.fbx").Aligned();
            BodyMotion fighterWalk = BodyMotion.Load(Fighter + "One Hand Up/Movement/Walk/Base/InPlace/1Hand_Up_Walk_A_F_InPlace.fbx").Aligned();
            BodyMotion run = Unarmed(BodyMotion.Load(Fighter + "One Hand Up/Movement/Run/Base/InPlace/1Hand_Up_Run_A_F_InPlace.fbx").Aligned());
            BodyMotion sprint = Unarmed(BodyMotion.Load(Fighter + "One Hand Up/Movement/Sprint/Base/InPlace/1Hand_Up_Sprint_A_F_InPlace.fbx").Aligned());

            set.Save("Idle", stand, true);
            set.Save("Walk", Walk(chanWalk, fighterWalk), true);
            set.Save("Run", run, true);
            set.Save("Sprint", sprint, true);
            set.Save("Air", Air(stand, run), false);
            set.Save("Slide", Slide(stand), false);
            set.Save("Down", Fall(), false);
            set.Speeds = new[] { 1f, 1.2f, 1.08f, 1.45f };
            return set;
        }

        static BodyMotion Unarmed(BodyMotion motion) => motion.WithRightArmFromLeft();

        /// <summary>歩き。剣士の歩きは腰が低く、ユニティちゃんの歩きは足が一直線に並ぶので、間を取る</summary>
        static BodyMotion Walk(BodyMotion chan, BodyMotion fighter) => fighter.Mixed(chan, 0.55f)
            .WithArmsOf(chan)
            .Tuned("Shoulder Down-Up", -0.1f)
            .Tuned("Shoulder Front-Back", 0f)
            .Tuned("Arm Down-Up", -0.62f)
            .Tuned("Arm Front-Back", 0.2f, 1.5f)
            .Tuned("UpperChest Front-Back", -0.12f)
            .Moved("Upper Leg In-Out", 0.06f);

        /// <summary>滑り込みの回避。顔の前に上がる手を下ろし、体を支える形にする</summary>
        static BodyMotion Slide(BodyMotion stand) => BodyMotion.Load(Chan + "SLIDE00.fbx").WithArmsOf(
            stand.Tuned("Arm Down-Up", -0.3f).Tuned("Arm Front-Back", 0.35f).Tuned("Forearm Stretch", 0.45f), 0.75f);

        /// <summary>倒れる。のけぞって尻もちをつき、そのままあおむけになる。足を上げて転がるところと、起き上がるところは使わない</summary>
        static BodyMotion Fall()
        {
            BodyMotion damaged = BodyMotion.Load(Chan + "DAMAGED01.fbx");
            BodyMotion At(float seconds) => damaged.PoseAt(seconds / damaged.Length);

            BodyMotion hit = At(0.2f).Tuned("Arm Down-Up", -0.15f);
            BodyMotion sit = At(0.4f).Tuned("Arm Down-Up", -0.2f)
                .Tuned("Left Upper Leg Front-Back", -0.15f).Tuned("Right Upper Leg Front-Back", 0f)
                .Tuned("Left Lower Leg Stretch", 0.2f).Tuned("Right Lower Leg Stretch", 0.4f);
            BodyMotion lie = At(1.6f)
                .Tuned("Left Arm Down-Up", -0.25f).Tuned("Right Arm Down-Up", 0.1f)
                .Tuned("Left Upper Leg Front-Back", 0.2f).Tuned("Left Lower Leg Stretch", 0.4f)
                .Tuned("Upper Leg In-Out", 0.12f);
            return BodyMotion.Through(2f, new[] { 0f, 0.1f, 0.22f, 0.4f }, new[] { At(0f), hit, sit, lie });
        }

        /// <summary>空中。跳ぶときは片ひざを上げ、落ちるときは両足を下ろして着地にそなえる。PlayerAnimator が 0.22〜0.55 を使う</summary>
        static BodyMotion Air(BodyMotion stand, BodyMotion run)
        {
            BodyMotion rise = run.PoseAt(0.36f);
            BodyMotion fall = stand.PoseAt(0f)
                .Tuned("Left Upper Leg Front-Back", 0.55f).Tuned("Right Upper Leg Front-Back", 0.2f)
                .Tuned("Left Lower Leg Stretch", 0.7f).Tuned("Right Lower Leg Stretch", 0.55f)
                .Tuned("Upper Leg In-Out", 0.12f).Tuned("Foot Up-Down", -0.1f)
                .Tuned("Arm Down-Up", -0.15f).Tuned("Arm Front-Back", 0.15f).Tuned("Forearm Stretch", 0.4f);
            return BodyMotion.Through(1f, new[] { 0.2f, 0.4f, 0.56f }, new[] { rise, rise.Mixed(fall, 0.45f), fall });
        }
    }
}
