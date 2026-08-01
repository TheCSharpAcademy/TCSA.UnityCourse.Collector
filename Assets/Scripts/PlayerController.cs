using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Scripts
{
    public class PlayerController : MonoBehaviour
    {
        private readonly List<string> collectedItems = new();
        private int score;

        [SerializeField] private int winningScore = 7;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI collectionText;
        [SerializeField] private GameObject winPanel;

        private void Start()
        {
            UpdateScoreText();
            UpdateCollectionText();
        }

        public void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out Collectible collectible))
            {
                score += collectible.Points;
                collectedItems.Add(collectible.DisplayName);

                UpdateScoreText();
                UpdateCollectionText();
                Destroy(other.gameObject);

                if (score >= winningScore)
                {
                    winPanel.SetActive(true);
                }
            }
        }

        private void UpdateScoreText()
        {
            scoreText.text = $"Score: {score}";
        }

        private void UpdateCollectionText()
        {
            int appleCount = 0;
            int bananaCount = 0;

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
            }

            collectionText.text = $"Apples: {appleCount} | Bananas: {bananaCount}";
        }

    }
}