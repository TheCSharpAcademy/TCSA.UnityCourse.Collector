using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Scripts
{
    public class PlayerController : MonoBehaviour
    {
        private readonly List<string> collectedItems = new();
        private int score;

        public event Action<int, int, int, int> CollectionChanged;

        [SerializeField] private int winningScore = 8;
        [SerializeField] private GameObject winPanel;

        private void Start()
        {
            NotifyCollectionChanged();
        }

        public void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out ICollectible collectible))
            {
                score += collectible.Points;
                collectedItems.Add(collectible.DisplayName);

                NotifyCollectionChanged();
                Destroy(other.gameObject);

                if (score >= winningScore)
                {
                    winPanel.SetActive(true);
                }
            }
        }

        private void NotifyCollectionChanged()
        {
            int appleCount = 0;
            int bananaCount = 0;
            int orangeCount = 0;

            foreach (string item in collectedItems)
            {
                if (item == "Apple")
                {
                    appleCount++;
                }
                else if (item == "Banana")
                {
                    bananaCount++;
                }
                else if (item == "Orange")
                {
                    orangeCount++;
                }
            }

            CollectionChanged?.Invoke(score, appleCount, bananaCount, orangeCount);
        }

    }
}