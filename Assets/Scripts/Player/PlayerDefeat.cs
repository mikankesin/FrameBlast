using System;
using System.Collections;
using FrameBlast.Combat;
using FrameBlast.Items;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FrameBlast.Player
{
    /// <summary>
    /// 体力が 0 になったときの流れ。
    /// 操作を止めて倒れる → 画面が暗くなる → 村（ダンジョンでは、最後に通った Checkpoint）に戻って体力が全部戻る → 明るくなって、また動ける。
    /// 持っているコインの一部を失う。写真やアイテムはなくならない。
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Health), typeof(PlayerHitReceiver), typeof(PlayerMovement))]
    [RequireComponent(typeof(PlayerAim), typeof(PlayerWallet))]
    public class PlayerDefeat : MonoBehaviour
    {
        [Tooltip("Player の操作のどれか 1 つ。倒れている間、この操作が入っている Player マップを止める")]
        [SerializeField] InputActionReference anyPlayerAction;
        [Tooltip("失うコインの割合")]
        [SerializeField, Range(0f, 1f)] float lostMoneyRate = 0.1f;

        [Header("時間（秒）")]
        [Tooltip("倒れてから、暗くなり始めるまで")]
        [SerializeField, Min(0f)] float downTime = 1.2f;
        [Tooltip("暗くなる・明るくなるのにかかる時間")]
        [SerializeField, Min(0.01f)] float fadeTime = 0.6f;
        [Tooltip("暗いままにしておく時間。この間に村へ戻る")]
        [SerializeField, Min(0f)] float darkTime = 2.4f;

        Health health;
        PlayerHitReceiver hits;
        PlayerMovement movement;
        PlayerAim aim;
        PlayerWallet wallet;
        Vector3 respawnPosition;
        float respawnYaw;

        /// <summary>倒れてから、また動けるようになるまでの間か。この間はメニューも開けない</summary>
        public static bool InProgress { get; private set; }

        /// <summary>体が倒れているか（アニメーションに使う）</summary>
        public bool IsDown { get; private set; }

        /// <summary>画面の暗さ（0〜1）</summary>
        public float Darkness { get; private set; }

        /// <summary>今回失ったコイン</summary>
        public int LostMoney { get; private set; }

        /// <summary>始まりの場所ではなく、途中の場所（Checkpoint）に戻るか</summary>
        public bool HasCheckpoint { get; private set; }

        void Awake()
        {
            health = GetComponent<Health>();
            hits = GetComponent<PlayerHitReceiver>();
            movement = GetComponent<PlayerMovement>();
            aim = GetComponent<PlayerAim>();
            wallet = GetComponent<PlayerWallet>();
            // シーンに置いてある場所（村の中）に戻る。セーブの続きに移る前に覚えておく
            respawnPosition = transform.position;
            respawnYaw = transform.eulerAngles.y;
        }

        void OnEnable()
        {
            health.Died += OnDied;
        }

        void OnDisable()
        {
            health.Died -= OnDied;
            InProgress = false;
        }

        /// <summary>倒れたあとに戻る場所を変える（Checkpoint から呼ぶ）</summary>
        public void SetRespawn(Vector3 position, float yaw)
        {
            respawnPosition = position;
            respawnYaw = yaw;
            HasCheckpoint = true;
        }

        void OnDied()
        {
            // コインは先に減らす。暗くなる前にゲームを終えても、同じだけ失うようにする
            LostMoney = Mathf.RoundToInt(wallet.Money * lostMoneyRate);
            wallet.TryPay(LostMoney);
            InProgress = true;
            IsDown = true;
            hits.enabled = false;
            StartCoroutine(Run());
        }

        // Cinemachine などが見回しの入力を有効に戻しても、止めておく
        void Update()
        {
            if (InProgress && PlayerMap.enabled) PlayerMap.Disable();
        }

        InputActionMap PlayerMap => anyPlayerAction.action.actionMap;

        IEnumerator Run()
        {
            yield return new WaitForSeconds(downTime);
            yield return Fade(1f);

            Respawn();
            yield return new WaitForSeconds(darkTime);

            InProgress = false;
            PlayerMap.Enable();
            hits.enabled = true;
            hits.StartInvincible();
            yield return Fade(0f);
        }

        void Respawn()
        {
            movement.Teleport(respawnPosition, respawnYaw);
            aim.SnapThirdPerson(respawnYaw);
            health.Restore();
            IsDown = false;
        }

        IEnumerator Fade(float target)
        {
            while (Darkness != target)
            {
                Darkness = Mathf.MoveTowards(Darkness, target, Time.deltaTime / fadeTime);
                yield return null;
            }
        }
    }
}
