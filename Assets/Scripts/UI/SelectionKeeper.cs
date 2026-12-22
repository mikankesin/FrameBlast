using UnityEngine;
using UnityEngine.EventSystems;

namespace FrameBlast.UI
{
    /// <summary>何もない所をクリックして選択が外れても、最後に選んでいたものを選び直す。キーやスティックでいつでも選べる</summary>
    public class SelectionKeeper : MonoBehaviour
    {
        GameObject last;

        void OnEnable()
        {
            last = null;
        }

        void Update()
        {
            EventSystem events = EventSystem.current;
            if (events == null) return;
            if (events.currentSelectedGameObject != null) last = events.currentSelectedGameObject;
            else if (last != null && last.activeInHierarchy) events.SetSelectedGameObject(last);
        }
    }
}
