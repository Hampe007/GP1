using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement1 : MonoBehaviour
{
    PlayerInput playerInput;
    InputAction inputMove;
    InputAction inputJump;
    Rigidbody rb;

    private float jumpForce = 1f;
    private float moveSpeed = 5f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInput = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody>();
        inputMove = playerInput.actions.FindAction("Move");
        inputJump = playerInput.actions.FindAction("Jump");
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        Debug.Log(inputMove.ReadValue<Vector3>());
        Vector3 direction = inputMove.ReadValue<Vector3>() * moveSpeed;
        transform.position += new Vector3(direction.x, 0, direction.y) * Time.deltaTime;
    }

    //private void OnEnable()
    //{

    //}

    //void Jump()
    //{
    //    if (jumpForce)
    //}
}