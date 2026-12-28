using System.Collections.Generic;
using FrameBlast.Audio;
using FrameBlast.Effects;
using UnityEngine;

namespace FrameBlast.Combat
{
    /// <summary>
    /// 2 つの属性で起きる反応 1 つ分。爆発・吸い込み・連鎖などの部品を、組み合わせて作る。
    /// 使わない部品は、範囲や数を 0 にする。
    /// </summary>
    [CreateAssetMenu(fileName = "Reaction", menuName = "FrameBlast/属性/反応")]
    public class ElementReaction : ScriptableObject
    {
        [Header("組み合わせ（順番は関係ない）")]
        [Tooltip("1 つめの属性")]
        [SerializeField] Element first;
        [Tooltip("2 つめの属性")]
        [SerializeField] Element second;
        [Tooltip("3 つめの属性。3 色をまとめて撃つ技だけに使う（2 色の反応なら「なし」）")]
        [SerializeField] Element third;
        [SerializeField] string displayName;
        [Tooltip("混ざって生まれる色。エフェクトと、ダメージの数字に使う")]
        [SerializeField] Color color = Color.white;

        [Header("当たった相手")]
        [Tooltip("反応を起こした攻撃のダメージの倍率")]
        [SerializeField, Min(1f)] float damageMultiplier = 1f;
        [Tooltip("付ける効果")]
        [SerializeField] ConditionGrant[] grants = new ConditionGrant[0];
        [Tooltip("守りを崩すか")]
        [SerializeField] bool breaksGuard;
        [Tooltip("押しつぶして倒れさせる時間（秒）。0 なら倒れない。ボスには効かない")]
        [SerializeField, Min(0f)] float toppleTime;
        [Tooltip("影の焼き付けか。相手の色を消さずに、長く・強くする")]
        [SerializeField] bool etchesBase;

        [Header("範囲のダメージ（爆発と連鎖で共通）")]
        [Tooltip("範囲のダメージの属性。当たった音に使う。下地は付かない")]
        [SerializeField] Element areaElement;
        [Tooltip("いつも入るダメージ。属性の効き目で変わる")]
        [SerializeField, Min(0f)] float areaDamage;
        [Tooltip("足すダメージ。反応を起こした攻撃のダメージ（コンボの倍率をかける前）にかける割合")]
        [SerializeField, Range(0f, 1f)] float areaDamageRatio;

        [Header("爆発")]
        [Tooltip("届く距離（m）。0 なら爆発しない。当たった相手も巻き込む")]
        [SerializeField, Min(0f)] float burstRadius;
        [Tooltip("吹き飛ばす距離（m）")]
        [SerializeField, Min(0f)] float knockback;

        [Header("吸い込み")]
        [Tooltip("届く距離（m）。0 なら吸い込まない")]
        [SerializeField, Min(0f)] float pullRadius;
        [Tooltip("先に吸い込んで、集めてから爆発させるか。そうでなければ、爆発のあとに吸い込む")]
        [SerializeField] bool pullsFirst;
        [Tooltip("爆発と吸い込みの間の時間（秒）")]
        [SerializeField, Min(0f)] float pullDelay = 0.3f;
        [Tooltip("中心からどれだけ離して止めるか（m）。小さすぎると、敵どうしが重なる")]
        [SerializeField, Min(0f)] float pullKeepDistance = 1.2f;

        [Header("まわりに色を付ける")]
        [Tooltip("付ける属性。「なし」なら付けない。もう色が付いている敵には付かない")]
        [SerializeField] Element spreadElement;
        [Tooltip("届く距離（m）")]
        [SerializeField, Min(0f)] float spreadRadius;
        [Tooltip("当たった相手にも付けるか")]
        [SerializeField] bool spreadsToOrigin;

        [Header("連鎖")]
        [Tooltip("伝わる敵の数。0 なら連鎖しない")]
        [SerializeField, Min(0)] int chainCount;
        [Tooltip("次の敵へ届く距離（m）")]
        [SerializeField, Min(0f)] float chainRange = 6f;
        [Tooltip("次の敵へ伝わるまでの時間（秒）")]
        [SerializeField, Min(0f)] float chainStep = 0.07f;
        [Tooltip("伝わった敵がしびれる時間（秒、効き目が最大のとき）")]
        [SerializeField, Min(0f)] float chainStun = 0.8f;
        [Tooltip("敵と敵の間に走る稲妻")]
        [SerializeField] LightningArc chainArc;

        [Header("見た目と音")]
        [SerializeField] ReactionEffect[] effects = new ReactionEffect[0];
        [Tooltip("反応が起きたときに鳴らす音。全部を同時に鳴らす")]
        [SerializeField] SoundData[] sounds = new SoundData[0];

        public string DisplayName => displayName;
        public Element First => first;
        public Element Second => second;
        public Color Color => color;
        public float DamageMultiplier => damageMultiplier;
        public IReadOnlyList<ConditionGrant> Grants => grants;
        public bool BreaksGuard => breaksGuard;
        public float ToppleTime => toppleTime;
        public bool EtchesBase => etchesBase;
        public Element AreaElement => areaElement;
        public float BurstRadius => burstRadius;
        public float Knockback => knockback;
        public float PullRadius => pullRadius;
        public bool PullsFirst => pullsFirst;
        public float PullDelay => pullDelay;
        public float PullKeepDistance => pullKeepDistance;
        public Element SpreadElement => spreadElement;
        public float SpreadRadius => spreadRadius;
        public bool SpreadsToOrigin => spreadsToOrigin;
        public int ChainCount => chainCount;
        public float ChainRange => chainRange;
        public float ChainStep => chainStep;
        public float ChainStun => chainStun;
        public LightningArc ChainArc => chainArc;
        public IReadOnlyList<ReactionEffect> Effects => effects;
        public IReadOnlyList<SoundData> Sounds => sounds;

        /// <summary>混ざる 3 つ目の色。2 色の反応なら None</summary>
        public Element Third => third;

        /// <summary>組み合わせのうち、element ではないほうの属性</summary>
        public Element PartnerOf(Element element) => first == element ? second : first;

        public bool IsFor(Element a, Element b) => (first == a && second == b) || (first == b && second == a);

        /// <summary>この効果を付ける反応か</summary>
        public bool Causes(ElementCondition condition)
        {
            foreach (ConditionGrant grant in grants)
            {
                if ((grant.condition & condition) != 0) return true;
            }
            return false;
        }

        /// <summary>爆発や連鎖で、1 体に入るダメージ</summary>
        public float AreaDamage(in Hit trigger, float potencyScale) => areaDamage * potencyScale + trigger.BaseDamage * areaDamageRatio;
    }
}
