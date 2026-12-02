using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(PlayerBoost))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField, Min(0f)] public float moveSpeed = 5f;
    [SerializeField, Min(0f)] private float flySpeed = 7f;
    [SerializeField, Min(1f)] private float gravityMultiplier = 3f;
    [SerializeField, Min(1f)] private float knockbackRecovery = 60f;
    private Rigidbody body;
    private InputAction flyAction;
    private PlayerBoost boost;
    public float pushBackSpeed;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        boost = GetComponent<PlayerBoost>();
        body.freezeRotation = true;
        body.useGravity = true;

        if (inputActions == null || inputActions.FindAction("Player/Fly") == null)
        {
            Debug.LogError("Assign the input action asset containing Player/Fly");
            enabled = false;
            return;
        }

        // Own a copy so disabling this player does not disable another player's input.
        flyAction = inputActions.FindAction("Player/Fly", true).Clone();
    }

    private void OnEnable()
    {
        flyAction?.Enable();
    }

    private void OnDisable()
    {
        flyAction?.Disable();
    }

    private void OnDestroy()
    {
        flyAction?.Dispose();
    }
    
    private void FixedUpdate()
    {
        Vector3 velocity = body.linearVelocity;
        velocity.x = moveSpeed + boost.GetSpeedBonus();

        if (pushBackSpeed > 0f)
        {
            velocity.x = -pushBackSpeed;
            pushBackSpeed = Mathf.MoveTowards(pushBackSpeed, 0f, knockbackRecovery * Time.fixedDeltaTime);
        }
        
        if (flyAction.IsPressed())
        {
            velocity.y = flySpeed;
        }

        body.linearVelocity = velocity;
        // Unity applies normal gravity, this only adds the extra acceleration for this player.
        body.AddForce(Physics.gravity * (gravityMultiplier - 1f), ForceMode.Acceleration);
    }
}
