using UnityEngine;

[RequireComponent(typeof(Animator))]
public class RobotAnimator : MonoBehaviour
{
    Animator animator;
    public void SetPitch(float aPitch) => animator.SetFloat("Pitch", aPitch);
    public void SetIsAiming(bool isAiming) => animator.SetBool("IsAiming", isAiming);
    public void SetMovement(Vector2 movement) { animator.SetFloat("XMove", movement.x); animator.SetFloat("YMove", movement.y); }
    public void SetGrounded(bool grounded) => animator.SetBool("Grounded", grounded);   
    public void SetSpeed(float aSpeed) => animator.speed = aSpeed;
    public void SetTrigger(string aTrigger) => animator.SetTrigger(aTrigger);
    private void Awake() { animator = GetComponent<Animator>(); }
}
