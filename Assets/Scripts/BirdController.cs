using System.Collections.Generic;
using UnityEngine;

public class BirdController : MonoBehaviour
{
    [SerializeField] Vector3 boid_Bounds;
    [SerializeField] GameObject boid_Object;
    [SerializeField] float boid_Speed;
    [SerializeField] float boid_Range;

    List<Boid> boids = new();
    public int BirdCount => boids.Count;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, boid_Bounds);
    }

    public void SpawnBoid()
    {
        Vector3 spawnPoint;

        Vector3 bounds = boid_Bounds / 2;

        spawnPoint.x = Random.Range(-bounds.x, bounds.x);
        spawnPoint.y = Random.Range(-bounds.y, bounds.y);
        spawnPoint.z = Random.Range(-bounds.z, bounds.z);
        spawnPoint += transform.position;

        GameObject boidObject = Instantiate(boid_Object, spawnPoint, Quaternion.identity);

        Vector3 rndVelocity = Random.insideUnitSphere;

        Boid boid = boidObject.AddComponent<Boid>();
        boid.velocity = rndVelocity * boid_Speed;

        boids.Add(boid);
    }

    private void Update()
    {
        for (int x = 0; x < boids.Count; x++)
        {
            List<Boid> neighborboids = new List<Boid>();

            Collider[] cols = Physics.OverlapSphere(boids[x].gameObject.transform.position, boid_Range);

            Vector3 Avoid = new();
            foreach (Collider c in cols)
            {
                if (c.gameObject == gameObject) continue;
                Boid b = c.GetComponent<Boid>();
                if (b != null)
                {
                    neighborboids.Add(b); // found a lil birdie gang
                }
                else
                {
                    // an obstacle was hit
                    Avoid += boids[x].gameObject.transform.position - c.transform.position;
                }
            }
            Avoid = Avoid.magnitude < 0.1f ? boids[x].velocity : Avoid.normalized;

            for (int y = 0; y < neighborboids.Count; y++)
            {
                // We got neighbors! maybe do yo thang here mr VG
            }

            boids[x].velocity = (boids[x].velocity + Avoid).normalized * boid_Speed;
            boids[x].velocity += BoundsVelocityCheck(boids[x].transform.position, boids[x].velocity, boid_Bounds / 2);
            boids[x].transform.position = BoundsPositionCheck(boids[x].transform.position, boid_Bounds / 2);
        }
    }
    public Vector3 BoundsPositionCheck(Vector3 aPoint, Vector3 bounds)
    {
        Vector3 returnPoint = aPoint;

        returnPoint.x = Mathf.Clamp(aPoint.x, -bounds.x, bounds.x);
        returnPoint.y = Mathf.Clamp(aPoint.y, -bounds.y, bounds.y);
        returnPoint.z = Mathf.Clamp(aPoint.z, -bounds.z, bounds.z);

        return returnPoint;
    }

    public Vector3 BoundsVelocityCheck(Vector3 aPoint, Vector3 aVelocity, Vector3 aBounds)
    {
        Vector3 returnVelocity = aVelocity;

        Vector3 min = transform.position - aBounds;
        Vector3 max = transform.position - aBounds;

        if (aPoint.x < transform.position.x - aBounds.x) returnVelocity.x = 1;
        if (aPoint.x > aBounds.x ) returnVelocity.x = -1;
        if (aPoint.y < -aBounds.y) returnVelocity.y = 1;
        if (aPoint.y > aBounds.y ) returnVelocity.y = -1;
        if (aPoint.z < -aBounds.z) returnVelocity.z = 1;
        if (aPoint.z > aBounds.z ) returnVelocity.z = -1;
        return returnVelocity;
    }
}
