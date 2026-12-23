using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Effects
{
    /// <summary>
    /// エフェクトを出す。どこからでも EffectPlayer.PlayAt(プレハブ, 場所) で呼べる。
    /// 一度作ったものは使い回す。まとめて撃ったときに、作る処理が重ならないようにするため。
    /// </summary>
    public class EffectPlayer : MonoBehaviour
    {
        static EffectPlayer instance;

        readonly Dictionary<OneShotEffect, Stack<OneShotEffect>> idle = new Dictionary<OneShotEffect, Stack<OneShotEffect>>();
        Camera viewCamera;

        /// <summary>シーンごとに作り直す（シーンが替わると、出ているエフェクトも一緒に消える）</summary>
        static EffectPlayer Instance
        {
            get
            {
                if (instance == null) instance = new GameObject(nameof(EffectPlayer)).AddComponent<EffectPlayer>();
                return instance;
            }
        }

        /// <summary>position に出す。カメラに近すぎる・遠すぎるときは出さない</summary>
        /// <param name="scale">大きさの倍率</param>
        public static void PlayAt(OneShotEffect prefab, Vector3 position, Quaternion rotation, float scale = 1f)
        {
            PlayAt(prefab, position, rotation, scale, Color.white);
        }

        /// <summary>色を決めて出す。染まるのは、プレハブで指定したところだけ</summary>
        public static void PlayAt(OneShotEffect prefab, Vector3 position, Quaternion rotation, float scale, Color tint)
        {
            if (prefab != null && scale > 0f) Instance.Play(prefab, position, rotation, scale, tint);
        }

        void Play(OneShotEffect prefab, Vector3 position, Quaternion rotation, float scale, Color tint)
        {
            if (viewCamera == null || !viewCamera.isActiveAndEnabled) viewCamera = Camera.main;
            if (viewCamera != null && !prefab.IsVisibleFrom(viewCamera.transform.position, position)) return;

            if (!idle.TryGetValue(prefab, out Stack<OneShotEffect> pool)) idle.Add(prefab, pool = new Stack<OneShotEffect>());
            OneShotEffect effect = pool.Count > 0 ? pool.Pop() : Instantiate(prefab, transform);
            effect.Play(position, rotation, scale, tint, pool.Push);
        }
    }
}
