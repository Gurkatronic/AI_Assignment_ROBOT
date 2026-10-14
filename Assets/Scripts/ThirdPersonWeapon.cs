using UnityEngine;

public class ThirdPersonWeapon : MonoBehaviour
{
    [SerializeField] private float weapon_FireRate;
    [SerializeField] private float weapon_Damage;
    [SerializeField] private GameObject weapon_HitEffect;
    [SerializeField] LayerMask weapon_Layermask;

    float nextFire;
    public void UpdateWeapon(bool isFiring, bool isAiming)
    {
        if (nextFire > 1)
        {
            if (!isFiring || !isAiming) return;

            Weapon_Shoot();
            nextFire = 0;
        }
        else
        {
            nextFire += Time.deltaTime * weapon_FireRate;
        }
    }

    void Weapon_Shoot()
    {
        RaycastHit hit;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (!Physics.Raycast(ray, out hit, 100, weapon_Layermask)) return;

        GameObject hitEffect = Instantiate(weapon_HitEffect, hit.point, Quaternion.identity);
        hitEffect.transform.forward = hit.normal;
    }
}
