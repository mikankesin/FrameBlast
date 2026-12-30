using System;
using System.Collections.Generic;
using System.Linq;
using FrameBlast.Combat;
using FrameBlast.Enemies;
using FrameBlast.Equipment;
using FrameBlast.Items;
using FrameBlast.Photography;
using FrameBlast.Player;
using FrameBlast.Skills;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FrameBlast.EditorTools
{
    /// <summary>どのタブに、どの数字を並べるか。列を増やすときは、ここに足す</summary>
    static class BalancePages
    {
        const string DataFolder = "Assets/Data";
        static readonly string[] EnemyFolders = { "Assets/Prefabs/Enemies", "Assets/Prefabs/Bosses" };
        const string PlayerPrefab = "Assets/Prefabs/Player/PlayerRig.prefab";
        /// <summary>テスト用の被写体の、ファイル名の始まり</summary>
        const string TestPrefix = "Test";

        /// <summary>弾・突進・雲のほかの、攻撃の名前（アニメーションの名前 → 日本語）</summary>
        static readonly Dictionary<string, string> AttackNames = new Dictionary<string, string>
        {
            { "Lunge", "体当たり" }, { "Headbutt", "頭突き" }, { "Punch", "パンチ" }, { "Bite", "かみつき" }, { "Stretch", "体を伸ばす攻撃" },
            { "Slam", "地面をたたく" }, { "Beam", "光の線" },
        };

        public static List<BalancePage> Create() => new List<BalancePage>
        {
            Enemies(), EnemyAttacks(), Photos(), Reactions(), Skills(), Items(), Offers(),
            new BalancePage("決まり", "構図のコンボ・属性・撮影・装備の決まり。ゲーム全体に効く数字。", RuleRows),
            new BalancePage("プレイヤー", "体力・動き・コイン。", PlayerRows),
        };

        // ---- 敵 ----

        static BalancePage Enemies() => new BalancePage("敵", "体力や動き。体力の少ない順。", EnemyRows,
            BalanceColumn.Show("属性", row => ElementName(row.Find<SubjectData>("element")), 46f),
            BalanceColumn.Edit<Health>("体力", "maxHealth"),
            BalanceColumn.Edit<EnemyData>("追う速さ", "chaseSpeed"),
            BalanceColumn.Edit<EnemyData>("気づく距離", "sightRange"),
            BalanceColumn.Edit<EnemyData>("知らせる距離", "alertRadius", 84f),
            BalanceColumn.Edit<EnemyData>("ひるむ時間", "flinchTime"),
            BalanceColumn.Edit<EnemyData>("次のひるみ", "flinchCooldown"),
            BalanceColumn.Edit<EnemyData>("転倒の時間", "downTime"),
            BalanceColumn.Edit<EnemyData>("押される速さ", "knockback", 84f),
            BalanceColumn.Edit<MoneyDropper>("コイン", "amount", 110f));

        static List<BalanceRow> EnemyRows()
        {
            return EnemyPrefabs().Select(prefab =>
            {
                SubjectData subject = prefab.GetComponent<PhotoSubject>().Data;
                return AddComponents(new BalanceRow(subject.DisplayName, prefab).Add("敵の性格", prefab.GetComponent<EnemyBrain>().Data).Add("写真", subject), prefab);
            }).ToList();
        }

        static BalancePage EnemyAttacks() => new BalancePage("敵の攻撃", "攻撃 1 つが 1 行。弾の速さや雲の広さは、行を選ぶと下に出る。", AttackRows,
            BalanceColumn.Edit<EnemyAttack>("ダメージ", "damage"),
            BalanceColumn.Edit<EnemyAttack>("使える距離", "range", 116f),
            BalanceColumn.Edit<EnemyAttack>("次までの時間", "cooldown", 116f),
            BalanceColumn.Edit<EnemyAttack>("かかる時間", "duration"),
            BalanceColumn.Edit<EnemyAttack>("向き続ける", "trackTime"),
            BalanceColumn.Edit<EnemyAttack>("動きの速さ", "animationSpeed"),
            BalanceColumn.Edit<EnemyAttack>("突進の速さ", "dashSpeed"),
            BalanceColumn.Edit<EnemyAttack>("続けて撃つ", "shotCount"),
            BalanceColumn.Edit<EnemyAttack>("横に並べる", "fanCount"));

        static List<BalanceRow> AttackRows()
        {
            List<BalanceRow> rows = new List<BalanceRow>();
            foreach (GameObject prefab in EnemyPrefabs())
            {
                string enemy = prefab.GetComponent<PhotoSubject>().Data.DisplayName;
                foreach (EnemyAttack attack in prefab.GetComponents<EnemyAttack>())
                {
                    BalanceRow row = new BalanceRow($"{enemy}：{AttackName(attack)}", prefab).Add("攻撃", attack);
                    AddReferenced(row, attack);
                    rows.Add(row);
                }
            }
            return rows;
        }

        /// <summary>同じ敵が 2 種類の弾を撃つことがあるので、数で見分ける</summary>
        static string ShotName(EnemyAttack attack)
        {
            using SerializedObject serialized = new SerializedObject(attack);
            int shots = serialized.FindProperty("shotCount").intValue;
            int fan = serialized.FindProperty("fanCount").intValue;
            return "弾" + (shots > 1 ? $"（{shots} 連射）" : "") + (fan > 1 ? $"（{fan} 方向）" : "");
        }

        static string AttackName(EnemyAttack attack)
        {
            switch (attack)
            {
                case EnemyShootAttack _: return ShotName(attack);
                case EnemyDashAttack _: return "突進";
                case EnemyCloudAttack _: return "雲";
                case EnemyRainAttack _: return "時間差の雨";
                case EnemyArcSweepAttack _: return "なぎ払い";
                case EnemyLineTrailAttack _: return "柱の列";
                case EnemyVortexAttack _: return "吸い込み渦";
                case EnemyBoomerangAttack _: return "ブーメラン";
                case EnemyFrameZoneAttack _: return "写真の枠";
                default: return AttackNames.TryGetValue(attack.AnimationState, out string name) ? name : attack.AnimationState;
            }
        }

        // ---- 写真・反応・スキル・アイテム ----

        static BalancePage Photos() => new BalancePage("写真", "被写体ごとの、写真の強さと値段。どれも、写りの良さで変わる（倍率は「決まり」のタブ）。", PhotoRows,
            BalanceColumn.Show("種類", row => BalanceValue.NameOf(((SubjectData)row.Asset).Kind), 70f),
            BalanceColumn.Edit<SubjectData>("属性", "element", 90f),
            BalanceColumn.Edit<SubjectData>("威力", "power"),
            BalanceColumn.Edit<SubjectData>("装備の攻撃", "equipAttack"),
            BalanceColumn.Edit<SubjectData>("装備の速さ", "equipSpeed"),
            BalanceColumn.Edit<SubjectData>("売値", "sellPrice"));

        static List<BalanceRow> PhotoRows()
        {
            return Load<SubjectData>(DataFolder).Where(subject => !subject.name.StartsWith(TestPrefix, StringComparison.Ordinal))
                .OrderBy(subject => subject.Kind).ThenBy(subject => subject.Power)
                .Select(subject =>
                {
                    BalanceRow row = new BalanceRow(subject.DisplayName, subject).Add("写真", subject);
                    AddReferenced(row, subject);
                    return row;
                }).ToList();
        }

        static BalancePage Reactions() => new BalancePage("属性の反応", "範囲や数が 0 の部品は使わない。時間は、写りの良さがいちばん良いときの秒数。", ReactionRows,
            BalanceColumn.Show("組み合わせ", row => PairName((ElementReaction)row.Asset), 76f),
            BalanceColumn.Edit<ElementReaction>("倍率", "damageMultiplier", 60f),
            BalanceColumn.Edit<ElementReaction>("範囲ダメージ", "areaDamage", 84f),
            BalanceColumn.Edit<ElementReaction>("足す割合", "areaDamageRatio"),
            BalanceColumn.Edit<ElementReaction>("爆発の広さ", "burstRadius"),
            BalanceColumn.Edit<ElementReaction>("吹き飛ばす", "knockback"),
            BalanceColumn.Edit<ElementReaction>("吸い込み", "pullRadius"),
            BalanceColumn.Edit<ElementReaction>("色の広がり", "spreadRadius"),
            BalanceColumn.Edit<ElementReaction>("連鎖の数", "chainCount"),
            BalanceColumn.Edit<ElementReaction>("連鎖の距離", "chainRange"),
            BalanceColumn.Edit("凍結", row => GrantTime(row, ElementCondition.Frozen), 60f),
            BalanceColumn.Edit("感電", row => GrantTime(row, ElementCondition.Shocked), 60f),
            BalanceColumn.Edit("足止め", row => GrantTime(row, ElementCondition.Snared), 60f),
            BalanceColumn.Edit("防御ダウン", row => GrantTime(row, ElementCondition.Weakened)));

        static List<BalanceRow> ReactionRows()
        {
            return Load<ElementReaction>(DataFolder).Select(reaction => new BalanceRow(reaction.DisplayName, reaction).Add("反応", reaction)).ToList();
        }

        /// <summary>反応が付ける効果の時間。その効果を付けない反応なら null</summary>
        static SerializedProperty GrantTime(BalanceRow row, ElementCondition condition)
        {
            SerializedProperty grants = row.Find<ElementReaction>("grants");
            for (int i = 0; i < grants.arraySize; i++)
            {
                SerializedProperty grant = grants.GetArrayElementAtIndex(i);
                if (grant.FindPropertyRelative("condition").intValue == (int)condition) return grant.FindPropertyRelative("duration");
            }
            return null;
        }

        static BalancePage Skills() => new BalancePage("技", "技の写真の威力。モンスターの写真の威力にかける。技の広さや速さは、行を選ぶと下に出る。", SkillRows,
            BalanceColumn.Show("もとの敵", SkillSources, 130f),
            BalanceColumn.Edit<SkillData>("威力の倍率", "powerScale"));

        static List<BalanceRow> SkillRows()
        {
            return Load<SkillData>(DataFolder).OrderBy(skill => skill.DisplayName).Select(skill =>
            {
                BalanceRow row = new BalanceRow(skill.DisplayName, skill).Add("技", skill);
                if (skill.Effect == null) return row;
                AddComponents(row, skill.Effect.gameObject);
                foreach (MonoBehaviour part in GameParts(skill.Effect.gameObject)) AddReferenced(row, part);
                return row;
            }).ToList();
        }

        static string SkillSources(BalanceRow row)
        {
            return string.Join("・", Load<SubjectData>(DataFolder).Where(((SkillData)row.Asset).ComesFrom).Select(subject => subject.DisplayName).DefaultIfEmpty("−"));
        }

        static BalancePage Items() => new BalancePage("アイテム", "素材・回復薬・フレーム・カメラの部品。部品の効果と強化の費用は、行を選ぶと下に出る。", ItemRows,
            BalanceColumn.Show("種類", row => ItemKindName((ItemData)row.Asset), 90f),
            BalanceColumn.Edit<ItemData>("売値", "sellPrice"),
            BalanceColumn.Edit<ItemData>("回復量", "healAmount"),
            BalanceColumn.Edit<ItemData>("還元率", "rate"),
            BalanceColumn.Edit<ItemData>("最大の Lv", "maxLevel"));

        static List<BalanceRow> ItemRows()
        {
            return Load<ItemData>(DataFolder).OrderBy(item => ItemKindName(item)).Select(item => new BalanceRow(item.DisplayName, item).Add("アイテム", item)).ToList();
        }

        static BalancePage Offers() => new BalancePage("お店と作業台", "お店の値段と、作業台で作るときの費用。素材の数は、行を選ぶと下に出る。品物を増やすときは「データを選ぶ」から。", OfferRows,
            BalanceColumn.Show("場所", row => PlaceName((ItemOfferList)row.Asset), 70f),
            BalanceColumn.Edit("コイン", row => InPart(row, "money")),
            BalanceColumn.Edit("もらえる数", row => InPart(row, "count")),
            BalanceColumn.Show("素材", OfferCosts, 260f));

        static List<BalanceRow> OfferRows()
        {
            return Load<ItemOfferList>(DataFolder).OrderBy(PlaceName).SelectMany(list => list.Offers.Select((offer, index) =>
                new BalanceRow(offer.Item != null ? offer.Item.DisplayName : "（空）", list).Add("費用", list, $"offers.Array.data[{index}]"))).ToList();
        }

        /// <summary>並びの 1 件だけを見せる行の、その件の中の name の項目</summary>
        static SerializedProperty InPart(BalanceRow row, string name) => row.Parts[0].Serialized.FindProperty($"{row.Parts[0].Root}.{name}");

        static string PlaceName(ItemOfferList list) => list.name == "WorkbenchRecipes" ? "作業台" : "お店";

        static string OfferCosts(BalanceRow row)
        {
            SerializedProperty costs = InPart(row, "costs");
            if (costs == null || costs.arraySize == 0) return "−";
            return string.Join("・", Enumerable.Range(0, costs.arraySize).Select(costs.GetArrayElementAtIndex)
                .Select(cost => $"{(cost.FindPropertyRelative("material").objectReferenceValue as ItemData)?.DisplayName} ×{cost.FindPropertyRelative("count").intValue}"));
        }

        // ---- 表にしないもの ----

        static List<BalanceRow> RuleRows()
        {
            GameObject player = LoadPlayer();
            List<BalanceRow> rows = new List<BalanceRow>
            {
                new BalanceRow("写真の攻撃とコンボ", player)
                    .Add("構図のコンボ", Part<PhotoLauncher>(player), "comboRules", "qualityDamageRange", "environmentDamageScale", "fireCooldown", "aimRange", "aimAssistAngle"),
            };
            foreach (ElementRules rules in Load<ElementRules>(DataFolder)) rows.Add(new BalanceRow("属性", rules).Add("属性の決まり", rules));
            rows.Add(new BalanceRow("撮影", player).Add("カメラ", Part<PhotoCamera>(player)).Add("アルバム", Part<PhotoAlbum>(player)));
            rows.Add(new BalanceRow("写真の装備", player).Add("装備", Part<PlayerEquipment>(player)));
            rows.Add(new BalanceRow("写真を売る", player).Add("売る", Part<PhotoSeller>(player)));
            foreach (SkillRecipeBook book in Load<SkillRecipeBook>(DataFolder)) rows.Add(new BalanceRow("技", book).Add("技の写真の決まり", book));
            return rows;
        }

        static List<BalanceRow> PlayerRows()
        {
            GameObject player = LoadPlayer();
            return new List<BalanceRow>
            {
                new BalanceRow("体力", player)
                    .Add("体力", Part<Health>(player)).Add("自然回復", Part<PlayerRegeneration>(player))
                    .Add("攻撃を受けたとき", Part<PlayerHitReceiver>(player), "invincibleTime").Add("倒れたとき", Part<PlayerDefeat>(player)),
                new BalanceRow("動き", player).Add("歩く・走る・跳ぶ・よける", Part<PlayerMovement>(player)),
                new BalanceRow("アイテムとお金", player)
                    .Add("お金", Part<PlayerWallet>(player)).Add("拾う", Part<ItemCollector>(player))
                    .Add("カメラで拾う", Part<ItemLockOn>(player), "range").Add("回復薬", Part<HealingItemUser>(player)),
            };
        }

        // ---- 探す ----

        static IEnumerable<GameObject> EnemyPrefabs()
        {
            return AssetDatabase.FindAssets("t:Prefab", EnemyFolders)
                .Select(guid => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(prefab => prefab.GetComponent<EnemyBrain>() != null)
                .OrderBy(prefab => prefab.GetComponent<Health>().Max);
        }

        static IEnumerable<T> Load<T>(string folder) where T : Object
        {
            return AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { folder }).Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)));
        }

        static GameObject LoadPlayer() => AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefab);

        static T Part<T>(GameObject prefab) where T : Component => prefab.GetComponentInChildren<T>(true);

        /// <summary>このゲームの部品だけ</summary>
        static IEnumerable<MonoBehaviour> GameParts(GameObject prefab)
        {
            return prefab.GetComponentsInChildren<MonoBehaviour>(true)
                .Where(part => part != null && (part.GetType().Namespace ?? "").StartsWith("FrameBlast.", StringComparison.Ordinal));
        }

        static BalanceRow AddComponents(BalanceRow row, GameObject prefab)
        {
            foreach (MonoBehaviour part in GameParts(prefab))
            {
                string title = PartName(part);
                if (title != null) row.Add(title, part);
            }
            return row;
        }

        /// <summary>source が使う別のプレハブ（弾・雲・仲間など）の部品も、行に加える</summary>
        static void AddReferenced(BalanceRow row, Object source)
        {
            using SerializedObject serialized = new SerializedObject(source);
            SerializedProperty property = serialized.GetIterator();
            while (property.NextVisible(true))
            {
                if (property.propertyType != SerializedPropertyType.ObjectReference || !(property.objectReferenceValue is MonoBehaviour used)) continue;
                bool isOther = !(source is Component own) || used.transform.root != own.transform.root;
                string space = used.GetType().Namespace;
                if (isOther && space != "FrameBlast.Effects" && space != "FrameBlast.Items") AddComponents(row, used.transform.root.gameObject);
            }
        }

        // ---- 名前 ----

        /// <summary>部品の見出し。強さに関わらない部品なら null（見せない）</summary>
        static string PartName(MonoBehaviour part)
        {
            switch (part)
            {
                case Health _: return "体力";
                case EnemyMotor _: return "敵の動き";
                case EnemyAttack attack: return "攻撃：" + AttackName(attack);
                case EnemyGuard _: return "守り";
                case EnemyAmbush _: return "待ちぶせ";
                case EnemyHitStop _: return "強い一撃で止まる";
                case EnemySenses _: return "目";
                case MoneyDropper _: return "落とすコイン";
                case ItemDropper _: return "落とす素材";
                case Projectile _: return "弾";
                case LingeringCloud _: return "雲";
                case Companion _: return "仲間";
                case SkillEffect _: return "技";
                default: return null;
            }
        }

        static string ElementName(SerializedProperty element) => element != null ? ElementName((Element)element.intValue) : "";

        static string ElementName(Element element) => element == Element.None ? "−" : BalanceValue.NameOf(element);

        static string PairName(ElementReaction reaction) => reaction.Third != Element.None ? "3 色" : $"{ElementName(reaction.First)} × {ElementName(reaction.Second)}";

        static string ItemKindName(ItemData item)
        {
            switch (item)
            {
                case MaterialItemData _: return "素材";
                case HealingItemData _: return "回復";
                case CameraPartData _: return "カメラの部品";
                case FrameData _: return "フレーム";
                default: return "";
            }
        }
    }
}
