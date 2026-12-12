using UnityEngine;

public class ThirdPersonWeapon : MonoBehaviour
{
    [SerializeField] private float weapon_FireRate;
    [SerializeField] private float weapon_Damage;
    [SerializeField] private float weapon_ProjectileSpeed;
    [SerializeField] private GameObject weapon_Projectile;
    [SerializeField] private GameObject weapon_HitEffect;
    [SerializeField] private Transform weapon_BarrelEnd;
    [SerializeField] LayerMask weapon_Layermask;

    float nextFire;
    public bool UpdateWeapon(bool isFiring, bool isAiming)
    {
        if (nextFire > 1)
        {
            if (!isFiring || !isAiming) return false;

            Weapon_Shoot();
            nextFire = 0;
            return true;
        }
        else
        {
            nextFire += Time.deltaTime * weapon_FireRate;
            return false;
        }
    }

    void Weapon_Shoot()
    {
        RaycastHit hit;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        Vector3 dir = Camera.main.transform.forward;
        Projectile bullet = Instantiate(weapon_Projectile, weapon_BarrelEnd.position + weapon_BarrelEnd.forward * 1.5f, Quaternion.identity).GetComponent<Projectile>();
        if (Physics.Raycast(ray, out hit, 100, weapon_Layermask))
        {
            Vector3 hitDir = (hit.point - bullet.transform.position).normalized;
            if (Vector3.Dot(hitDir, dir) > 0) dir = hitDir;
        }

        bullet.Initialize(dir * weapon_ProjectileSpeed, weapon_Damage);
    }
}
