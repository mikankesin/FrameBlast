using System;
using System.Collections.Generic;
using FrameBlast.Items;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.Equipment
{
    /// <summary>
    /// プレイヤーの装備。
    /// ・写真の枠：モンスターの写真を付けると、そのモンスターの力で強くなる。フレームに入れると還元率が上がる
    /// ・カメラの部品：レンズ・フィルム・ストラップを 1 つずつ付ける。コインと素材を使って強化すると Lv が上がる
    /// 装備した写真は手札から抜け（撃ってもなくならない）、外すと手札に戻る。
    /// 変わるたびに能力を計算し直して、PlayerStats に書き込む。
    /// </summary>
    [RequireComponent(typeof(PlayerStats), typeof(PhotoAlbum), typeof(PlayerInventory))]
    [RequireComponent(typeof(PlayerWallet))]
    public class PlayerEquipment : MonoBehaviour
    {
        static readonly int partSlotCount = Enum.GetValues(typeof(CameraPartSlot)).Length;

        [Tooltip("写真を装備できる枠の数")]
        [SerializeField, Min(1)] int photoSlotCount = 3;
        [SerializeField] PhotoEquipRules rules = new PhotoEquipRules();

        [Header("最初から持っているもの")]
        [Tooltip("フレーム。同じものを複数入れると、その数だけ使える")]
        [SerializeField] List<FrameData> startingFrames = new List<FrameData>();
        [SerializeField] List<CameraPartData> startingParts = new List<CameraPartData>();

        readonly List<FrameData> ownedFrames = new List<FrameData>();
        readonly List<OwnedPart> ownedParts = new List<OwnedPart>();
        Photo[] photos;
        FrameData[] frames;
        OwnedPart[] parts;
        PhotoAlbum album;
        PlayerStats stats;
        PlayerInventory inventory;
        PlayerWallet wallet;

        /// <summary>装備が変わったとき</summary>
        public event Action Changed;

        public PhotoEquipRules Rules => rules;
        public int PhotoSlotCount => photoSlotCount;
        /// <summary>持っているカメラの部品</summary>
        public IReadOnlyList<OwnedPart> OwnedParts => ownedParts;
        /// <summary>持っているフレーム。同じものを複数持っていれば、その数だけ入っている</summary>
        public IReadOnlyList<FrameData> OwnedFrames => ownedFrames;

        void Awake()
        {
            album = GetComponent<PhotoAlbum>();
            stats = GetComponent<PlayerStats>();
            inventory = GetComponent<PlayerInventory>();
            wallet = GetComponent<PlayerWallet>();
            photos = new Photo[photoSlotCount];
            frames = new FrameData[photoSlotCount];
            parts = new OwnedPart[partSlotCount];
            foreach (FrameData frame in startingFrames) AddFrame(frame);
            foreach (CameraPartData part in startingParts) AddPart(part);
        }

        void OnDestroy()
        {
            if (photos == null) return;
            foreach (Photo photo in photos) photo?.ReleaseImage();
        }

        public Photo PhotoAt(int slot) => photos[slot];
        public FrameData FrameAt(int slot) => frames[slot];
        /// <summary>slot に付けている部品。なければ null</summary>
        public OwnedPart PartAt(CameraPartSlot slot) => parts[(int)slot];
        public bool IsEquipped(OwnedPart part) => PartAt(part.Data.Slot) == part;

        /// <summary>フレームを手に入れる</summary>
        public void AddFrame(FrameData frame)
        {
            if (frame == null) return;
            ownedFrames.Add(frame);
            Changed?.Invoke();
        }

        /// <summary>もう持っている部品か</summary>
        public bool Owns(CameraPartData part) => ownedParts.Exists(p => p.Data == part);

        /// <summary>カメラの部品を手に入れる。もう持っていれば何もしない</summary>
        public void AddPart(CameraPartData part)
        {
            if (part == null || Owns(part)) return;
            ownedParts.Add(new OwnedPart(part));
            Changed?.Invoke();
        }

        /// <summary>
        /// セーブしてあった装備に戻す。最初から持っているものは、セーブの中身で置きかわる。
        /// equippedPhotos と equippedFrames は枠の順（空の枠は null）、equippedParts は owned の中の部品。
        /// </summary>
        public void Restore(List<FrameData> owned, List<OwnedPart> ownedPartList, List<Photo> equippedPhotos, List<FrameData> equippedFrames, List<OwnedPart> equippedParts)
        {
            ownedFrames.Clear();
            ownedFrames.AddRange(owned);
            ownedParts.Clear();
            ownedParts.AddRange(ownedPartList);

            for (int i = 0; i < photos.Length; i++)
            {
                photos[i]?.ReleaseImage();
                photos[i] = i < equippedPhotos.Count ? equippedPhotos[i] : null;
                frames[i] = null;
            }
            for (int i = 0; i < frames.Length && i < equippedFrames.Count; i++)
            {
                FrameData frame = equippedFrames[i];
                if (frame != null && FreeCount(frame) > 0) frames[i] = frame;
            }
            Array.Clear(parts, 0, parts.Length);
            foreach (OwnedPart part in equippedParts) parts[(int)part.Data.Slot] = part;
            Recalculate();
        }

        /// <summary>今の装備の写し</summary>
        public Loadout CreateLoadout()
        {
            Loadout loadout = new Loadout(rules, photos.Length, parts.Length);
            photos.CopyTo(loadout.Photos, 0);
            frames.CopyTo(loadout.Frames, 0);
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i] == null) continue;
                loadout.Parts[i] = parts[i].Data;
                loadout.PartLevels[i] = parts[i].Level;
            }
            return loadout;
        }

        /// <summary>手札の写真を装備する。付いていた写真は手札に戻る</summary>
        public EquipResult EquipPhoto(int slot, Photo photo)
        {
            if (!rules.CanEquip(photo)) return EquipResult.NotMonster;
            if (!album.Take(photo)) return EquipResult.NotMonster;

            Photo previous = photos[slot];
            photos[slot] = photo;
            if (previous != null) album.Add(previous);
            Recalculate();
            return EquipResult.Ok;
        }

        /// <summary>写真を外して手札に戻す。フレームは枠に残る</summary>
        public EquipResult UnequipPhoto(int slot)
        {
            if (photos[slot] == null) return EquipResult.Ok;
            if (album.IsFull) return EquipResult.HandFull;

            Photo photo = photos[slot];
            photos[slot] = null;
            album.Add(photo);
            Recalculate();
            return EquipResult.Ok;
        }

        /// <summary>slot で次に使えるフレーム（なし → 還元率の低い順 → なし）。ほかの枠で使っている分は飛ばす</summary>
        public FrameData NextFrame(int slot)
        {
            List<FrameData> choices = new List<FrameData>();
            foreach (FrameData frame in ownedFrames)
            {
                if (!choices.Contains(frame) && (frame == frames[slot] || FreeCount(frame) > 0)) choices.Add(frame);
            }
            choices.Sort((a, b) => a.Rate.CompareTo(b.Rate));

            int next = frames[slot] == null ? 0 : choices.IndexOf(frames[slot]) + 1;
            return next < choices.Count ? choices[next] : null;
        }

        public void SetFrame(int slot, FrameData frame)
        {
            if (frame != null && frame != frames[slot] && FreeCount(frame) <= 0) return;
            frames[slot] = frame;
            Recalculate();
        }

        /// <summary>slot で次に使える部品（なし → 持っている順 → なし）</summary>
        public OwnedPart NextPart(CameraPartSlot slot)
        {
            List<OwnedPart> choices = ownedParts.FindAll(p => p.Data.Slot == slot);
            OwnedPart current = PartAt(slot);
            int next = current == null ? 0 : choices.IndexOf(current) + 1;
            return next < choices.Count ? choices[next] : null;
        }

        /// <summary>部品を付け替える。part が null なら外す</summary>
        public EquipResult SetPart(CameraPartSlot slot, OwnedPart part)
        {
            OwnedPart previous = parts[(int)slot];
            parts[(int)slot] = part;

            // 手札に持てる数が減って、今の写真が入りきらなくなるなら、写真を捨てずに付け替えをやめる
            StatSheet sheet = CreateLoadout().Evaluate();
            if (album.Photos.Count > album.CapacityWith(sheet) && album.CapacityWith(sheet) < album.Capacity)
            {
                parts[(int)slot] = previous;
                return EquipResult.TooManyPhotos;
            }

            Recalculate();
            return EquipResult.Ok;
        }

        /// <summary>持っている部品を、素材を使って 1 段階強化する。付けていなくてもできる</summary>
        public EquipResult LevelUpPart(OwnedPart part)
        {
            if (part == null || part.IsMaxLevel) return EquipResult.CannotLevelUp;
            int money = part.Data.MoneyFrom(part.Level);
            // 片方だけ払ってしまわないように、先に両方を確かめる
            if (!wallet.CanPay(money)) return EquipResult.NotEnoughMoney;
            if (!inventory.TryPay(part.Data.CostsFrom(part.Level))) return EquipResult.NotEnoughMaterials;
            wallet.TryPay(money);
            part.LevelUp();
            Recalculate();
            return EquipResult.Ok;
        }

        /// <summary>持っている frame の数</summary>
        public int CountOf(FrameData frame)
        {
            int count = 0;
            foreach (FrameData owned in ownedFrames) if (owned == frame) count++;
            return count;
        }

        /// <summary>まだどの枠でも使っていないフレームの数</summary>
        public int FreeCount(FrameData frame)
        {
            int count = CountOf(frame);
            foreach (FrameData used in frames) if (used == frame) count--;
            return count;
        }

        void Recalculate()
        {
            stats.Apply(CreateLoadout().Evaluate());
            Changed?.Invoke();
        }
    }
}
