using FrameBlast.Combat;
using UnityEngine;

namespace FrameBlast.Effects
{
    /// <summary>体のまわりを回る、属性の色の結晶。属性をまとっている敵の目印に使う。割れると飛び散って消える</summary>
    public class ElementAura : MonoBehaviour
    {
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int EmissiveColorId = Shader.PropertyToID("_EmissiveColor");

        [Tooltip("回す結晶をまとめたもの")]
        [SerializeField] Transform ring;
        [SerializeField] Renderer[] crystals = new Renderer[0];
        [Tooltip("結晶ごとに決まった属性があるとき、crystals と同じ順に入れる。まとっている属性の結晶だけが、大きく光る。空なら、全部をまとった属性の色にする")]
        [SerializeField] Element[] ownElements = new Element[0];
        [Tooltip("回る速さ（度/秒）")]
        [SerializeField] float spinSpeed = 70f;
        [Tooltip("上下にゆれる幅（m）")]
        [SerializeField, Min(0f)] float bobHeight = 0.08f;
        [Tooltip("光の強さ")]
        [SerializeField, Min(0f)] float emission = 4f;
        [Tooltip("出てくる・飛び散るのにかかる時間（秒）")]
        [SerializeField, Min(0.01f)] float changeTime = 0.35f;
        [Tooltip("飛び散るときの広がり")]
        [SerializeField, Min(1f)] float burstScale = 2.2f;

        /// <summary>まとっていない属性の結晶の、光の強さと大きさ（倍率）</summary>
        const float DimScale = 0.12f;
        const float SmallScale = 0.7f;
        const float LargeScale = 1.35f;

        MaterialPropertyBlock block;
        Element worn;
        Vector3 ringPosition;
        bool isShown;
        float level;

        void Awake()
        {
            block = new MaterialPropertyBlock();
            ringPosition = ring.localPosition;
            ring.gameObject.SetActive(false);
        }

        /// <summary>element の色の結晶を出す。もう出ていれば、色を変える</summary>
        public void Show(Element element)
        {
            worn = element;
            Color color = ElementColors.For(element);
            foreach (Renderer crystal in crystals)
            {
                if (HasOwnElements) break;
                block.SetColor(BaseColorId, color);
                block.SetColor(EmissiveColorId, color.linear * emission);
                crystal.SetPropertyBlock(block);
            }
            for (int i = 0; HasOwnElements && i < crystals.Length; i++)
            {
                block.SetColor(EmissiveColorId, Color.white * (ownElements[i] == element ? emission : emission * DimScale));
                crystals[i].SetPropertyBlock(block);
            }
            isShown = true;
            level = 0f;
            ring.gameObject.SetActive(true);
        }

        bool HasOwnElements => ownElements.Length > 0;

        float SizeOf(int index) => !HasOwnElements ? 1f : ownElements[index] == worn ? LargeScale : SmallScale;

        /// <summary>飛び散らせて消す</summary>
        public void Shatter()
        {
            isShown = false;
        }

        void Update()
        {
            if (!ring.gameObject.activeSelf) return;
            level = Mathf.MoveTowards(level, isShown ? 1f : 0f, Time.deltaTime / changeTime);
            if (!isShown && level <= 0f)
            {
                ring.gameObject.SetActive(false);
                return;
            }
            ring.Rotate(0f, spinSpeed * Time.deltaTime * (isShown ? 1f : 4f), 0f, Space.Self);
            ring.localPosition = ringPosition + Vector3.up * (Mathf.Sin(Time.time * 2f) * bobHeight);
            // 出るときは内側から広がり、飛び散るときは外へ広がりながら小さくなる
            ring.localScale = Vector3.one * (isShown ? Mathf.SmoothStep(0.3f, 1f, level) : Mathf.Lerp(burstScale, 1f, level));
            float size = Mathf.Max(0.01f, level);
            for (int i = 0; i < crystals.Length; i++) crystals[i].transform.parent.localScale = Vector3.one * (size * SizeOf(i));
        }
    }
}
