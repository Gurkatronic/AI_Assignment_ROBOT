using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class GridTile
{
    public Vector2Int tile_position;
    public GameObject tile_object;
}

public class MapGrid : MonoBehaviour
{
    [SerializeField] int CellSize;
    List<GridTile> tiles = new();

    [ContextMenu("FetchGrid")]
    public void FetchGrid()
    {
        List<Transform> children = GetComponentsInChildren<Transform>().ToList();
        if (children.Contains(transform)) children.Remove(transform);

        tiles.Clear();

        foreach(Transform t in children)
        {
            GridTile newTile = new GridTile();
            Vector3 dividedPosition = t.position / CellSize;

            newTile.tile_object = t.gameObject;
            newTile.tile_position = new Vector2Int((int)dividedPosition.x, (int)dividedPosition.z);

            tiles.Add(newTile);
        }
    }
}
