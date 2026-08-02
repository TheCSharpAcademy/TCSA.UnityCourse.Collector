using TMPro;
using UnityEngine;

namespace Assets.Scripts
{
    public class GameUI : MonoBehaviour
    {
        [SerializeField] private PlayerController playerController;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI collectionText;

        private void OnEnable()
        {
            playerController.CollectionChanged += UpdateDisplay;
        }

        private void OnDisable()
        {
            playerController.CollectionChanged -= UpdateDisplay;
        }

        private void UpdateDisplay(int score, int appleCount, int bananaCount, int orangeCount)
        {
            scoreText.text = $"Score: {score}";
            collectionText.text = $"Apples: {appleCount} Bananas: {bananaCount} Oranges: {orangeCount}";
        }

    }
}
