using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    private PlayerInputActions inputActions;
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

    private void Update()
    {
        MovePlayer();
    }

    private void MovePlayer()
    {
        Vector2 movement = inputActions.Player.Move.ReadValue<Vector2>();

        transform.position += new Vector3(movement.x, movement.y, 0) * 5f * Time.deltaTime;
    }

    private void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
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
