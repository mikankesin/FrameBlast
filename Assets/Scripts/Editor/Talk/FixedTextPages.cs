using System.Collections.Generic;
using System.Linq;
using FrameBlast.Quests;
using FrameBlast.Story;
using UnityEditor;

namespace FrameBlast.EditorTools
{
    /// <summary>クエストと紙芝居の文を、今のデータからシートの形に並べる</summary>
    static class FixedTextPages
    {
        const string QuestPath = "Assets/Data/Quests/QuestList.asset";
        const string StoryPath = "Assets/Data/Story/PictureStory.asset";

        // QuestScreen・QuestRow・QuestTracker・PictureScreen の文字の枠に合わせる
        static readonly TextLimit TitleLimit = new TextLimit(15, 1);
        static readonly TextLimit SummaryLimit = new TextLimit(44, 2);
        static readonly TextLimit StepLimit = new TextLimit(22, 1);
        static readonly TextLimit HintLimit = new TextLimit(43, 1);
        static readonly TextLimit PictureLimit = new TextLimit(41, 2);

        public static List<FixedTextPage> CreateAll() => new List<FixedTextPage> { Quests(), Pictures() };

        static FixedTextPage Quests()
        {
            FixedTextPage page = new FixedTextPage(TalkBookFormat.QuestSheet, new[] { "クエスト", "書くところ" }, new[] { "文", "助言（クエストの画面だけに出る）" }, new[] { 24f, 14f, 60f, 60f, 30f });
            IReadOnlyList<QuestData> quests = AssetDatabase.LoadAssetAtPath<QuestList>(QuestPath).Quests;
            bool isShaded = false;
            foreach (QuestData quest in quests.OrderBy(quest => quest.Kind))
            {
                page.Add(new[] { quest.Id, "題名" }, new[] { new FixedText(quest, "title", false, TitleLimit), null }, isShaded);
                page.Add(new[] { quest.Id, "あらすじ" }, new[] { new FixedText(quest, "summary", false, SummaryLimit), null }, isShaded);
                for (int i = 0; i < quest.Steps.Count; i++)
                {
                    string step = $"steps.Array.data[{i}].";
                    page.Add(new[] { quest.Id, $"目的 {i + 1}" }, new[] { new FixedText(quest, step + "text", false, StepLimit), new FixedText(quest, step + "hint", true, HintLimit) }, isShaded);
                }
                isShaded = !isShaded;
            }
            return page;
        }

        static FixedTextPage Pictures()
        {
            FixedTextPage page = new FixedTextPage(TalkBookFormat.PictureSheet, new[] { "絵" }, new[] { "絵の下に出す文" }, new[] { 24f, 84f, 36f });
            PictureStoryData story = AssetDatabase.LoadAssetAtPath<PictureStoryData>(StoryPath);
            for (int chapter = 0; chapter < story.ChapterCount; chapter++)
                for (int i = 0; i < story.PagesOf(chapter).Length; i++)
                    page.Add(new[] { $"{chapter + 1} 話の {i + 1} 枚目" }, new[] { new FixedText(story, $"chapters.Array.data[{chapter}].pages.Array.data[{i}].line", false, PictureLimit) }, chapter % 2 == 1);
            return page;
        }
    }
}
