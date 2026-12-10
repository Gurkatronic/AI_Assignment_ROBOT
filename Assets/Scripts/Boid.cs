using UnityEngine;

public class Boid : MonoBehaviour
{
    public Vector3 velocity;
    [SerializeField] Transform[] wings;

    Vector3 wingUp = new Vector3(0, 0, 45);
    Vector3 wingDown = new Vector3(0, 0, -45);

    float flappingFrequency = 7.0f;
    void Update()
    {
        transform.position += velocity * Time.deltaTime;
        transform.forward = velocity.normalized;

        float t = (Mathf.Cos(((transform.position.x + transform.position.z) * flappingFrequency)) + 1) / 2;

        wings[0].transform.localEulerAngles = Vector3.Lerp(wingDown, wingUp, t);
        wings[1].transform.localEulerAngles = Vector3.Lerp(wingDown + new Vector3(0, 180, 0), wingUp + new Vector3(0, 180, 0), t);
    }
}
