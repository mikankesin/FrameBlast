using System;
using System.Collections.Generic;
using FrameBlast.Decorations;
using UnityEngine;

namespace FrameBlast.Saving
{
    /// <summary>
    /// セーブの中身。JSON にしてファイルに書く。アセットは id で残す（GameDataCatalog で戻す）。
    /// 項目の名前はファイルに残るので、一度出したら変えない。意味を変えるときは CurrentVersion を上げる。
    /// </summary>
    [Serializable]
    public class SaveData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        public string savedAt;

        [Header("体力")]
        /// <summary>残りの体力。体力がなかったころのセーブではマイナスのままで、満タンから始まる</summary>
        public float health = -1f;

        [Header("持ち物")]
        public int money;
        /// <summary>数で持つもの（素材・回復アイテム）</summary>
        public List<MaterialSave> materials = new List<MaterialSave>();
        public List<string> frames = new List<string>();
        public List<PartSave> parts = new List<PartSave>();

        [Header("装備（枠の順。空の枠は、空の文字や空の写真）")]
        public List<PhotoSave> equippedPhotos = new List<PhotoSave>();
        public List<string> equippedFrames = new List<string>();
        public List<string> equippedParts = new List<string>();

        [Header("写真")]
        public List<PhotoSave> hand = new List<PhotoSave>();
        public int selectedPhoto;
        /// <summary>モンスター図鑑（撮ったことのあるモンスターだけ）</summary>
        public List<MonsterSave> monsters = new List<MonsterSave>();
        /// <summary>図鑑がなかったころの、捕まえたモンスター。読むだけで、もう書かない</summary>
        public List<SkillSave> skills = new List<SkillSave>();
        /// <summary>最近売った写真（続けて売ったときの値下がり）</summary>
        public List<SoldPhotoSave> soldPhotos = new List<SoldPhotoSave>();

        /// <summary>フォトモードで撮った、思い出の写真（撮った順）</summary>
        public List<MemorySave> memories = new List<MemorySave>();

        /// <summary>自分で作って残したフレーム</summary>
        public List<DecoFrame> myFrames = new List<DecoFrame>();

        [Header("カメラの能力")]
        /// <summary>手に入れた能力（手に入れた順）</summary>
        public List<string> abilities = new List<string>();
        /// <summary>選んでいた写真のモード。「ふつう」なら空</summary>
        public string photoMode = "";

        [Header("クエスト")]
        /// <summary>始まったクエスト</summary>
        public List<QuestSave> quests = new List<QuestSave>();
        /// <summary>目印を出すように選んだクエスト。選んでいなければ空</summary>
        public string trackedQuest = "";

        [Header("場所")]
        public bool hasPosition;
        public string scene;
        public Vector3 position;
        public float yaw;

        /// <summary>村に着くまでの操作の案内の途中か。案内がなかったころのセーブでは false のままで、案内は出ない</summary>
        public bool hinting;

        [Header("マップ")]
        public List<PickupSave> takenPickups = new List<PickupSave>();
        /// <summary>解いた仕掛け（GimmickSaver.KeyOf）</summary>
        public List<string> solvedGimmicks = new List<string>();
        /// <summary>クリアしたダンジョンの、シーンの名前</summary>
        public List<string> clearedDungeons = new List<string>();
        /// <summary>途中でやめたダンジョンの、続きの場所。続きを残すダンジョン（DungeonProgress があるシーン）の分だけ</summary>
        public List<DungeonPlaceSave> dungeonPlaces = new List<DungeonPlaceSave>();
        /// <summary>入って、世界の色がなくなったダンジョンの、シーンの名前。まだなら空</summary>
        public string colorlessDungeon = "";
        /// <summary>見終わった物語の場面（GameSaver.MarkSeen）</summary>
        public List<string> seenMovies = new List<string>();
        /// <summary>写真に収めた目印（地図から移動できる）</summary>
        public List<TravelSave> travelPoints = new List<TravelSave>();

        /// <summary>世界の色がなくなっているか。なくなったダンジョンをクリアすると、戻る</summary>
        public bool IsColorless => !string.IsNullOrEmpty(colorlessDungeon) && !clearedDungeons.Contains(colorlessDungeon);

        /// <summary>場所とマップの様子を other と同じにする。ダンジョンの中で、ワールドの分を変えずに残すときに使う</summary>
        public void CopyPlaceFrom(SaveData other)
        {
            hasPosition = other.hasPosition;
            scene = other.scene;
            position = other.position;
            yaw = other.yaw;
            hinting = other.hinting;
            takenPickups = other.takenPickups;
            solvedGimmicks = other.solvedGimmicks;
            travelPoints = other.travelPoints;
        }
    }
}
