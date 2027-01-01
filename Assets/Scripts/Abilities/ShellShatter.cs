using System;
using FrameBlast.Combat;
using FrameBlast.Effects;
using FrameBlast.Enemies;
using UnityEngine;
using Random = UnityEngine.Random;

namespace FrameBlast.Abilities
{
    /// <summary>
    /// 【属性の反応】背中に背負った結晶の殻（氷殻ヤドカリ）。属性の殻（ElementShell）が割れると、結晶もばらばらに飛び散り、しばらくひっくり返る。
    /// 飛ばすのはモデルの骨なので、かけらを別に作らなくてよい。
    /// </summary>
    [RequireComponent(typeof(EnemyBrain), typeof(ElementShell))]
    public class ShellShatter : MonoBehaviour
    {
        [Tooltip("飛び散る結晶の骨")]
        [SerializeField] Transform[] pieces = new Transform[0];
        [Tooltip("割れたあと、ひっくり返っている時間（秒）")]
        [SerializeField, Min(0f)] float downTime = 3f;

        [Header("飛び散り方")]
        [Tooltip("外へ飛ぶ速さ・上へ飛ぶ速さ（m/秒）")]
        [SerializeField] Vector2 burstSpeed = new Vector2(3.2f, 4.6f);
        [SerializeField, Min(0f)] float gravity = 14f;
        [Tooltip("回る速さ（度/秒）")]
        [SerializeField, Min(0f)] float spin = 420f;
        [Tooltip("消えるまでの時間（秒）")]
        [SerializeField, Min(0.1f)] float fadeTime = 0.9f;
        [SerializeField] OneShotEffect shatterEffect;
        [SerializeField, Min(0f)] float effectScale = 1f;

        /// <summary>飛んでいくかけら 1 つ分</summary>
        struct Flight
        {
            public Vector3 Position;
            public Quaternion Rotation;
            public Vector3 Velocity;
            public Vector3 Axis;
            public Vector3 Scale;
        }

        EnemyBrain brain;
        ElementShell shell;
        Flight[] flights;
        float age;

        void Awake()
        {
            brain = GetComponent<EnemyBrain>();
            shell = GetComponent<ElementShell>();
        }

        void OnEnable() => shell.Broken += OnBroken;

        void OnDisable() => shell.Broken -= OnBroken;

        void OnBroken()
        {
            age = 0f;
            Vector3 center = brain.BodyBounds.center;
            flights = Array.ConvertAll(pieces, piece =>
            {
                Vector3 outward = piece.position - center;
                outward.y = 0f;
                outward = (outward.normalized + Random.insideUnitSphere * 0.5f).normalized;
                return new Flight
                {
                    Position = piece.position,
                    Rotation = piece.rotation,
                    Velocity = new Vector3(outward.x * burstSpeed.x, burstSpeed.y * Random.Range(0.8f, 1.2f), outward.z * burstSpeed.x),
                    Axis = Random.onUnitSphere,
                    Scale = piece.localScale,
                };
            });
            EffectPlayer.PlayAt(shatterEffect, center, Quaternion.identity, effectScale, ElementColors.For(shell.Element));
            if (downTime > 0f) brain.Topple(downTime);
        }

        // Animator が骨を動かしたあとに、飛んでいる場所へ置き直す
        void LateUpdate()
        {
            if (flights == null) return;
            age += Time.deltaTime;
            float left = Mathf.Clamp01(1f - age / fadeTime);
            for (int i = 0; i < pieces.Length; i++)
            {
                Flight flight = flights[i];
                flight.Velocity += Vector3.down * (gravity * Time.deltaTime);
                flight.Position += flight.Velocity * Time.deltaTime;
                flight.Rotation = Quaternion.AngleAxis(spin * Time.deltaTime, flight.Axis) * flight.Rotation;
                flights[i] = flight;
                // 消えたあとは、大きさ 0 のまま体に付けておく
                if (left > 0f) pieces[i].SetPositionAndRotation(flight.Position, flight.Rotation);
                pieces[i].localScale = flight.Scale * Mathf.Sqrt(left);
            }
        }
    }
}
