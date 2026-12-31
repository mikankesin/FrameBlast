using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace FrameBlast.EditorTools
{
    /// <summary>
    /// 人型の動き 1 つ分。関節の曲がり（マッスル）と腰の位置を、1 周を等分した値で持つ。
    /// 時間は 0〜1（1 周）で表す。指・手足の IK の値は持たない。
    /// </summary>
    class BodyMotion
    {
        /// <summary>1 周を何等分するか</summary>
        const int Samples = 64;

        /// <summary>足並みをそろえる目印。値が大きいほど、脚が後ろにある</summary>
        const string SwingLeg = "Left Upper Leg Front-Back";

        static readonly string[] ArmParts = { "Shoulder", "Arm", "Forearm", "Hand" };

        readonly Dictionary<string, float[]> values = new Dictionary<string, float[]>();

        public float Length { get; private set; }

        BodyMotion(float length) => Length = length;

        // ---- 読む・書く ----

        public static BodyMotion Load(string path)
        {
            AnimationClip clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__"));
            if (clip == null) throw new ArgumentException($"動きが見つからない：{path}");

            var motion = new BodyMotion(clip.length);
            foreach (EditorCurveBinding binding in AnimationUtility.GetCurveBindings(clip))
            {
                if (binding.type != typeof(Animator) || !IsBody(binding.propertyName)) continue;
                AnimationCurve curve = AnimationUtility.GetEditorCurve(clip, binding);
                motion.values[binding.propertyName] = Fill(t => curve.Evaluate(t * clip.length));
            }
            motion.FixRootSign();
            return motion;
        }

        static bool IsBody(string name) => name.StartsWith("RootT.") || name.StartsWith("RootQ.") || Array.IndexOf(HumanTrait.MuscleName, name) >= 0 && !IsFinger(name);

        static bool IsFinger(string name) => name.Contains("Thumb") || name.Contains("Index") || name.Contains("Middle") || name.Contains("Ring") || name.Contains("Little");

        /// <summary>path に書き出す。前に作ったものがあれば、つながりを保ったまま中身だけ替える</summary>
        public void Save(string path, bool loop)
        {
            var clip = new AnimationClip { name = System.IO.Path.GetFileNameWithoutExtension(path), frameRate = 60f };
            foreach (KeyValuePair<string, float[]> pair in values)
            {
                var keys = new Keyframe[Samples + 1];
                float step = Length / Samples;
                for (int i = 0; i <= Samples; i++)
                {
                    float before = loop || i > 0 ? pair.Value[Wrap(i - 1)] : pair.Value[0];
                    float after = loop || i < Samples - 1 ? pair.Value[Wrap(i + 1)] : pair.Value[Samples - 1];
                    float slope = (after - before) / (2f * step);
                    keys[i] = new Keyframe(i * step, loop || i < Samples ? pair.Value[Wrap(i)] : pair.Value[Samples - 1], slope, slope);
                }
                AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Animator), pair.Key), new AnimationCurve(keys));
            }

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            // 位置と向きは PlayerMovement が動かす。動きの側では、体を進めたり回したりしない
            settings.loopBlendOrientation = settings.loopBlendPositionY = settings.loopBlendPositionXZ = true;
            settings.keepOriginalOrientation = settings.keepOriginalPositionY = settings.keepOriginalPositionXZ = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            var old = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (old == null)
            {
                AssetDatabase.CreateAsset(clip, path);
                return;
            }
            EditorUtility.CopySerialized(clip, old);
            EditorUtility.SetDirty(old);
            UnityEngine.Object.DestroyImmediate(clip);
        }

        // ---- 作り替える ----

        /// <summary>左脚がいちばん後ろに伸びるときを、1 周の始まりにそろえる。歩きと走りを混ぜても足並みが合う</summary>
        public BodyMotion Aligned()
        {
            float[] leg = values[SwingLeg];
            float sin = 0f, cos = 0f;
            for (int i = 0; i < Samples; i++)
            {
                float angle = 2f * Mathf.PI * i / Samples;
                sin += leg[i] * Mathf.Sin(angle);
                cos += leg[i] * Mathf.Cos(angle);
            }
            return Shifted(Mathf.Atan2(sin, cos) / (2f * Mathf.PI));
        }

        BodyMotion Shifted(float phase) => Change((name, value) => Fill(t => At(value, t + phase)));

        /// <summary>この動きと other を混ぜる。amount が 1 で other になる</summary>
        public BodyMotion Mixed(BodyMotion other, float amount)
        {
            BodyMotion mixed = Change((name, value) => other.values.TryGetValue(name, out float[] to) ? Fill(t => Mathf.Lerp(At(value, t), At(to, t), amount)) : value);
            mixed.Length = Mathf.Lerp(Length, other.Length, amount);
            mixed.Normalize();
            return mixed;
        }

        /// <summary>1 周の長さ（秒）を替える</summary>
        public BodyMotion WithLength(float length)
        {
            BodyMotion motion = Change((name, value) => value);
            motion.Length = length;
            return motion;
        }

        /// <summary>右腕を、半周ずらした左腕と同じ動きにする（剣を構えたままの右腕を、ふつうに振らせる）</summary>
        public BodyMotion WithRightArmFromLeft() => Change((name, value) =>
            name.StartsWith("Right ") && IsArm(name) ? Fill(t => At(values["Left" + name.Substring(5)], t + 0.5f)) : value);

        /// <summary>両腕を other のものに近づける。amount が 1 で、すっかり替わる</summary>
        public BodyMotion WithArmsOf(BodyMotion other, float amount = 1f) => Change((name, value) =>
            IsArm(name) ? Fill(t => Mathf.Lerp(At(value, t), At(other.values[name], t), amount)) : value);

        static bool IsArm(string name) => ArmParts.Any(part => name.StartsWith("Left " + part + " ") || name.StartsWith("Right " + part + " "));

        /// <summary>
        /// 関節 1 種類を調整する。平均を average にし、振れ幅を swing 倍にする。
        /// joint に Left・Right を付けなければ、左右の両方を変える。
        /// </summary>
        public BodyMotion Tuned(string joint, float average, float swing = 1f) => Change((name, value) =>
        {
            if (name != joint && name != "Left " + joint && name != "Right " + joint) return value;
            float mean = value.Average();
            return Array.ConvertAll(value, v => average + (v - mean) * swing);
        });

        /// <summary>値を amount だけずらす</summary>
        public BodyMotion Moved(string joint, float amount) => Change((name, value) =>
            name == joint || name == "Left " + joint || name == "Right " + joint ? Array.ConvertAll(value, v => v + amount) : value);

        /// <summary>time の姿勢で止め、breath のゆれ（平均からのずれ）だけを足す</summary>
        public BodyMotion StillAt(float time, BodyMotion breath)
        {
            BodyMotion still = Change((name, value) =>
            {
                float pose = At(value, time);
                if (name.StartsWith("RootQ.") || !breath.values.TryGetValue(name, out float[] sway)) return Fill(t => pose);
                float mean = sway.Average();
                return Array.ConvertAll(sway, v => pose + v - mean);
            });
            still.Length = breath.Length;
            return still;
        }

        /// <summary>いくつかの姿勢を順に通る動き。times は 0〜1 の小さい順</summary>
        public static BodyMotion Through(float length, float[] times, BodyMotion[] poses)
        {
            var motion = new BodyMotion(length);
            foreach (string name in poses[0].values.Keys)
            {
                var curve = new AnimationCurve();
                for (int i = 0; i < times.Length; i++) curve.AddKey(new Keyframe(times[i], poses[i].values[name][0], 0f, 0f));
                motion.values[name] = Fill(curve.Evaluate);
            }
            motion.Normalize();
            return motion;
        }

        /// <summary>from〜to（0〜1）のところだけを使う。それを start〜end の間に流し、その前と後は止めておく</summary>
        public BodyMotion Part(float from, float to, float start = 0f, float end = 1f) =>
            Change((name, value) => Fill(t => At(value, Mathf.Lerp(from, to, Mathf.InverseLerp(start, end, t)))));

        /// <summary>time の姿勢だけを取り出す</summary>
        public BodyMotion PoseAt(float time) => Change((name, value) =>
        {
            float pose = At(value, time);
            return Fill(t => pose);
        });

        // ---- 計算 ----

        BodyMotion Change(Func<string, float[], float[]> change)
        {
            var motion = new BodyMotion(Length);
            foreach (KeyValuePair<string, float[]> pair in values) motion.values[pair.Key] = change(pair.Key, pair.Value);
            return motion;
        }

        static float[] Fill(Func<float, float> at)
        {
            var value = new float[Samples];
            for (int i = 0; i < Samples; i++) value[i] = at((float)i / Samples);
            return value;
        }

        static int Wrap(int i) => (i % Samples + Samples) % Samples;

        static float At(float[] value, float time)
        {
            float x = Mathf.Repeat(time, 1f) * Samples;
            int i = Mathf.FloorToInt(x);
            return Mathf.Lerp(value[Wrap(i)], value[Wrap(i + 1)], x - i);
        }

        /// <summary>同じ向きを表す 2 つの書き方（符号が逆）を、片方にそろえる。混ぜたときに回らないようにする</summary>
        void FixRootSign()
        {
            for (int i = 0; i < Samples; i++)
            {
                if (values["RootQ.w"][i] >= 0f) continue;
                foreach (string axis in new[] { "x", "y", "z", "w" }) values["RootQ." + axis][i] *= -1f;
            }
        }

        void Normalize()
        {
            for (int i = 0; i < Samples; i++)
            {
                float size = Mathf.Sqrt(new[] { "x", "y", "z", "w" }.Sum(axis => values["RootQ." + axis][i] * values["RootQ." + axis][i]));
                foreach (string axis in new[] { "x", "y", "z", "w" }) values["RootQ." + axis][i] /= size;
            }
        }
    }
}
