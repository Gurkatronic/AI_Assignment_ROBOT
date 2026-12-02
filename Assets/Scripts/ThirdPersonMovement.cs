using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonMovement : MonoBehaviour
{
    public static Vector3 playerPosition;
    [SerializeField] float character_walkingSpeed = 4;
    [SerializeField] float character_runningSpeed = 6;
    [SerializeField] float character_jumpForce = 6;

    [SerializeField] float character_groundCheckRadius = 0.2f;
    [SerializeField] LayerMask character_groundLayer;
    [SerializeField] bool character_Grounded;
    [SerializeField] Transform character_groundCheckTransform;

    CharacterController character_controller = null;
    float character_gravityVelocity = 0;

    private void Awake()
    {
        character_controller = GetComponent<CharacterController>();
    }
    public void UpdateMovement(bool isRunning, ref bool isAiming, Vector2 input, ref bool isGrounded, ref bool jumpedThisFrame)
    {
        playerPosition = transform.position;
        character_Grounded = IsGrounded();
        isGrounded = character_Grounded;
        if (!character_Grounded) isAiming = false;

        Character_Gravity();
        Character_Jump(isAiming, ref jumpedThisFrame);
        Character_Movement((isRunning == true && isAiming == false) ? character_runningSpeed : character_walkingSpeed, input, isAiming);
    }
    void Character_Movement(float speed = 1, Vector2 input = new(), bool isAiming = false)
    {
        Vector3 movement = new();
        movement += Vector3.Scale((Camera.main.transform.forward * input.y), new Vector3(1, 0, 1));
        movement += Camera.main.transform.right * input.x;
        movement = Vector3.ClampMagnitude(movement, 1);

        character_controller.Move(movement * speed * Time.deltaTime);

        if (isAiming)
        {
            transform.forward = Vector3.Scale((Camera.main.transform.forward), new Vector3(1, 0, 1));
        }
        else if (movement.magnitude > 0.01f)
        {
            transform.forward = movement;
        }
    }
    void Character_Gravity()
    {
        character_gravityVelocity = character_Grounded == true ? 5 : character_gravityVelocity + 25 * Time.deltaTime;
        character_controller.Move(Vector3.down * character_gravityVelocity * Time.deltaTime);
    }
    void Character_Jump(bool isAiming, ref bool jumpedThisFrame)
    {
        if (!Input.GetKey(KeyCode.Space) || !character_Grounded || isAiming) return;
        character_gravityVelocity = -character_jumpForce;
        character_controller.Move(Vector3.up * 0.1f); // Bruh...
        jumpedThisFrame = true;
    }
    bool IsGrounded()
    {
        return Physics.CheckSphere(character_groundCheckTransform.position, character_groundCheckRadius, character_groundLayer);
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(character_groundCheckTransform.position, character_groundCheckRadius);
    }
}

