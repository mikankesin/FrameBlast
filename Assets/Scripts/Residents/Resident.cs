using System;
using System.Collections.Generic;
using FrameBlast.Facilities;
using FrameBlast.Gimmicks;
using FrameBlast.Items;
using FrameBlast.Photography;
using FrameBlast.Saving;
using UnityEngine;

namespace FrameBlast.Residents
{
    /// <summary>
    /// 町や村の住人。近づいて話しかけると、会話の画面（TalkMenu）が開く。
    /// 忘れている記憶につながる写真を頼み、手札から渡すと、元気になってお礼をくれる。
    /// </summary>
    [RequireComponent(typeof(RequestSwitch))]
    public class Resident : Facility
    {
        /// <summary>話しかけられたとき</summary>
        public static event Action<Resident> Talked;
        /// <summary>頼みごとの写真を渡したとき</summary>
        public static event Action<Resident> Helped;

        [Header("住人")]
        [SerializeField] ResidentData data;
        [Tooltip("最後のヌシを倒していたら入るスイッチ。空なら、台詞は変わらない")]
        [SerializeField] GimmickSwitch endingSwitch;

        RequestSwitch request;
        bool hasTalked;

        public ResidentData Data => data;
        /// <summary>頼みごとが済んでいるか</summary>
        public bool IsDone => request.IsOn;
        /// <summary>写真を待っているか</summary>
        public bool IsWaiting => data.Wish.Exists && !IsDone;
        /// <summary>最後のヌシを倒して、時間が戻ったあとか</summary>
        public bool IsAfterEnding => endingSwitch != null && endingSwitch.IsOn;

        /// <summary>写真を受け取って、元気になったとき</summary>
        public event Action Cheered;

        void Awake()
        {
            request = GetComponent<RequestSwitch>();
        }

        public override void Use() => Talked?.Invoke(this);

        /// <summary>もう会ったことがあるか（GameSaver に残す名前）</summary>
        string MeetingId => "met_" + data.name;

        /// <summary>初めて会ったときの話をするか</summary>
        bool HasMeeting => !string.IsNullOrEmpty(data.Meeting) && !IsDone && !IsAfterEnding
            && GameSaver.Current != null && !GameSaver.Current.HasSeen(MeetingId);

        /// <summary>初めて話すときに、うわさ話を足すか</summary>
        bool HasRumor => !string.IsNullOrEmpty(data.Rumor) && !IsDone && !IsAfterEnding
            && GameSaver.Current != null && !GameSaver.Current.HasSeen(data.RumorUntil);

        /// <summary>話すことを替える（RuinKeeper が、場所ごとに替える）。wasHeard は、もう聞いた話か</summary>
        public void Assign(ResidentData newData, bool wasHeard)
        {
            data = newData;
            hasTalked = wasHeard;
        }

        /// <summary>今話すこと。呼ぶと、話したことになる</summary>
        public IReadOnlyList<string> Talk()
        {
            bool isFirst = !hasTalked;
            hasTalked = true;
            if (isFirst && (HasMeeting || HasRumor)) return FirstTalk();
            if (IsWaiting) return isFirst || data.Waiting.Count == 0 ? data.Greeting : data.Waiting;
            if (IsAfterEnding && data.Ending.Count > 0) return data.Ending;
            return (isFirst && !IsDone) || data.After.Count == 0 ? data.Greeting : data.After;
        }

        /// <summary>初めて会ったときの話・頼みごと・うわさ話を、この順にまとめる</summary>
        List<string> FirstTalk()
        {
            List<string> lines = new List<string>(data.Greeting);
            if (HasMeeting)
            {
                lines.Insert(0, data.Meeting);
                GameSaver.Current.MarkSeen(MeetingId);
            }
            if (HasRumor) lines.Add(data.Rumor);
            return lines;
        }

        /// <summary>写真を渡す。受け取ったら、写真は手札からなくなり、お礼を items に入れる</summary>
        public bool TryGive(Photo photo, PhotoAlbum album, PlayerItems items)
        {
            if (!IsWaiting || !data.Wish.Matches(photo) || !album.Remove(photo)) return false;
            items.Wallet.Add(data.RewardMoney);
            foreach (ResidentReward reward in data.Rewards) items.Add(reward.Item, reward.Count);
            request.Complete();
            Cheered?.Invoke();
            Helped?.Invoke(this);
            return true;
        }
    }
}
