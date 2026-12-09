using UnityEngine;

public class Boid : MonoBehaviour
{
    public Vector3 velocity;
    void Update()
    {
        transform.position += velocity * Time.deltaTime;
        transform.forward = velocity.normalized;
    }
}
