using UnityEngine;

public class DropPod : MonoBehaviour
{
    GameObject ToSpawn;
    public GameObject Explosion;
    public AudioClip SFX_Open;
    public float ExplosionSize;
    [SerializeField] AudioSource flyingSound;
    public void InitializeDropPod(GameObject anObjectToSpawn)
    {
        ToSpawn = anObjectToSpawn;
    }
    public void Land()
    {
        flyingSound.Stop();
        Instantiate(Explosion, transform.position, Quaternion.identity);
    }
    public void Spawn()
    {
        SoundManager.Instance.SpawnWorldSoundFX(SFX_Open, transform.position);
        Instantiate(ToSpawn, transform.position, Quaternion.identity);
    }
    public void Dissipate()
    {
        Destroy(gameObject);
    }
}
