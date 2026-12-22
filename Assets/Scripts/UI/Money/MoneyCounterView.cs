using FrameBlast.Items;
using TMPro;
using UnityEngine;

namespace FrameBlast.UI
{
    /// <summary>メニューに出す、持っているコインの数</summary>
    public class MoneyCounterView : MonoBehaviour
    {
        [SerializeField] PlayerWallet wallet;
        [SerializeField] TMP_Text label;

        void OnEnable()
        {
            wallet.Changed += OnChanged;
            Refresh();
        }

        void OnDisable()
        {
            wallet.Changed -= OnChanged;
        }

        void OnChanged(int change) => Refresh();

        void Refresh()
        {
            label.text = wallet.Money.ToString("N0");
        }
    }
}
