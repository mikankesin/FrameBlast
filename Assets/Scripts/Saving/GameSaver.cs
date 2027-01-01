using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using FrameBlast.Dungeons;
using FrameBlast.Photography;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FrameBlast.Saving
{
    /// <summary>
    /// 自動セーブ。始まったときに前回の続きを読み、遊んでいる間は次のときに残す。
    /// ・持ち物・装備・写真が変わったり、マップの仕掛けを解いたりして、少したったとき
    /// ・メニューを閉じたとき（SaveNow）
    /// ・ある程度歩いたとき、タイトルに戻るとき、ゲームを終えるとき、ダンジョンに出入りするとき（Finish）
    /// ダンジョンの中では、持ち物だけを読み書きする。場所とマップの様子は、入る前のワールドのまま残すので、
    /// 途中でゲームを終えても、次はワールドの入口の前から始まる。
    /// </summary>
    // ほかの Start より先に続きを読む
    [DefaultExecutionOrder(-100)]
    public class GameSaver : MonoBehaviour
    {
        /// <summary>シーンにあるセーブ係。セーブしないシーンでは null</summary>
        public static GameSaver Current { get; private set; }

        [SerializeField] GameDataCatalog catalog;
        [SerializeField] PlayerSaver player;
        [Tooltip("ダンジョンの一覧。今のシーンがここにあれば、持ち物だけを読み書きする")]
        [SerializeField] DungeonList dungeons;

        [Header("自動セーブ")]
        [Tooltip("持ち物などが変わってから、セーブするまでの時間（秒）。その間の変化は 1 回にまとめる")]
        [SerializeField, Min(0f)] float changeDelay = 4f;
        [Tooltip("歩いた場所を残す間隔（秒）")]
        [SerializeField, Min(1f)] float positionInterval = 30f;
        [Tooltip("前に残した場所から、これより動いていなければ残さない（m）")]
        [SerializeField, Min(0f)] float minMoveDistance = 3f;
        [Tooltip("セーブに失敗してから、もう一度試すまでの時間（秒）")]
        [SerializeField, Min(1f)] float retryDelay = 20f;

        SaveFile file;
        PhotoImageStore images;
        PickupSaver pickups;
        GimmickSaver gimmicks;
        Task writing;
        HashSet<string> lastImages = new HashSet<string>();
        /// <summary>クリアしたダンジョンの、シーンの名前</summary>
        readonly List<string> clearedDungeons = new List<string>();
        /// <summary>途中でやめたダンジョンの、続きの場所</summary>
        readonly List<DungeonPlaceSave> dungeonPlaces = new List<DungeonPlaceSave>();
        /// <summary>見終わった物語の場面</summary>
        readonly List<string> seenMovies = new List<string>();
        /// <summary>入って、世界の色がなくなったダンジョンの、シーンの名前。まだなら空</summary>
        string colorlessDungeon = "";
        Vector3 savedPosition;
        float nextPositionTime;
        float saveTime = float.PositiveInfinity;
        bool showNext;
        bool isSaving;
        bool canSave;
        bool inDungeon;
        /// <summary>ダンジョンの中で、変えずに残すワールドの場所とマップの様子</summary>
        SaveData worldPlace;

        /// <summary>ゲームの途中でシーンを移っているだけか（ContinueQuietly）</summary>
        static bool continuesQuietly;

        /// <summary>前回の続きから始まったか。ダンジョンに出入りしただけのときは false</summary>
        public bool Continued { get; private set; }

        /// <summary>前のセーブがなく、ワールドの始めから始まったか</summary>
        public bool IsNewGame { get; private set; }

        /// <summary>村に着くまでの操作の案内（WayHints）の途中か</summary>
        public bool IsHinting { get; private set; }

        /// <summary>セーブを止めているか（Hold）</summary>
        bool isHeld;

        /// <summary>セーブを読めず、このままでは残せない状態か</summary>
        public bool IsBlocked { get; private set; }

        /// <summary>セーブできたとき。画面に知らせるもの（メニューを閉じたとき・失敗のあと）なら true を渡す</summary>
        public event Action<bool> Saved;
        /// <summary>セーブできなかったとき</summary>
        public event Action Failed;

        void Awake()
        {
            Current = this;
            inDungeon = dungeons.Find(gameObject.scene.name) != null;
        }

        /// <summary>次のシーンでは「前回の続きから」と知らせない。遊んでいる途中で、ダンジョンに出入りするときに呼ぶ</summary>
        public static void ContinueQuietly() => continuesQuietly = true;

        void OnDestroy()
        {
            if (player != null) player.Changed -= OnPlayerChanged;
            if (Current == this) Current = null;
        }

        void Start()
        {
            try
            {
                file = new SaveFile(SaveFolder.Root);
                images = new PhotoImageStore(SaveFolder.Photos);
                pickups = new PickupSaver();
                gimmicks = new GimmickSaver();
                Load();
                canSave = true;
            }
            catch (Exception exception)
            {
                // 読めないまま上書きすると、前のセーブが消えてしまう。残さずに、そのままにしておく
                IsBlocked = true;
                Debug.LogException(exception, this);
            }
            continuesQuietly = false;
            savedPosition = player.transform.position;
            nextPositionTime = Time.unscaledTime + positionInterval;
            player.Changed += OnPlayerChanged;
            if (!inDungeon && gimmicks != null) gimmicks.Changed += OnPlayerChanged;
        }

        void Load()
        {
            SaveData data = file.Read();
            if (inDungeon) worldPlace = data ?? new SaveData { scene = dungeons.WorldScene };
            IsNewGame = data == null && !inDungeon;
            IsHinting = IsNewGame || (data != null && !inDungeon && data.hinting);
            if (data == null) return;
            clearedDungeons.AddRange(data.clearedDungeons);
            dungeonPlaces.AddRange(data.dungeonPlaces);
            seenMovies.AddRange(data.seenMovies);
            colorlessDungeon = data.colorlessDungeon;
            bool samePlace = !inDungeon && data.scene == SceneManager.GetActiveScene().name;
            player.Restore(data, catalog, images, samePlace);
            if (samePlace)
            {
                pickups.Restore(data);
                gimmicks.Restore(data);
            }
            lastImages = ImagesIn(data);
            Continued = !inDungeon && !continuesQuietly;
        }

        /// <summary>scene のダンジョンの、続きの場所（区切りの番号）。始めからなら 0</summary>
        public int DungeonSectionOf(string scene) => dungeonPlaces.Find(p => p.scene == scene)?.section ?? 0;

        /// <summary>今いるダンジョンの、続きの場所を覚える。0 なら、次は始めから</summary>
        public void SetDungeonSection(int section)
        {
            string scene = gameObject.scene.name;
            if (!inDungeon || DungeonSectionOf(scene) == section) return;
            dungeonPlaces.RemoveAll(p => p.scene == scene);
            if (section > 0) dungeonPlaces.Add(new DungeonPlaceSave { scene = scene, section = section });
            OnPlayerChanged();
        }

        /// <summary>今いるダンジョンを、クリアしたことにする。次に入ったときは、始めからになる</summary>
        public void MarkCleared()
        {
            string scene = gameObject.scene.name;
            SetDungeonSection(0);
            if (!inDungeon || clearedDungeons.Contains(scene)) return;
            clearedDungeons.Add(scene);
            OnPlayerChanged();
        }

        /// <summary>どれか 1 つでも、ダンジョンをクリアしたか</summary>
        public bool HasClearedAny => clearedDungeons.Count > 0;

        /// <summary>scene のダンジョンを、クリアしているか</summary>
        public bool HasCleared(string scene) => clearedDungeons.Contains(scene);

        /// <summary>世界の色がなくなっているか。なくなったダンジョンをクリアすると、戻る</summary>
        public bool IsColorless => !string.IsNullOrEmpty(colorlessDungeon) && !HasCleared(colorlessDungeon);

        /// <summary>今いるダンジョンで、世界の色がなくなったことにする</summary>
        public void MarkColorless()
        {
            string scene = gameObject.scene.name;
            if (!inDungeon || colorlessDungeon == scene) return;
            colorlessDungeon = scene;
            OnPlayerChanged();
        }

        /// <summary>物語の場面 id を、もう見たか</summary>
        public bool HasSeen(string id) => seenMovies.Contains(id);

        /// <summary>物語の場面 id を、見たことにする。もう出さない</summary>
        public void MarkSeen(string id)
        {
            if (seenMovies.Contains(id)) return;
            seenMovies.Add(id);
            OnPlayerChanged();
        }

        /// <summary>操作の案内を終えたことにする。もう出さない</summary>
        public void FinishHints()
        {
            if (!IsHinting) return;
            IsHinting = false;
            OnPlayerChanged();
        }

        void OnPlayerChanged()
        {
            saveTime = Mathf.Min(saveTime, Time.unscaledTime + changeDelay);
        }

        /// <summary>まだ残していない変化があれば、すぐにセーブして、画面にも知らせる</summary>
        public void SaveNow()
        {
            if (float.IsPositiveInfinity(saveTime)) return;
            saveTime = Time.unscaledTime;
            showNext = true;
        }

        /// <summary>Release を呼ぶまで、セーブしない。始まりの場面の途中で終えたら、次も始めからになるようにする</summary>
        public void Hold() => isHeld = true;

        /// <summary>またセーブするようにして、すぐに 1 度残す</summary>
        public void Release()
        {
            isHeld = false;
            saveTime = Time.unscaledTime;
        }

        void Update()
        {
            if (!canSave || isSaving || isHeld) return;
            if (!inDungeon && Time.unscaledTime >= nextPositionTime)
            {
                nextPositionTime = Time.unscaledTime + positionInterval;
                if (Vector3.Distance(player.SafePosition, savedPosition) > minMoveDistance) saveTime = Time.unscaledTime;
            }
            if (Time.unscaledTime >= saveTime) StartCoroutine(Save());
        }

        IEnumerator Save()
        {
            isSaving = true;
            saveTime = float.PositiveInfinity;
            bool show = showNext;
            showNext = false;
            SaveData data = Capture();
            List<PhotoPicture> pictures = player.CollectPictures();

            // 撮ったばかりの写真は、このフレームを描き終わるまで絵が入っていない
            yield return null;
            foreach (PhotoPicture picture in pictures)
            {
                // まとめて読み出すと画面が一瞬止まるので、1 フレームに 1 枚ずつにする
                if (images.Store(picture)) yield return null;
            }

            Exception error = null;
            while (!Finished(images.IsFinished, ref error)) yield return null;
            if (error == null)
            {
                string json = JsonUtility.ToJson(data, true);
                HashSet<string> keep = ImagesIn(data);
                HashSet<string> keepWithPrevious = new HashSet<string>(keep);
                keepWithPrevious.UnionWith(lastImages);
                writing = Task.Run(() => Write(json, keepWithPrevious));
                while (!writing.IsCompleted) yield return null;
                error = writing.Exception?.InnerException;
                if (error == null) lastImages = keep;
            }

            isSaving = false;
            if (error == null)
            {
                savedPosition = data.position;
                Saved?.Invoke(show);
                yield break;
            }
            Debug.LogException(error, this);
            saveTime = Time.unscaledTime + retryDelay;
            // 失敗を知らせたので、うまくいったときも知らせる
            showNext = true;
            Failed?.Invoke();
        }

        static bool Finished(Func<bool> check, ref Exception error)
        {
            try
            {
                return check();
            }
            catch (Exception exception)
            {
                error = exception;
                return true;
            }
        }

        void Write(string json, HashSet<string> keep)
        {
            file.Write(json);
            // 1 つ前のセーブに戻ることもあるので、その絵も残しておく
            images.DeleteExcept(keep);
        }

        SaveData Capture()
        {
            SaveData data = new SaveData { savedAt = DateTime.Now.ToString("s"), scene = SceneManager.GetActiveScene().name };
            player.Capture(data);
            data.clearedDungeons.AddRange(clearedDungeons);
            data.dungeonPlaces.AddRange(dungeonPlaces);
            data.seenMovies.AddRange(seenMovies);
            data.colorlessDungeon = colorlessDungeon;
            data.hinting = IsHinting;
            if (inDungeon) data.CopyPlaceFrom(worldPlace);
            else
            {
                pickups.Capture(data);
                gimmicks.Capture(data);
            }
            return data;
        }

        static HashSet<string> ImagesIn(SaveData data)
        {
            HashSet<string> ids = new HashSet<string>();
            foreach (PhotoSave photo in data.hand) ids.Add(photo.image);
            foreach (PhotoSave photo in data.equippedPhotos) ids.Add(photo.image);
            foreach (SkillSave skill in data.skills) if (skill.first != null) ids.Add(skill.first.image);
            foreach (MonsterSave monster in data.monsters) foreach (PhotoSave photo in monster.photos) ids.Add(photo.image);
            foreach (TravelSave point in data.travelPoints) ids.Add(point.image);
            foreach (MemorySave memory in data.memories) ids.Add(memory.image);
            ids.Remove(null);
            return ids;
        }

        void OnApplicationQuit() => Finish();

        /// <summary>
        /// 最後のセーブをして、自動セーブを終える（タイトルに戻る・ゲームを終える・ダンジョンに出入りするとき）。
        /// 裏で進める時間がないので、その場で全部書く。書けなければ false を返し、自動セーブを続ける。
        /// </summary>
        public bool Finish()
        {
            if (!canSave || isHeld) return true;
            StopAllCoroutines();
            isSaving = false;
            try
            {
                if (writing != null) ((IAsyncResult)writing).AsyncWaitHandle.WaitOne();
                images.WaitUntilFinished();
                SaveData data = Capture();
                foreach (PhotoPicture picture in player.CollectPictures()) images.StoreNow(picture);
                HashSet<string> keep = ImagesIn(data);
                keep.UnionWith(lastImages);
                Write(JsonUtility.ToJson(data, true), keep);
                canSave = false;
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
                saveTime = Time.unscaledTime + retryDelay;
                showNext = true;
                Failed?.Invoke();
                return false;
            }
        }
    }
}
