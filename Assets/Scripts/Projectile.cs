using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Vector3 Velocity;
    private float Damage = 10;
    [SerializeField] Vector3 Falloff;
    [SerializeField] GameObject OnHitSpawn;
    [SerializeField] float damageRadius = 0.1f;
    [SerializeField] AudioClip SFX_Hit;
    [SerializeField] AudioClip SFX_Shoot;
    public void Initialize(Vector3 aVelocity, float someDamage)
    {
        Destroy(gameObject, 10);
        Velocity = aVelocity;
        Damage = someDamage;
        SoundManager.Instance.SpawnWorldSoundFX(SFX_Shoot, transform.position);
    }
    private void FixedUpdate()
    {
        Velocity += Falloff * Time.deltaTime;
        transform.forward = Velocity;
        transform.position += Velocity * Time.deltaTime;
    }
    private void OnCollisionEnter(Collision collision)
    {
        GameObject hitSpawn = Instantiate(OnHitSpawn, transform.position, Quaternion.identity);
        hitSpawn.transform.up = -transform.forward;

        List<Collider> hits = Physics.OverlapSphere(transform.position, damageRadius).ToList();
        hits.ForEach(hit =>
        { 
            hit.GetComponent<IDamageable>()?.TakeDamage(
                Damage,
                (collision.GetContact(0).point - transform.position).normalized,
                DamageSource.Bullet);

            Rigidbody body = hit.GetComponent<Rigidbody>();
            if(body != null)
            {
                body.AddForce(Velocity.normalized * 3, ForceMode.Impulse);
                body.AddForce(Vector3.up * 2, ForceMode.Impulse);
            }
        });


        SoundManager.Instance.SpawnWorldSoundFX(SFX_Hit, transform.position);
        Destroy(gameObject);

    }
}
