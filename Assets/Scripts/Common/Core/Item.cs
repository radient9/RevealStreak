using UnityEngine;

namespace Common.Core
{
    public abstract class Item<T> : MonoBehaviour where T : IItemData
    {
        public abstract T ItemData { get; protected set; }
        public abstract void Init(T data, Sprite defaultIcon);
    }
}