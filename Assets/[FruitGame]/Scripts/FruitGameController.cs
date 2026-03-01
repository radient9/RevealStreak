using Common.Event;
using Common.Scriptables;
using UnityEngine;

namespace FruitGame
{
    public class FruitGameController : MonoBehaviour, IClickObserver
    {
        [SerializeField] private Fruit fruitPrefab;
        [SerializeField] private FruitCollection fruitCollection;
        [SerializeField] private FruitGameConfigSO gameConfigSO;

        [Space]
        [SerializeField] private Transform _activeFruitsParent;

        private void Start()
        {
            fruitCollection.Init(fruitPrefab, gameConfigSO.initialPoolSize);
            SpawnFruits();
        }

        public void SpawnFruits()
        {
            for (int i = 0; i < gameConfigSO.maxItemCount; i++)
            {
                SpawnFruit(GetRandomFruitData());
            }
        }

        private void SpawnFruit(FruitData data)
        {
            Fruit fruit = fruitCollection.GetItem(data, gameConfigSO.defaultIcon);
            fruit.transform.SetParent(_activeFruitsParent);
            fruit.AddClickObserver(this);
        }

        private FruitData GetRandomFruitData()
        {
            int randomIndex = Random.Range(0, gameConfigSO.itemListSO.Items.Count);
            return gameConfigSO.itemListSO.Items[randomIndex];
        }

        public void OnClick(IClickSubject subject)
        {
            if (subject is Fruit fruit)
            {
                Debug.Log($"Clicked on {fruit.ItemData.Name}");
            }
        }
    }
}