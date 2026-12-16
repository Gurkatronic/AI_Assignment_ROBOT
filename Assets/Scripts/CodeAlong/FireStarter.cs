using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireStarter : MonoBehaviour
{
    Queue<Vector2Int> unvisitedGrids = new();
    List<Vector2Int> visitedGrids = new();
    List<Vector2Int> directions = new();

    [SerializeField] GameObject fireEffect;

    private void Awake() {
        directions.Add(new Vector2Int(-1, 0));
        directions.Add(new Vector2Int(0, -1));
        directions.Add(new Vector2Int(1, 0));
        directions.Add(new Vector2Int(0, 1));
    }

    private void Start() {
        if (fireEffect == null) return;
        
        StartCoroutine(StartFire());
    }

    IEnumerator StartFire() {

        MapGrid mapGrid = MapGrid.Instance;
        Vector2Int startPos = GetPosition(transform.position);
        unvisitedGrids.Enqueue(startPos);
        visitedGrids.Add(startPos);

        int maxRange = 18;
        int loopCount = 0;
        float spreadTime = 0.5f;

        WaitForSeconds spreadPause = new(spreadTime);

        if (mapGrid != null) {

            while (unvisitedGrids.Count > 0) {
                if (loopCount >= maxRange)
                    break;

                startPos = unvisitedGrids.Dequeue();

                foreach (Vector2Int direction in directions) {
                    Vector2Int newDir = startPos + direction;

                    if (!visitedGrids.Contains(newDir) && mapGrid.GetTiles().ContainsKey(newDir)) {
                        Vector3 spawnPos = mapGrid.GetTiles()[newDir].tile_object.transform.position;

                        GameObject spawnedFire = Instantiate(fireEffect, spawnPos, Quaternion.identity);
                        float timeDestroy = (maxRange - loopCount) + spreadTime;
                        Destroy(spawnedFire, timeDestroy);
                        Debug.Log(spawnPos);
                        visitedGrids.Add(newDir);
                        unvisitedGrids.Enqueue(newDir);
                        yield return new WaitForSeconds(0.05f);
                    }
                }
                yield return spreadPause;

                loopCount++;
            }

            

        }



        yield return null;
    }

    //Vector2Int GetPosition(Vector3 pos) {

    //    Vector2Int returnalPos = new Vector2Int();

    //    returnalPos.x = Mathf.CeilToInt(pos.x);
    //    returnalPos.y = Mathf.CeilToInt(pos.z);


    //    return returnalPos;
    //}

    public Vector2Int GetPosition(Vector3 world) {
        Vector2Int returnValue = Vector2Int.zero;
        float minDist = float.MaxValue;
        foreach (var t in MapGrid.Instance.GetTiles()) {
            float curDist = Vector3.Distance(world, t.Value.tile_object.transform.position);
            if (curDist < minDist) {
                returnValue = t.Key;
                minDist = curDist;
            }
        }
        return returnValue;
    }
}
