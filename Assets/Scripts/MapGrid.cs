using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class GridTile
{
    public GridTile(GameObject anObject) { tile_object = anObject; }
    public readonly GameObject tile_object;
}

public class MapGrid : MonoBehaviour
{
    #region Singleton
    public static MapGrid Instance;
    private void Awake()
    {
        Instance = this;
    }
    #endregion

    public static float MapGridMaxDist = 1;
    [SerializeField] int CellSize;
    public float GetCellSize => CellSize;
    Dictionary<Vector2Int, GridTile> tiles = new();

    public Dictionary<Vector2Int, GridTile> GetTiles()
    {
        if (tiles.Count == 0) FetchGrid();
        return tiles;
    }

    [ContextMenu("FetchGrid")]
    public void FetchGrid()
    {
        MapGridMaxDist = CellSize * 1.5f;
        List<Transform> children = GetComponentsInChildren<Transform>().ToList();
        if (children.Contains(transform)) children.Remove(transform);

        tiles.Clear();

        foreach (Transform t in children)
        {
            t.transform.position = new Vector3(
                Mathf.FloorToInt(t.transform.position.x),
                Mathf.FloorToInt(t.transform.position.y),
                Mathf.FloorToInt(t.transform.position.z));

            Vector3 dividedPosition = t.position / CellSize;

            tiles.Add(new Vector2Int((int)dividedPosition.x, (int)dividedPosition.z), new GridTile(t.gameObject));
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        foreach (var t in tiles)
        {
            Gizmos.DrawWireSphere(new Vector3(t.Key.x, 0, t.Key.y) * CellSize, 0.3f);
        }
    }
}
