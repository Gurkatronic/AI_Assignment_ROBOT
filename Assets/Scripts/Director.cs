using System.Collections.Generic;
using UnityEngine;

public class Director : MonoBehaviour
{
    #region Singleton
    public static Director Instance;
    private void Awake()
    {
        Instance = this;
    }
    #endregion

    public Transform[] DropPodPoints;
    public GameObject DropPod;
    public List<EnemyController> Enemies;

    public GameObject EnemyPrefab;
    public int MaxEnemies = 10;
    public float EnemyTimer = 2;
    float NextEnemy;

    private void Update()
    {
        if(Enemies.Count < MaxEnemies)
        {
            NextEnemy += Time.deltaTime;
            if(NextEnemy > EnemyTimer)
            {
                SpawnEnemy(DropPodPoints[Random.Range(0, DropPodPoints.Length)].position);
                NextEnemy = 0;
            }
        }
    }

    public void SpawnEnemy(Vector3 aPosition)
    {
        DropPod pod = Instantiate(DropPod, aPosition, Quaternion.identity).GetComponent<DropPod>();
        pod.InitializeDropPod(EnemyPrefab);
    }
}
