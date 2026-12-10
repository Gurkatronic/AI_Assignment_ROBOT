using UnityEngine;

public class SecurityCamera : MonoBehaviour, IDamageable
{
    [SerializeField] Camera camera;
    [SerializeField] Vector2 fovChange;
    [SerializeField] GameObject CutFeedObject;

    public void TakeDamage(float someDamage, Vector3 FromDirection = default, DamageSource aSource = DamageSource.Bullet)
    {
        CutFeedObject.SetActive(true);
        Destroy(gameObject);
    }

    void Update()
    {
        camera.fieldOfView = Mathf.Lerp(fovChange.x, fovChange.y, Mathf.PingPong(Time.time, 1));
        transform.LookAt(ThirdPersonMovement.playerPosition);
    }
}
