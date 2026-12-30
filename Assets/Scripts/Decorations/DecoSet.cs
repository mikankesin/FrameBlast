using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Decorations
{
    /// <summary>
    /// デコに使えるものの一覧。スタンプ・フレーム・柄は、Assets/Art/Decorations の画像を足したり消したりすると、自動でそろう（DecoSetUpdater）。
    /// 色はセーブに番号で残るので、並びを変えない。足すときは最後に足す。
    /// </summary>
    [CreateAssetMenu(fileName = "DecoSet", menuName = "FrameBlast/デコの一覧")]
    public class DecoSet : ScriptableObject
    {
        [Header("絵（画像から自動でそろう）")]
        [SerializeField] List<DecoPicture> stamps = new List<DecoPicture>();
        [SerializeField] List<DecoPicture> frames = new List<DecoPicture>();
        [SerializeField] List<DecoPicture> patterns = new List<DecoPicture>();

        [Header("色と太さ")]
        [SerializeField] Color[] colors = { Color.white };
        [Tooltip("ペンの太さ（写真の縦を 1 として）")]
        [SerializeField] float[] penWidths = { 0.012f, 0.024f, 0.045f };

        [Header("フレーム")]
        [Tooltip("始めから選べる、柄から作ったフレーム")]
        [SerializeField] List<DecoFrame> readyFrames = new List<DecoFrame>();
        [Tooltip("いちばん細いとき・太いときの幅（写真の縦を 1 として）")]
        [SerializeField] Vector2 frameWidth = new Vector2(0.03f, 0.19f);
        [Tooltip("四隅に付けるスタンプの大きさ（写真の縦を 1 として）")]
        [SerializeField, Range(0.05f, 0.5f)] float cornerSize = 0.21f;

        [Header("描き方")]
        [Tooltip("FrameBlast/PhotoDecoration")]
        [SerializeField] Shader shader;

        DecoPainter painter;

        public IReadOnlyList<DecoPicture> Stamps => stamps;
        public IReadOnlyList<DecoPicture> Frames => frames;
        public IReadOnlyList<DecoPicture> Patterns => patterns;
        public IReadOnlyList<Color> Colors => colors;
        public IReadOnlyList<float> PenWidths => penWidths;
        public IReadOnlyList<DecoFrame> ReadyFrames => readyFrames;
        public float CornerSize => cornerSize;

        /// <summary>写真にデコを描くもの</summary>
        public DecoPainter Painter => painter ??= new DecoPainter(this, shader);

        /// <summary>フレームの太さ（0〜1）を、写真の縦を 1 とした幅に直す</summary>
        public float FrameWidth(float amount) => Mathf.Lerp(frameWidth.x, frameWidth.y, amount);

        public Color ColorAt(int index) => colors[Mathf.Clamp(index, 0, colors.Length - 1)];

        // 画像を消したあとの古いセーブでは見つからないことがある。そのときは null を返し、描かずに飛ばす
        public Texture2D FindStamp(string id) => Find(stamps, id);
        public Texture2D FindFrame(string id) => Find(frames, id);
        public Texture2D FindPattern(string id) => Find(patterns, id);

        static Texture2D Find(List<DecoPicture> pictures, string id) => pictures.Find(p => p.Id == id)?.Texture;

        void OnDisable()
        {
            painter?.Dispose();
            painter = null;
        }
    }
}
