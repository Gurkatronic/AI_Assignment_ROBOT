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

        Boid boid = boidObject.GetComponent<Boid>();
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
            boids[x].velocity += BoundsVelocityCheck(boids[x].transform.position, boid_Bounds * 0.5f);
            boids[x].transform.position = BoundsPositionCheck(boids[x].transform.position, boid_Bounds * 0.5f);
        }
    }
    public Vector3 BoundsPositionCheck(Vector3 aPoint, Vector3 aHalfBounds)
    {
        Vector3 min = transform.position - aHalfBounds;
        Vector3 max = transform.position + aHalfBounds;

        aPoint.x = Mathf.Clamp(aPoint.x, min.x, max.x);
        aPoint.y = Mathf.Clamp(aPoint.y, min.y, max.y);
        aPoint.z = Mathf.Clamp(aPoint.z, min.z, max.z);

        return aPoint;
    }

    public Vector3 BoundsVelocityCheck(Vector3 aPoint, Vector3 aHalfBounds)
    {
        Vector3 min = transform.position - aHalfBounds;
        Vector3 max = transform.position + aHalfBounds;
        Vector3 steer = Vector3.zero;

        if (aPoint.x < min.x) steer.x = (min.x - aPoint.x) + boid_Speed;
        else if (aPoint.x > max.x) steer.x = (max.x - aPoint.x) - boid_Speed;

        if (aPoint.y < min.y) steer.y = (min.y - aPoint.y) + boid_Speed;
        else if (aPoint.y > max.y) steer.y = (max.y - aPoint.y) - boid_Speed;

        if (aPoint.z < min.z) steer.z = (min.z - aPoint.z) + boid_Speed;
        else if (aPoint.z > max.z) steer.z = (max.z - aPoint.z) - boid_Speed;

        return steer;
    }
}
