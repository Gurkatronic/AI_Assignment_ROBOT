using UnityEngine;

public class Fire : MonoBehaviour
{
    [SerializeField] float Damage;
    void Update()
    {
        Collider[] cols = Physics.OverlapSphere(transform.position, transform.localScale.x);

        foreach (Collider col in cols)
        {
            IDamageable damageable = col.GetComponent<IDamageable>();
            if (damageable == null) continue;
            damageable.TakeDamage(Damage * Time.deltaTime);
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, transform.localScale.x);
    }
}
