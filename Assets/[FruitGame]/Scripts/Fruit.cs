using System.Collections.Generic;
using Common.Core;
using Common.Event;
using UnityEngine;
using UnityEngine.UI;

namespace FruitGame
{
    public class Fruit : Item<FruitData>, IClickSubject
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private Button button;

        public override FruitData ItemData { get; protected set; }
        private List<IClickObserver> clickObservers = new List<IClickObserver>();

        void OnEnable()
        {
            button.onClick.AddListener(OnClick);
        }

        void OnDisable()
        {
            button.onClick.RemoveListener(OnClick);
        }

        public override void Init(FruitData data, Sprite defaultIcon)
        {
            iconImage.sprite = defaultIcon;
            ItemData = data;
        }

        private void OnClick()
        {
            iconImage.sprite = ItemData.Icon;
            NotifyClickObservers();
        }

        public void AddClickObserver(IClickObserver observer)
        {
            clickObservers.Add(observer);
        }

        public void RemoveClickObserver(IClickObserver observer)
        {
            clickObservers.Remove(observer);
        }

        public void NotifyClickObservers()
        {
            foreach (var observer in clickObservers)
            {
                observer.OnClick(this);
            }
        }
    }
}