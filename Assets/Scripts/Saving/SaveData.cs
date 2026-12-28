using System;
using System.Collections.Generic;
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

        [Header("写真とスキル")]
        public List<PhotoSave> hand = new List<PhotoSave>();
        public int selectedPhoto;
        /// <summary>持っているスキル。今は 1 つまで（2 つ持てたころのセーブでは 2 つ）</summary>
        public List<SkillSave> skills = new List<SkillSave>();
        /// <summary>最近売った写真（続けて売ったときの値下がり）</summary>
        public List<SoldPhotoSave> soldPhotos = new List<SoldPhotoSave>();

        [Header("カメラの能力")]
        /// <summary>手に入れた能力（手に入れた順）</summary>
        public List<string> abilities = new List<string>();

        [Header("場所")]
        public bool hasPosition;
        public string scene;
        public Vector3 position;
        public float yaw;

        [Header("マップ")]
        public List<PickupSave> takenPickups = new List<PickupSave>();
        /// <summary>解いた仕掛け（GimmickSaver.KeyOf）</summary>
        public List<string> solvedGimmicks = new List<string>();
        /// <summary>クリアしたダンジョンの、シーンの名前</summary>
        public List<string> clearedDungeons = new List<string>();

        /// <summary>場所とマップの様子を other と同じにする。ダンジョンの中で、ワールドの分を変えずに残すときに使う</summary>
        public void CopyPlaceFrom(SaveData other)
        {
            hasPosition = other.hasPosition;
            scene = other.scene;
            position = other.position;
            yaw = other.yaw;
            takenPickups = other.takenPickups;
            solvedGimmicks = other.solvedGimmicks;
        }
    }
}
