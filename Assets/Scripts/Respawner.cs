using UnityEngine;

public class Respawner : MonoBehaviour
{
    [SerializeField] GameObject toRespawn;
    [SerializeField] float RespawnTime;
    GameObject currentObject;
    float nextRespawn;
    private void Start()
    {
        Respawn();
    }
    private void Update()
    {
        if (currentObject) return;
        nextRespawn += Time.deltaTime;
        if(nextRespawn >= RespawnTime)
        {
            Respawn();
        }
    }

    void Respawn()
    {
        currentObject = Instantiate(toRespawn, transform.position, Quaternion.identity);
        nextRespawn = 0;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position + new Vector3(0, 0.5f, 0), 1);
    }
}
