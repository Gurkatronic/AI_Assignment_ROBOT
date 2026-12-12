using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [SerializeField] GameObject HealthVisual;
    [SerializeField] Collider HealthCollider;
    float healthAmount = 100.0f;
    float respawnTime = 10.0f;
    float nextRespawn = 0.0f;

    private void Update()
    {
        if (HealthVisual.activeInHierarchy) return;
        nextRespawn += Time.deltaTime;
        if (nextRespawn >= respawnTime)
        {
            HealthVisual.SetActive(true);
            HealthCollider.enabled = true;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!HealthVisual.activeInHierarchy) return;
        PlayerDamage player = other.GetComponent<PlayerDamage>();
        EnemyController enemyController = other.GetComponent<EnemyController>();
        if (player != null)
        {
            other.GetComponent<PlayerDamage>().Heal(healthAmount);
        }
        if(enemyController != null)
        {
            enemyController.Health += (healthAmount / 10); // esh 
        }

        if (player == null && enemyController == null) return;
        HealthVisual.SetActive(false);
        HealthCollider.enabled = false;
        nextRespawn = 0;
    }
}
