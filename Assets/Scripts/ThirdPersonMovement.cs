using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonMovement : MonoBehaviour
{
    [SerializeField] float character_walkingSpeed = 4;
    [SerializeField] float character_runningSpeed = 6;
    [SerializeField] float character_jumpForce = 6;
    float character_gravityVelocity = 0;
    CharacterController character_controller = null;

    private void Awake()
    {
        character_controller = GetComponent<CharacterController>();
    }
    private void Update()
    {
        bool isRunning = Input.GetKey(KeyCode.LeftShift) && !Input.GetMouseButton(1);
        Character_Movement(isRunning == true ? character_runningSpeed : character_walkingSpeed);
        Character_Gravity();
        Character_Jump();
    }
    void Character_Movement(float speed = 1)
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        Vector3 movement = new();
        movement += Vector3.Scale((Camera.main.transform.forward * y), new Vector3(1, 0, 1));
        movement += Camera.main.transform.right * x;
        movement = Vector3.ClampMagnitude(movement, 1);

        character_controller.Move(movement * speed * Time.deltaTime);
    }
    void Character_Gravity()
    {
        character_gravityVelocity = character_controller.isGrounded == true ? 5 : character_gravityVelocity + 15 * Time.deltaTime;
        character_controller.Move(Vector3.down * character_gravityVelocity * Time.deltaTime);
    }
    void Character_Jump()
    {
        if (!Input.GetKey(KeyCode.Space) || !character_controller.isGrounded || Input.GetMouseButton(1)) return;
        character_gravityVelocity = -character_jumpForce;
    }
}
