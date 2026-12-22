using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;

public class Director : Statemachine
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
    [SerializeField] List<EnemyController> Enemies; // Control the update of this EnemyController.UpdateController()

    [SerializeField] GameObject EnemyPrefab;
    [SerializeField] int MaxEnemies = 10;
    [SerializeField] float EnemyTimer = 2;

    [SerializeField] int MaxBoids = 10;
    [SerializeField] float BoidTimer = 2;

    [SerializeField] BirdController birdController; //Control update of this
    float NextEnemy;
    float NextBoid;

    State playState = new();
    State pauseState = new();

    private void Start()
    {
        playState = new();
        pauseState = new();
        //playState.enterActions.Add(SpawnStartBoids);
        playState.updateActions.Add(UpdateSpawning);
        playState.updateActions.Add(UpdateEnemies);

        pauseState.enterActions.Add(() => Debug.Log("Im paused"));
        pauseState.enterActions.Add(() => Time.timeScale = 0);
        pauseState.exitActions.Add(() => Time.timeScale = 1);
        pauseState.exitActions.Add(() => Debug.Log("Im unpaused now lol"));


        allStates.Add(playState);
        allStates.Add(pauseState);

        ChangeState(playState);
        SpawnStartBoids();
    }

    private void Update() {
        UpdateStatemachine();
    }

    private void FixedUpdate() {
        FixedUpdateStatemachine();
    }

    void UpdateSpawning() {
        if (Enemies.Count < MaxEnemies) {
            NextEnemy += Time.deltaTime;
            if (NextEnemy > EnemyTimer) {
                SpawnEnemy(DropPodPoints[Random.Range(0, DropPodPoints.Length)].position);
                NextEnemy = 0;
            }
        }
        //
        if (birdController.BirdCount < MaxBoids) {
            NextBoid += Time.deltaTime;
            if (NextBoid > BoidTimer) {
                birdController.SpawnBoid();
                NextBoid = 0;
            }
        }
    }

    void SpawnStartBoids() {
        for (int i = 0; i < MaxBoids; i++) {
            birdController.SpawnBoid();
        }
    }

    public void SpawnEnemy(Vector3 aPosition)
    {
        DropPod pod = Instantiate(DropPod, aPosition, Quaternion.identity).GetComponent<DropPod>();
        pod.InitializeDropPod(EnemyPrefab);
    }

    public void UpdateEnemies() {
        for(int i = Enemies.Count-1; i >= 0; i--) {
            if (Enemies[i].TryGetComponent(out Statemachine statemachine)) {
                statemachine.UpdateStatemachine();
            }
        }
    }

    [Button("Pause state")]
    public void SwitchStatePause() {
        ChangeState(pauseState);
    }
    [Button("play state")]
    public void SwitchStatePlay() {
        ChangeState(playState);
    }

    public void AddEnemy(EnemyController enemy) => Enemies.Add(enemy); 
    public bool HasEnemy(EnemyController enemy) => Enemies.Contains(enemy); 
    public void RemoveEnemy(EnemyController enemy) { if(Enemies.Contains(enemy)) Enemies.Remove(enemy); }
}
