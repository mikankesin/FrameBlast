namespace FrameBlast.EditorTools
{
    /// <summary>会話の表の決まり（見出しの言葉とシートの名前）。書き出しと取り込みの両方で使う</summary>
    static class TalkBookFormat
    {
        public const string TalkColumn = "話";
        public const string SceneColumn = "場面";
        public const string LineColumn = "セリフ";
        public const string MemoColumn = "メモ";
        public const string NameColumn = "画面に出る名前";
        public const string WishColumn = "頼みごと";

        public const string NameSheet = "名前と頼みごと";
        public const string QuestSheet = "クエスト";
        public const string PictureSheet = "紙芝居";
        public const string HelpSheet = "使い方";

        /// <summary>会話の枠に入る大きさ。TalkScreen の Line の大きさに合わせる</summary>
        public static readonly TextLimit LineLimit = new TextLimit(35, 2);
    }
}
