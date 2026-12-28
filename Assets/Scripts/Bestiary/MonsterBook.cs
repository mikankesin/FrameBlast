using System.Collections.Generic;
using UnityEngine;

namespace FrameBlast.Bestiary
{
    /// <summary>モンスター図鑑の中身。並び順は、画面に出る順になる</summary>
    [CreateAssetMenu(fileName = "MonsterBook", menuName = "FrameBlast/モンスター図鑑")]
    public class MonsterBook : ScriptableObject
    {
        [SerializeField] List<MonsterBookPage> pages = new List<MonsterBookPage>();

        public IReadOnlyList<MonsterBookPage> Pages => pages;
    }
}
