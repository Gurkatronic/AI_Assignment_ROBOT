using UnityEngine;

public class Destructable : MonoBehaviour, IDamageable
{
    [SerializeField] float Health;
    [SerializeField] GameObject OnDestroyObject;
    public void TakeDamage(float someDamage, Vector3 FromDirection = default, DamageSource aSource = DamageSource.Bullet)
    {
        Health -= someDamage;
        if(Health <= 0)
        {
            Instantiate(OnDestroyObject, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
