using System;
using System.Collections.Generic;
using FrameBlast.Photography;
using FrameBlast.Skills;
using UnityEngine;

namespace FrameBlast.Bestiary
{
    /// <summary>
    /// プレイヤーのモンスター図鑑。撮った写真を見て、条件に合ったものを記録する。
    /// ・初めて撮ると、名前と条件が分かる
    /// ・条件が全部そろうと、そのモンスターのスキルを覚える。強さは、いちばん写りの良い写真で決まる
    /// ・もっと良い写真が撮れたら、差し替えて強くなる
    /// ・覚えたスキルはずっと残り、使う 1 つを図鑑の画面で選ぶ（PlayerSkills）
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PhotoCamera), typeof(PlayerSkills))]
    public class MonsterLog : MonoBehaviour
    {
        /// <summary>写りの良さがこれだけ上がったら、前の写真と差し替える</summary>
        const float BetterMargin = 0.05f;

        [SerializeField] MonsterBook book;
        [Tooltip("図鑑に貼る絵を写す部品")]
        [SerializeField] PhotoImageRecorder imageRecorder;

        readonly List<MonsterRecord> records = new List<MonsterRecord>();
        PhotoCamera photoCamera;
        PlayerSkills skills;

        /// <summary>初めて撮ったとき（名前と条件が分かった）</summary>
        public event Action<MonsterRecord> Met;
        /// <summary>条件が 1 つ埋まったとき（何番目か）</summary>
        public event Action<MonsterRecord, int> Filled;
        /// <summary>条件がそろって、スキルを覚えたとき</summary>
        public event Action<MonsterRecord> Learned;
        /// <summary>条件に合う写真を撮ったとき。もう埋まっていても呼ぶ</summary>
        public event Action<MonsterRecord, int> Shot;

        /// <summary>図鑑の画面を開いたとき</summary>
        public event Action Opened;

        /// <summary>図鑑の全ページの記録（ページの順）</summary>
        public IReadOnlyList<MonsterRecord> Records => records;
        /// <summary>今使っているスキルのページ。なければ null</summary>
        public MonsterRecord Equipped => skills.Current != null ? records.Find(r => r.Skill == skills.Current) : null;

        void Awake()
        {
            photoCamera = GetComponent<PhotoCamera>();
            skills = GetComponent<PlayerSkills>();
            foreach (MonsterBookPage page in book.Pages) records.Add(new MonsterRecord(page));
        }

        void OnEnable()
        {
            photoCamera.PhotoTaken += OnPhotoTaken;
            skills.Synthesized += OnSynthesized;
        }

        void OnDisable()
        {
            photoCamera.PhotoTaken -= OnPhotoTaken;
            skills.Synthesized -= OnSynthesized;
        }

        void OnDestroy()
        {
            foreach (MonsterRecord record in records) record.ReleaseImages();
        }

        /// <summary>今撮ったら、まだ埋まっていない条件に合うか（ファインダーの印に使う）</summary>
        public bool WouldFill(PhotoPreview preview)
        {
            SubjectData subject = preview.Subject.Data;
            foreach (MonsterRecord record in records)
            {
                for (int i = 0; i < record.Page.Goals.Count; i++)
                {
                    if (record.PhotoAt(i) == null && record.Page.Goals[i].IsMetBy(record.Page.Monster, subject, preview.Quality, preview.Direction, preview.Elevation))
                        return true;
                }
            }
            return false;
        }

        /// <summary>record のスキルを使うようにする。覚えていなければ false</summary>
        public bool Equip(MonsterRecord record)
        {
            if (record.Skill == null) return false;
            skills.Equip(record.Skill);
            return true;
        }

        /// <summary>図鑑の画面を開いたことを知らせる（案内に使う）</summary>
        public void NotifyOpened() => Opened?.Invoke();

        void OnPhotoTaken(Photo photo)
        {
            foreach (MonsterRecord record in records) Examine(record, photo);
        }

        void Examine(MonsterRecord record, Photo photo)
        {
            MonsterBookPage page = record.Page;
            bool isNew = !record.IsKnown && photo.Subject == page.Monster;
            bool wasComplete = record.IsComplete;
            bool filled = false;
            Photo copy = null;
            for (int i = 0; i < page.Goals.Count; i++)
            {
                if (!page.Goals[i].IsMetBy(page.Monster, photo.Subject, photo.Quality, photo.Direction, photo.Elevation)) continue;
                Photo before = record.PhotoAt(i);
                if (before == null || photo.Quality >= before.Quality + BetterMargin)
                {
                    // 手札の写真は撃つと消えるので、図鑑には焼き増しを貼る
                    copy ??= photo.Reprint(new PhotoPicture(imageRecorder.Record(photoCamera.ViewCamera)));
                    record.SetPhoto(i, copy);
                }
                record.IsKnown = true;
                if (before == null)
                {
                    filled = true;
                    Filled?.Invoke(record, i);
                }
                Shot?.Invoke(record, i);
            }
            if (isNew)
            {
                record.IsKnown = true;
                if (!filled) Met?.Invoke(record);
            }
            if (copy != null && record.IsComplete) UpdateSkill(record, !wasComplete);
        }

        void UpdateSkill(MonsterRecord record, bool isNew)
        {
            PhotoSkill previous = record.Skill;
            PhotoSkill next = MakeSkill(record);
            if (next == null) return;
            record.Skill = next;
            if (previous != null && skills.Current == previous) skills.Improve(next);
            if (!isNew) return;
            if (skills.Current == null) skills.Equip(next);
            Learned?.Invoke(record);
        }

        PhotoSkill MakeSkill(MonsterRecord record)
        {
            Photo best = record.BestPhoto;
            PhotoSkill skill = best != null ? skills.Recipes.Learn(best) : null;
            if (skill == null || record.ElementPhoto == null) return skill;
            return skills.Recipes.ChangeElement(skill, record.ElementPhoto) ?? skill;
        }

        void OnSynthesized(PhotoSkill before, PhotoSkill after)
        {
            MonsterRecord record = records.Find(r => r.Skill == before);
            if (record == null) return;
            record.Skill = after;
            record.SetElementPhoto(after.ElementPhoto);
        }

        /// <summary>monster のページの記録。図鑑になければ null</summary>
        public MonsterRecord Find(string monsterId) => records.Find(r => r.Page.Monster.Id == monsterId);

        /// <summary>セーブから、記録 1 つを戻す。photos は条件の順で、まだのところは null</summary>
        public void Restore(MonsterRecord record, IReadOnlyList<Photo> photos, Photo elementPhoto)
        {
            record.IsKnown = true;
            for (int i = 0; i < record.Page.Goals.Count && i < photos.Count; i++) record.SetPhoto(i, photos[i]);
            record.SetElementPhoto(elementPhoto);
            if (record.IsComplete) record.Skill = MakeSkill(record);
        }

        /// <summary>図鑑がなかったころに覚えたスキルを、覚えたことにして戻す</summary>
        public MonsterRecord RestoreOld(PhotoSkill skill)
        {
            MonsterRecord record = Find(skill.SourcePhoto.Subject.Id);
            if (record == null) return null;
            Photo[] photos = new Photo[record.Page.Goals.Count];
            Array.Fill(photos, skill.SourcePhoto);
            Restore(record, photos, skill.ElementPhoto);
            return record;
        }
    }
}
