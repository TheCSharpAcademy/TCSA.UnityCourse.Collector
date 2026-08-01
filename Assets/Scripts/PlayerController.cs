using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Scripts
{
    public class PlayerController : MonoBehaviour
    {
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
            if (other.CompareTag("Collectible"))
            {
                score++;
                UpdateScoreText();
                Destroy(other.gameObject);
                if (score >= 5) { winPanel.SetActive(true); }
            }
        }

        private void UpdateScoreText()
        {
            scoreText.text = $"Score: {score}";
        }

    }
}