using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Vector3 Velocity;
    private float Damage;
    [SerializeField] Vector3 Falloff;
    [SerializeField] GameObject OnHitSpawn;

    public void Initialize(Vector3 aVelocity, float someDamage)
    {
        Destroy(gameObject, 10);
        Velocity = aVelocity;
        Damage = someDamage;
    }
    private void FixedUpdate()
    {
        Velocity += Falloff * Time.deltaTime;
        transform.forward = Velocity;
        transform.position += Velocity * Time.deltaTime;
    }
    private void OnCollisionEnter(Collision collision)
    {
        // deal damage n stuff
        GameObject hitSpawn = Instantiate(OnHitSpawn, transform.position, Quaternion.identity);
        hitSpawn.transform.up = -transform.forward;
        Destroy(gameObject);
    }
}
