using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [SerializeField] GameObject HealthVisual;
    float healthAmount = 100.0f;
    float respawnTime = 10.0f;
    float nextRespawn = 0.0f;

    private void Update()
    {
        if (HealthVisual.activeInHierarchy) return;
        nextRespawn += Time.deltaTime;
        if(nextRespawn >= respawnTime) HealthVisual.SetActive(true);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || !HealthVisual.activeInHierarchy) return;
        other.GetComponent<PlayerDamage>().Heal(healthAmount);
        HealthVisual.SetActive(false);
        nextRespawn = 0;
    }
}
