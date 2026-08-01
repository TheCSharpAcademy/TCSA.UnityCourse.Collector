using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Scripts
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField]
        private int winningScore = 7;

        private int score;

        [SerializeField]
        private TextMeshProUGUI scoreText;

        [SerializeField]
        private GameObject winPanel;

        private void Start()
        {
            UpdateScoreText();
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
                UpdateScoreText();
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

    }
}