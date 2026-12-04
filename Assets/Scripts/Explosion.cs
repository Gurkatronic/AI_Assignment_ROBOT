using Unity.VisualScripting;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    public float ExplosionRadius;
    public float ExplosionDamage;
    void Start()
    {
        transform.localScale = Vector3.one * ExplosionRadius;
        Collider[] cols = Physics.OverlapSphere(transform.position, ExplosionRadius);

        foreach (Collider col in cols)
        {
            IDamageable damageable = col.GetComponent<IDamageable>();
            Rigidbody rb = col.GetComponent<Rigidbody>();
            float distance = Vector3.Distance(transform.position, col.transform.position);
            float toCenter_t = distance / ExplosionRadius;

            float toOuter_t = Mathf.Clamp01(1f - (toCenter_t));

            if (damageable != null)
            {
                damageable.TakeDamage(ExplosionDamage * toOuter_t);
            }
            if(rb != null)
            {
                rb.AddForce((col.transform.position - transform.position).normalized * (10 * toOuter_t), ForceMode.Impulse);
                rb.AddForce(Vector3.up * (5 * toOuter_t), ForceMode.Impulse);
            }
        }

        Destroy(gameObject, 2);
    }
}
