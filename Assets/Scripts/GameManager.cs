using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Transform playerTrans;


    private void Awake() {
        Instance = this;
    }
}
