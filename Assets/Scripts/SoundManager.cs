using UnityEngine;

public class SoundManager : MonoBehaviour
{
    #region Singleton
    public static SoundManager Instance;
    private void Awake()
    {
        Instance = this;
    }
    #endregion

    [SerializeField] GameObject SFX_WorldPrefab;
    public void SpawnWorldSoundFX(AudioClip aClip, Vector3 aPosition)
    {
        GameObject obj = Instantiate(SFX_WorldPrefab, aPosition, Quaternion.identity); 
        obj.GetComponent<AudioSource>().clip = aClip;
        obj.GetComponent<AudioSource>().Play();
        Destroy(obj, 4);
    }
}
