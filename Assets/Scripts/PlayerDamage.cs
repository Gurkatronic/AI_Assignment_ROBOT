using UnityEngine;

public class PlayerDamage : MonoBehaviour, IDamageable
{
    public float MaxHealth = 100;
    public float Health;
    bool hitThisFrame = false;
    [SerializeField] AudioClip HealSoundFX;
    [SerializeField] GameObject HealVFX;
    void Start()
    {
        Health = MaxHealth;
    }
    void Update()
    {
        if (hitThisFrame) hitThisFrame = false; // maybe add more invincibillity frames
    }
    public void TakeDamage(float someDamage, Vector3 FromDirection = default, DamageSource aSource = DamageSource.Bullet)
    {
        if (hitThisFrame) return;
        Health -= someDamage;
        Debug.Log("Took " + someDamage + " damage");
        hitThisFrame = true;
    }
    public void Heal(float someHealth)
    {
        Health += someHealth;
        Health = Mathf.Clamp(Health, 0, MaxHealth);
        SoundManager.Instance.SpawnWorldSoundFX(HealSoundFX, transform.position);
        Instantiate(HealVFX, transform.position, HealVFX.transform.rotation);
    }
}
