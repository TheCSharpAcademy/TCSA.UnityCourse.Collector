using UnityEngine;

namespace Assets.Scripts
{
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField]
        private float moveSpeed = 15f;

        private PlayerInputActions inputActions;

        private void Update()
        {
            MovePlayer();
        }

        private void MovePlayer()
        {
            Vector2 movement = inputActions.Player.Move.ReadValue<Vector2>();

            transform.position += new Vector3(movement.x, movement.y, 0) * moveSpeed * Time.deltaTime;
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
    }
}
