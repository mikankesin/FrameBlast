using System;
using System.Collections.Generic;
using FrameBlast.Abilities;
using FrameBlast.Bestiary;
using FrameBlast.Combat;
using FrameBlast.Decorations;
using FrameBlast.Equipment;
using FrameBlast.Items;
using FrameBlast.Photography;
using FrameBlast.Player;
using FrameBlast.Quests;
using FrameBlast.Skills;
using FrameBlast.Travel;
using UnityEngine;

namespace FrameBlast.Saving
{
    /// <summary>プレイヤーの体力・持ち物・装備・写真・スキル・能力・場所を、セーブに出し入れする</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerItems), typeof(PhotoAlbum), typeof(PlayerSkills))]
    [RequireComponent(typeof(PlayerMovement), typeof(PlayerAim), typeof(Health))]
    [RequireComponent(typeof(PhotoSeller), typeof(PlayerAbilities), typeof(PhotoModes))]
    [RequireComponent(typeof(TravelLog), typeof(MonsterLog), typeof(QuestLog))]
    [RequireComponent(typeof(MyFrames))]
    public class PlayerSaver : MonoBehaviour
    {
        PlayerItems items;
        PhotoAlbum album;
        PhotoSeller seller;
        PlayerSkills skills;
        PlayerAbilities abilities;
        PhotoModes modes;
        PlayerMovement movement;
        PlayerAim aim;
        Health health;
        TravelLog travel;
        MonsterLog book;
        QuestLog quests;
        MyFrames frames;
        bool hasSafePosition;

        /// <summary>残したいものが変わったとき</summary>
        public event Action Changed;

        /// <summary>最後にちゃんと地面に立っていた場所。空中や回避中に終えても、ここから始まる</summary>
        public Vector3 SafePosition { get; private set; }

        void Awake()
        {
            items = GetComponent<PlayerItems>();
            album = GetComponent<PhotoAlbum>();
            seller = GetComponent<PhotoSeller>();
            skills = GetComponent<PlayerSkills>();
            abilities = GetComponent<PlayerAbilities>();
            modes = GetComponent<PhotoModes>();
            movement = GetComponent<PlayerMovement>();
            aim = GetComponent<PlayerAim>();
            health = GetComponent<Health>();
            travel = GetComponent<TravelLog>();
            book = GetComponent<MonsterLog>();
            quests = GetComponent<QuestLog>();
            frames = GetComponent<MyFrames>();
        }

        void Start()
        {
            items.Inventory.Changed += OnChanged;
            items.Wallet.Changed += OnMoneyChanged;
            items.Equipment.Changed += OnChanged;
            album.PhotoAdded += OnPhotoChanged;
            album.PhotoRemoved += OnPhotoChanged;
            album.PhotoDecorated += OnPhotoChanged;
            skills.Changed += OnChanged;
            abilities.Unlocked += OnAbilityChanged;
            abilities.Kept += OnAbilityChanged;
            travel.Found += OnTravelFound;
            book.Shot += OnBookChanged;
            book.Met += OnMonsterMet;
            quests.Changed += OnChanged;
            frames.Changed += OnChanged;
        }

        void OnDestroy()
        {
            if (items == null || items.Inventory == null) return;
            items.Inventory.Changed -= OnChanged;
            items.Wallet.Changed -= OnMoneyChanged;
            items.Equipment.Changed -= OnChanged;
            album.PhotoAdded -= OnPhotoChanged;
            album.PhotoRemoved -= OnPhotoChanged;
            album.PhotoDecorated -= OnPhotoChanged;
            skills.Changed -= OnChanged;
            abilities.Unlocked -= OnAbilityChanged;
            abilities.Kept -= OnAbilityChanged;
            travel.Found -= OnTravelFound;
            book.Shot -= OnBookChanged;
            book.Met -= OnMonsterMet;
            quests.Changed -= OnChanged;
            frames.Changed -= OnChanged;
        }

        void OnChanged() => Changed?.Invoke();
        void OnMoneyChanged(int _) => Changed?.Invoke();
        void OnPhotoChanged(Photo _) => Changed?.Invoke();
        void OnAbilityChanged(CameraAbilityData _) => Changed?.Invoke();
        void OnTravelFound(TravelPoint _) => Changed?.Invoke();
        void OnBookChanged(MonsterRecord _, int __) => Changed?.Invoke();
        void OnMonsterMet(MonsterRecord _) => Changed?.Invoke();

        void Update()
        {
            if (!movement.IsGrounded || movement.IsDodging || movement.IsCharging) return;
            SafePosition = transform.position;
            hasSafePosition = true;
        }

        /// <summary>セーブに残す絵（手札・装備・図鑑の写真と、目印の絵）</summary>
        public List<PhotoPicture> CollectPictures()
        {
            List<PhotoPicture> pictures = CollectPhotos().ConvertAll(photo => photo.Picture);
            foreach (TravelRecord record in travel.Records) pictures.Add(record.Picture);
            pictures.RemoveAll(picture => picture == null);
            return pictures;
        }

        /// <summary>今持っている写真（手札・装備・図鑑）</summary>
        List<Photo> CollectPhotos()
        {
            List<Photo> photos = new List<Photo>(album.Photos);
            for (int i = 0; i < items.Equipment.PhotoSlotCount; i++) photos.Add(items.Equipment.PhotoAt(i));
            foreach (MonsterRecord record in book.Records)
            {
                for (int i = 0; i < record.Page.Goals.Count; i++) photos.Add(record.PhotoAt(i));
                photos.Add(record.ElementPhoto);
            }
            photos.RemoveAll(p => p == null);
            return photos;
        }

        public void Capture(SaveData data)
        {
            data.health = health.IsDead ? health.Max : health.Current;
            data.money = items.Wallet.Money;
            foreach (StackableItemData item in items.Inventory.Items)
                data.materials.Add(new MaterialSave { id = item.Id, count = items.Inventory.CountOf(item) });

            PlayerEquipment equipment = items.Equipment;
            foreach (FrameData frame in equipment.OwnedFrames) data.frames.Add(frame.Id);
            foreach (OwnedPart part in equipment.OwnedParts)
            {
                data.parts.Add(new PartSave { id = part.Data.Id, level = part.Level });
                if (equipment.IsEquipped(part)) data.equippedParts.Add(part.Data.Id);
            }
            for (int i = 0; i < equipment.PhotoSlotCount; i++)
            {
                data.equippedPhotos.Add(new PhotoSave(equipment.PhotoAt(i)));
                data.equippedFrames.Add(equipment.FrameAt(i) != null ? equipment.FrameAt(i).Id : "");
            }

            foreach (Photo photo in album.Photos) data.hand.Add(new PhotoSave(photo));
            data.selectedPhoto = album.SelectedIndex;
            foreach (MonsterRecord record in book.Records) if (record.IsKnown) data.monsters.Add(new MonsterSave(record));
            data.skillMonster = book.Equipped != null ? book.Equipped.Page.Monster.Id : "";
            data.skillCooldown = skills.CooldownLeft;
            foreach (CameraAbilityData ability in abilities.Owned) data.abilities.Add(ability.Id);
            data.photoMode = modes.Mode != null ? modes.Mode.Id : "";
            foreach (SubjectData subject in seller.SoldSubjects)
            {
                float count = seller.SoldCount(subject);
                if (count > 0f) data.soldPhotos.Add(new SoldPhotoSave { subject = subject.Id, count = count });
            }

            foreach (TravelRecord record in travel.Records) data.travelPoints.Add(new TravelSave(record));
            data.quests.AddRange(quests.Capture());
            data.trackedQuest = quests.ChosenId;
            foreach (DecoFrame frame in frames.All) data.myFrames.Add(frame.Clone());

            // 倒れている間に終えたら、次は村から始める（場所を残さなければ、シーンに置いてある場所になる）
            data.hasPosition = hasSafePosition && !health.IsDead;
            data.position = SafePosition;
            data.yaw = transform.eulerAngles.y;
        }

        public void Restore(SaveData data, GameDataCatalog catalog, PhotoImageStore images, bool samePlace)
        {
            if (data.health > 0f) health.RestoreTo(data.health);
            foreach (MaterialSave item in data.materials) items.Inventory.Add(catalog.FindItem<StackableItemData>(item.id), item.count);
            items.Wallet.Restore(data.money);
            // 手札に持てる数は装備で変わるので、装備を先に戻す
            RestoreEquipment(data, catalog, images);
            album.Restore(ToPhotos(data.hand, catalog, images), data.selectedPhoto);
            RestoreBook(data, catalog, images);
            abilities.Restore(data.abilities.ConvertAll(catalog.FindAbility));
            modes.Select(string.IsNullOrEmpty(data.photoMode) ? null : catalog.FindAbility(data.photoMode));
            foreach (SoldPhotoSave sold in data.soldPhotos)
            {
                SubjectData subject = catalog.FindSubject(sold.subject);
                if (subject != null) seller.SetSoldCount(subject, sold.count);
            }
            travel.Restore(data.travelPoints.ConvertAll(point => point.ToRecord(images)));
            quests.Restore(data.quests, data.trackedQuest);
            frames.Restore(data.myFrames);
            if (samePlace && data.hasPosition) RestorePosition(data);
        }

        void RestoreBook(SaveData data, GameDataCatalog catalog, PhotoImageStore images)
        {
            foreach (MonsterSave save in data.monsters) save.RestoreTo(book, catalog, images);
            MonsterRecord equipped = string.IsNullOrEmpty(data.skillMonster) ? null : book.Find(data.skillMonster);
            float cooldown = data.skillCooldown;
            foreach (SkillSave save in data.skills)
            {
                PhotoSkill skill = save.ToSkill(catalog, images);
                MonsterRecord record = skill != null ? book.RestoreOld(skill) : null;
                if (record == null || equipped != null) continue;
                equipped = record;
                cooldown = save.cooldownLeft;
            }
            if (equipped != null && equipped.Skill != null) skills.Restore(equipped.Skill, cooldown);
        }

        void RestoreEquipment(SaveData data, GameDataCatalog catalog, PhotoImageStore images)
        {
            List<FrameData> frames = data.frames.ConvertAll(catalog.FindItem<FrameData>);
            frames.RemoveAll(f => f == null);

            List<OwnedPart> parts = new List<OwnedPart>();
            List<OwnedPart> equippedParts = new List<OwnedPart>();
            foreach (PartSave save in data.parts)
            {
                CameraPartData part = catalog.FindItem<CameraPartData>(save.id);
                if (part == null) continue;
                OwnedPart owned = new OwnedPart(part, save.level);
                parts.Add(owned);
                if (data.equippedParts.Contains(save.id)) equippedParts.Add(owned);
            }

            List<Photo> photos = data.equippedPhotos.ConvertAll(p => p.ToPhoto(catalog, images));
            List<FrameData> equippedFrames = data.equippedFrames.ConvertAll(id => string.IsNullOrEmpty(id) ? null : catalog.FindItem<FrameData>(id));
            items.Equipment.Restore(frames, parts, photos, equippedFrames, equippedParts);
        }

        static List<Photo> ToPhotos(List<PhotoSave> saves, GameDataCatalog catalog, PhotoImageStore images)
        {
            List<Photo> photos = saves.ConvertAll(p => p.ToPhoto(catalog, images));
            photos.RemoveAll(p => p == null);
            return photos;
        }

        void RestorePosition(SaveData data)
        {
            Vector3 position = data.position;
            // セーブのあとで地形を盛り上げていても、地面の下から始まらないようにする
            foreach (Terrain terrain in Terrain.activeTerrains)
            {
                Vector3 local = position - terrain.transform.position;
                Vector3 size = terrain.terrainData.size;
                if (local.x < 0f || local.z < 0f || local.x > size.x || local.z > size.z) continue;
                position.y = Mathf.Max(position.y, terrain.SampleHeight(position) + terrain.transform.position.y);
            }

            StandAt(position, data.yaw);
        }

        /// <summary>position に立たせて、次もここから始まるようにする</summary>
        public void StandAt(Vector3 position, float yaw)
        {
            movement.Teleport(position, yaw);
            aim.SetThirdPersonYaw(yaw);
            SafePosition = position;
            hasSafePosition = true;
        }
    }
}
