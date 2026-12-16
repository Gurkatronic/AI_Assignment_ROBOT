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

    [SerializeField] Transform[] DropPodPoints;
    [SerializeField] GameObject DropPod;
    [SerializeField] List<EnemyController> Enemies;

    [SerializeField] GameObject EnemyPrefab;
    [SerializeField] int MaxEnemies = 10;
    [SerializeField] float EnemyTimer = 2;

    [SerializeField] int MaxBoids = 10;
    [SerializeField] float BoidTimer = 2;

    [SerializeField] BirdController birdController;
    float NextEnemy;
    float NextBoid;

    private void Start()
    {
        Debug.Log("Max enemies is at: " + MaxEnemies);
        for (int i = 0; i < MaxBoids; i++)
        {
            birdController.SpawnBoid();
        }
    }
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
        //
        if (birdController.BirdCount < MaxBoids)
        {
            NextBoid += Time.deltaTime;
            if (NextBoid > BoidTimer)
            {
                birdController.SpawnBoid();
                NextBoid = 0;
            }
        }
    }

    public void SpawnEnemy(Vector3 aPosition)
    {
        DropPod pod = Instantiate(DropPod, aPosition, Quaternion.identity).GetComponent<DropPod>();
        pod.InitializeDropPod(EnemyPrefab);
    }

    public void AddEnemy(EnemyController enemy) => Enemies.Add(enemy); 
    public bool HasEnemy(EnemyController enemy) => Enemies.Contains(enemy); 
    public void RemoveEnemy(EnemyController enemy) { if(Enemies.Contains(enemy)) Enemies.Remove(enemy); }
}
