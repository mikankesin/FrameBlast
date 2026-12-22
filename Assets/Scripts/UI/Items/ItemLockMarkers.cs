using System.Collections.Generic;
using FrameBlast.Items;
using FrameBlast.Photography;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>構えている間、ロックオンしているアイテム（ItemLockOn）に枠を付ける。ItemLockOn より後で動かす</summary>
    [DefaultExecutionOrder(1100)]
    public class ItemLockMarkers : MonoBehaviour
    {
        [SerializeField] ItemLockOn lockOn;
        [SerializeField] PhotoCamera photoCamera;
        [SerializeField] ItemLockMarkerView markerPrefab;
        [Tooltip("名前どうしをこれだけ離す。近すぎるものは名前を出さない（1920×1080 の画面での幅と高さ）")]
        [SerializeField] Vector2 nameSpacing = new Vector2(170f, 40f);

        readonly Dictionary<ItemPickup, ItemLockMarkerView> markers = new Dictionary<ItemPickup, ItemLockMarkerView>();
        readonly Stack<ItemLockMarkerView> unused = new Stack<ItemLockMarkerView>();
        readonly HashSet<ItemPickup> current = new HashSet<ItemPickup>();
        readonly List<ItemPickup> released = new List<ItemPickup>();
        readonly List<Vector2> namePositions = new List<Vector2>();
        Canvas canvas;

        void Awake()
        {
            canvas = GetComponentInParent<Canvas>().rootCanvas;
        }

        void LateUpdate()
        {
            current.Clear();
            namePositions.Clear();
            Camera cam = photoCamera.ViewCamera;
            foreach (ItemPickup pickup in lockOn.Locked)
            {
                current.Add(pickup);
                if (!markers.TryGetValue(pickup, out ItemLockMarkerView marker)) marker = AddMarker(pickup);

                Vector3 screen = cam.WorldToScreenPoint(pickup.Center);
                float viewHeight = 2f * screen.z * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
                marker.Track(screen, cam.pixelHeight / viewHeight, canvas.scaleFactor);
                marker.SetNameVisible(ReserveName(screen));
            }
            RemoveReleased();
        }

        /// <summary>この位置に名前を出せるか。出せるなら、場所を取っておく</summary>
        bool ReserveName(Vector2 screen)
        {
            foreach (Vector2 used in namePositions)
            {
                Vector2 distance = (screen - used) / canvas.scaleFactor;
                if (Mathf.Abs(distance.x) < nameSpacing.x && Mathf.Abs(distance.y) < nameSpacing.y) return false;
            }
            namePositions.Add(screen);
            return true;
        }

        ItemLockMarkerView AddMarker(ItemPickup pickup)
        {
            ItemLockMarkerView marker = unused.Count > 0 ? unused.Pop() : Instantiate(markerPrefab, transform);
            marker.gameObject.SetActive(true);
            marker.Begin(pickup);
            markers.Add(pickup, marker);
            return marker;
        }

        void RemoveReleased()
        {
            released.Clear();
            foreach (ItemPickup pickup in markers.Keys) if (!current.Contains(pickup)) released.Add(pickup);
            foreach (ItemPickup pickup in released)
            {
                ItemLockMarkerView marker = markers[pickup];
                markers.Remove(pickup);
                marker.gameObject.SetActive(false);
                unused.Push(marker);
            }
        }
    }
}
