using Common.Core;
using UnityEngine;

namespace FruitGame
{
    [System.Serializable]
    public class FruitData : IItemData
    {
        public string Name;
        public Sprite Icon;
        public FruitType Type;
        public int Value;

        public int GetItemType()
        {
            return (int)Type;
        }
    }

    public enum FruitType
    {
        Apple,
        Banana,
        Orange,
        Grape,
        Pineapple
    }
}