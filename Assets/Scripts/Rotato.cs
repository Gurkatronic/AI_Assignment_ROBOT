using UnityEngine;

public class Rotato : MonoBehaviour
{
    void Update()
    {
        transform.localEulerAngles += new Vector3(0, 1, 0) * 180 * Time.deltaTime;
    }
}
