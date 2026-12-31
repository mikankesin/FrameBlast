using System.Linq;

namespace FrameBlast.EditorTools
{
    /// <summary>会話の場面 1 つ。表の「場面」の言葉と、住人のデータ（ResidentData）の項目をつなぐ</summary>
    sealed class TalkScene
    {
        /// <summary>表に書く順に並べる</summary>
        public static readonly TalkScene[] All =
        {
            new TalkScene("最初の一言", "meeting", true, "初めて会ったとき、最初に 1 回だけ言う。1 行だけ書ける"),
            new TalkScene("初めて話す", "greeting", false, "初めて話したとき。頼みごとがある人は、ここで頼む。必ず 1 行は書く"),
            new TalkScene("うわさ話", "rumor", true, "初めて話したとき、最後に足す。遺跡番に会ったあとは言わない。1 行だけ書ける"),
            new TalkScene("写真を待っている", "waiting", false, "頼んだ写真を、まだ渡していないとき。頼みごとがない人には出ない"),
            new TalkScene("写真をもらった", "thanks", false, "頼んだ写真を渡したとき。頼みごとがない人には出ない"),
            new TalkScene("そのあと", "after", false, "頼みごとが済んだあと。頼みごとがない人は、2 回目に話したときから"),
            new TalkScene("クリアしたあと", "ending", false, "最後のボスを倒したあと"),
        };

        /// <summary>これが 1 行もないと、話しかけても何も言わなくなる</summary>
        public const string Required = "初めて話す";

        public string Label { get; }
        /// <summary>ResidentData の項目の名前</summary>
        public string Property { get; }
        /// <summary>1 行しか書けないか</summary>
        public bool IsSingle { get; }
        public string Help { get; }

        TalkScene(string label, string property, bool isSingle, string help)
        {
            Label = label;
            Property = property;
            IsSingle = isSingle;
            Help = help;
        }

        public static TalkScene Find(string label) => All.FirstOrDefault(scene => scene.Label == label);
    }
}
