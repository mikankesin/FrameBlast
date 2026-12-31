using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Residents
{
    /// <summary>住人 1 人の、話すことと頼みごと。1 つの要素が、画面 1 回分の台詞になる</summary>
    [CreateAssetMenu(fileName = "Resident", menuName = "FrameBlast/住人")]
    public class ResidentData : ScriptableObject
    {
        [SerializeField] string displayName;

        [Header("会話の表（FrameBlast > 会話）")]
        [Tooltip("表での、この話の名前。ほかと重ならないようにする。ゲームには出ない。例：遺跡番 3（門の前）")]
        [SerializeField] string talkName;
        [Tooltip("表の、どのシートに書くか。例：村")]
        [SerializeField] string talkSheet;

        [Header("台詞")]
        [Tooltip("初めて会ったとき、最初に 1 度だけ言う話（セーブに残る）。空なら言わない")]
        [SerializeField, TextArea(2, 3)] string meeting;
        [Tooltip("初めて話したとき。頼みごとがあれば、ここで頼む")]
        [SerializeField, TextArea(2, 3)] string[] greeting = new string[0];
        [Tooltip("初めて話したとき、最後に足す話。空なら足さない")]
        [SerializeField, TextArea(2, 3)] string rumor;
        [Tooltip("rumor は、この名前の話（遺跡番の話の id）を聞いたあとは言わない")]
        [SerializeField] string rumorUntil;
        [Tooltip("頼んだあと、まだ済んでいないとき")]
        [SerializeField, TextArea(2, 3)] string[] waiting = new string[0];
        [Tooltip("写真を受け取ったとき")]
        [SerializeField, TextArea(2, 3)] string[] thanks = new string[0];
        [Tooltip("頼みごとが済んだあと。頼みごとがなければ、2 回目から")]
        [SerializeField, TextArea(2, 3)] string[] after = new string[0];
        [Tooltip("最後のヌシを倒して、時間が戻ったあと")]
        [SerializeField, TextArea(2, 3)] string[] ending = new string[0];

        [Header("頼みごと")]
        [SerializeField] PhotoWish wish = new PhotoWish();
        [SerializeField, Min(0)] int rewardMoney;
        [SerializeField] ResidentReward[] rewards = new ResidentReward[0];

        public string DisplayName => displayName;
        public string TalkName => string.IsNullOrEmpty(talkName) ? name : talkName;
        public string TalkSheet => string.IsNullOrEmpty(talkSheet) ? "そのほか" : talkSheet;
        public string Meeting => meeting;
        public IReadOnlyList<string> Greeting => greeting;
        public string Rumor => rumor;
        public string RumorUntil => rumorUntil;
        public IReadOnlyList<string> Waiting => waiting;
        public IReadOnlyList<string> Thanks => thanks;
        public IReadOnlyList<string> After => after;
        public IReadOnlyList<string> Ending => ending;
        public PhotoWish Wish => wish;
        public int RewardMoney => rewardMoney;
        public IReadOnlyList<ResidentReward> Rewards => rewards;
    }
}
