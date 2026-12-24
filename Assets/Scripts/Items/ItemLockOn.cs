using System.Collections.Generic;
using FrameBlast.Photography;
using FrameBlast.Player;
using UnityEngine;

namespace FrameBlast.Items
{
    /// <summary>
    /// カメラを構えている間、ファインダーの枠に収まっているアイテムをロックオンする。
    /// シャッターを切ると、ロックオンしているものを全部拾う。敵が写っていれば、写真もいつもどおり撮れる。
    /// カメラが動き終わってから調べるように、CinemachineBrain より後で動かす。
    /// </summary>
    [DefaultExecutionOrder(1000)]
    [RequireComponent(typeof(PlayerAim), typeof(PhotoCamera), typeof(ItemCollector))]
    public class ItemLockOn : MonoBehaviour, IShutterCatch
    {
        [Tooltip("ロックオンできる距離（m）")]
        [SerializeField, Min(1f)] float range = 25f;
        [Tooltip("画面の端から、ファインダーの枠までの幅（画面の割合）。HUD の Viewfinder に合わせる")]
        [SerializeField] Vector2 frameMargin = new Vector2(0.073f, 0.083f);

        readonly List<ItemPickup> locked = new List<ItemPickup>();
        PlayerAim aim;
        PhotoCamera photoCamera;
        ItemCollector collector;

        /// <summary>今ロックオンしているアイテム</summary>
        public IReadOnlyList<ItemPickup> Locked => locked;
        public bool HasCatch => locked.Count > 0;

        void Awake()
        {
            aim = GetComponent<PlayerAim>();
            photoCamera = GetComponent<PhotoCamera>();
            collector = GetComponent<ItemCollector>();
        }

        void OnEnable()
        {
            photoCamera.ShutterReleased += CollectLocked;
        }

        void OnDisable()
        {
            photoCamera.ShutterReleased -= CollectLocked;
            locked.Clear();
        }

        void LateUpdate()
        {
            locked.Clear();
            Camera cam = photoCamera.ViewCamera;
            if (!aim.IsAiming || cam == null) return;

            foreach (ItemPickup pickup in ItemPickup.Active)
            {
                if (IsInFrame(cam, pickup.Center) && IsVisible(cam, pickup.Center)) locked.Add(pickup);
            }
        }

        bool IsInFrame(Camera cam, Vector3 point)
        {
            Vector3 viewport = cam.WorldToViewportPoint(point);
            return viewport.z > 0f && viewport.z <= range
                && viewport.x >= frameMargin.x && viewport.x <= 1f - frameMargin.x
                && viewport.y >= frameMargin.y && viewport.y <= 1f - frameMargin.y;
        }

        /// <summary>壁や岩の向こうにないか</summary>
        bool IsVisible(Camera cam, Vector3 point)
        {
            LayerMask mask = photoCamera.Framing.occlusionMask;
            if (!Physics.Linecast(cam.transform.position, point, out RaycastHit hit, mask, QueryTriggerInteraction.Ignore)) return true;
            return hit.transform.IsChildOf(transform);
        }

        void CollectLocked(ShutterResult result)
        {
            foreach (ItemPickup pickup in locked) collector.Collect(pickup);
            locked.Clear();
        }
    }
}
