using UnityEngine;

public class System_Player : MonoBehaviour
{
    #region Singleton
    public static System_Player Instance;
    private void Awake()
    {
        Instance = this;
    }
    #endregion

    [SerializeField] ThirdPersonMovement player_Movement;
    [SerializeField] ThirdPersonWeapon player_Weapon;
    [SerializeField] ThirdPersonCamera player_Camera;
    [SerializeField] UIPlayerSystem player_UI;
    [SerializeField] PlayerDamage player_Damage;

    [SerializeField] RobotAnimator player_Animator;

    bool isRunning = false;
    bool isAiming = false;
    bool isFiring = false;
    bool isGrounded = false;
    public float GetPlayerHealthRatio => player_Damage.Health / player_Damage.MaxHealth;

    private void Update()
    {
        player_UI.UpdateHealth(player_Damage.MaxHealth, player_Damage.Health);
        isRunning = Input.GetKey(KeyCode.LeftShift);
        isAiming = Input.GetMouseButton(1);
        isFiring = Input.GetMouseButton(0);

        Vector2 input = new();
        bool jumpedThisFrame = false;
        float pitch = (Vector3.Dot(player_Camera.transform.forward, Vector3.up) + 1.0f) * 0.5f;

        input.x = Input.GetAxis("Horizontal");
        input.y = Input.GetAxis("Vertical");

        player_Movement.UpdateMovement(isRunning, ref isAiming, input, ref isGrounded, ref jumpedThisFrame);
        bool fired = player_Weapon.UpdateWeapon(isFiring, isAiming);
        player_UI.UpdatePlayerUI(isAiming);

        player_Animator.SetPitch(pitch);
        player_Animator.SetIsAiming(isAiming);
        player_Animator.SetMovement(isAiming ? new Vector2(input.y > -0.1f ? input.x : input.x * -1, input.y) : new Vector2(0, input.magnitude));
        player_Animator.SetGrounded(isGrounded);
        player_Animator.SetSpeed(isGrounded && isRunning ? 1.5f : 1.0f);
        if (fired) player_Animator.SetTrigger("Shoot");
        if (jumpedThisFrame) player_Animator.SetTrigger("Jump");
    }
    public void TriggerScreenShake(float intensity, float duration = 0.25f)
    {
        player_Camera.TriggerScreenShake(intensity, duration);
    }
    private void LateUpdate()
    {
        player_Camera.UpdateThirdPersonCamera(isAiming);
    }
}
