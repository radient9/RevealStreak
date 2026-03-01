using Common.Core;
using UnityEngine;

namespace Common.Scriptables
{
    public class GameConfigSO<T> : ScriptableObject where T: IItemData
    {
        public Sprite defaultIcon;
        public ItemListSO<T> itemListSO;
        public int initialPoolSize = 10;
        public int maxItemCount = 20;
    }
}
