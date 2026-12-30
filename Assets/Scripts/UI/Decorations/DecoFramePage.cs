using System;
using System.Collections.Generic;
using FrameBlast.Decorations;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>
    /// デコの画面の、フレームを選ぶページ。始めからあるフレームとマイフレームが並び、下で自分のフレームを作れる。
    /// 見本には、今デコしている写真が入る。
    /// </summary>
    public class DecoFramePage : MonoBehaviour
    {
        const int SampleWidth = 192;

        [SerializeField] DecoSet set;
        [SerializeField] MyFrames myFrames;
        [SerializeField] DecoCellView cellPrefab;
        [SerializeField] RectTransform container;
        [SerializeField] DecoFrameMaker maker;
        [SerializeField] UiSoundSet sounds;

        readonly List<DecoCellView> cells = new List<DecoCellView>();
        readonly List<RenderTexture> samples = new List<RenderTexture>();
        readonly List<DecoFrame> frames = new List<DecoFrame>();
        DecoEditor editor;
        Texture sampleSource;
        int sampledCount;
        bool isDirty;

        /// <summary>使う前に 1 度呼ぶ</summary>
        public void Bind(DecoEditor editor)
        {
            this.editor = editor;
            maker.Changed += editor.SetFrame;
            maker.KeepClicked += ToggleKept;
        }

        void OnDestroy()
        {
            foreach (RenderTexture sample in samples)
            {
                sample.Release();
                Destroy(sample);
            }
        }

        /// <summary>今の写真とフレームに合わせて、表示を直す。開いていなければ、次に開いたときに直す</summary>
        public void Refresh() => isDirty = true;

        void LateUpdate()
        {
            if (!isDirty || editor.Photo == null) return;
            isDirty = false;
            Texture source = editor.Photo.Picture.Original;
            if (source != sampleSource || sampledCount != Count) MakeSamples(source);
            for (int i = 0; i < frames.Count; i++) cells[i].SetSelected(frames[i].Matches(editor.Current.frame));
            maker.Show(editor.Current.frame);
        }

        /// <summary>並べるフレームの数（始めの 1 つは「なし」）</summary>
        int Count => 1 + set.ReadyFrames.Count + set.Frames.Count + myFrames.All.Count;

        void MakeSamples(Texture source)
        {
            sampleSource = source;
            sampledCount = Count;
            frames.Clear();
            frames.Add(new DecoFrame());
            // 自分で作ったものを、すぐ選べるように前に出す
            frames.AddRange(myFrames.All);
            int ready = frames.Count;
            frames.AddRange(set.ReadyFrames);
            foreach (DecoPicture picture in set.Frames) frames.Add(new DecoFrame { image = picture.Id });

            for (int i = 0; i < frames.Count; i++)
            {
                if (i == cells.Count) AddCell(i);
                set.Painter.Paint(source, new PhotoDecoration { frame = frames[i] }, samples[i]);
                cells[i].gameObject.SetActive(true);
                cells[i].Show(samples[i]);
                cells[i].SetBadge(i > 0 && i < ready);
            }
            for (int i = frames.Count; i < cells.Count; i++) cells[i].gameObject.SetActive(false);
        }

        void AddCell(int index)
        {
            DecoCellView cell = Instantiate(cellPrefab, container);
            cell.Chosen += _ => editor.SetFrame(frames[index]);
            cells.Add(cell);
            RenderTexture sample = new RenderTexture(SampleWidth, Mathf.RoundToInt(SampleWidth / DecoPainter.Aspect), 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { name = "FrameSample" };
            sample.Create();
            samples.Add(sample);
        }

        void ToggleKept()
        {
            DecoFrame frame = editor.Current.frame;
            if (myFrames.Contains(frame))
            {
                myFrames.Remove(frame);
                sounds.Play(UiSound.Unequip);
            }
            else sounds.Play(myFrames.Add(frame) ? UiSound.Craft : UiSound.Error);
            // 消して足したときは数が同じになるので、必ず作り直す
            sampledCount = 0;
            Refresh();
        }
    }
}
