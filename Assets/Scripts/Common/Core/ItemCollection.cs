using System.Collections.Generic;
using UnityEngine;

namespace Common.Core
{
    public abstract class ItemCollection<T, TData> : MonoBehaviour where T : Item<TData> where TData : IItemData
    {
        protected T itemPrefab;
        protected Queue<T> itemPool = new Queue<T>();

        public void Init(T prefab, int initPoolSize)
        {
            itemPrefab = prefab;
            for (int i = 0; i < initPoolSize; i++)
            {
                itemPool.Enqueue(CreateItem());
            }
        }

        private T CreateItem()
        {
            T newItem = Instantiate(itemPrefab, transform);
            newItem.gameObject.SetActive(false);
            return newItem;
        }

        public T GetItem(TData data, Sprite defaultIcon)
        {
            T item;
            if (itemPool.Count > 0)
            {
                item = itemPool.Dequeue();
            }
            else
            {
                item = CreateItem();
            }

            item.gameObject.SetActive(true);
            item.Init(data, defaultIcon);
            return item;
        }

        public void ReturnItem(T item)
        {
            item.gameObject.SetActive(false);
            item.transform.SetParent(transform);
            itemPool.Enqueue(item);
        }
    }
}