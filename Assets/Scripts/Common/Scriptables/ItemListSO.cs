using System.Collections.Generic;
using Common.Core;
using UnityEngine;

namespace Common.Scriptables
{
    public class ItemListSO<T> : ScriptableObject where T : IItemData
    {
        public List<T> Items;
    }
}
