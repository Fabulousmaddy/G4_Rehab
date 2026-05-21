using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    private bool hasMoved = false;

    void Update()
    {
        // WASD input
        float moveX = 0f;
        float moveZ = 0f;

        if (Input.GetKey(KeyCode.A)) moveX = -1f;
        if (Input.GetKey(KeyCode.D)) moveX = 1f;
        if (Input.GetKey(KeyCode.W)) moveZ = 1f;
        if (Input.GetKey(KeyCode.S)) moveZ = -1f;

        Vector3 move = new Vector3(moveX, 0f, moveZ);

        // Prevent faster diagonal movement
        if (move.magnitude > 1f)
            move.Normalize();

        // Move player
        transform.position += move * moveSpeed * Time.deltaTime;

        // Face movement direction
        if (move != Vector3.zero)
        {
            transform.forward = move;
        }

        // Hide instruction when player first moves
        if (!hasMoved && move != Vector3.zero)
        {
            hasMoved = true;

            if (UIManager.Instance != null)
            {
                UIManager.Instance.HideInstruction();
            }
        }
    }
}