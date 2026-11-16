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
            t.transform.position = new Vector3(
                Mathf.FloorToInt(t.transform.position.x),
                Mathf.FloorToInt(t.transform.position.y),
                Mathf.FloorToInt(t.transform.position.z));

            Vector3 dividedPosition = t.position / CellSize;

            newTile.tile_object = t.gameObject;
            newTile.tile_position = new Vector2Int((int)dividedPosition.x, (int)dividedPosition.z);

            tiles.Add(newTile);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        foreach(GridTile t in tiles)
        {
            Gizmos.DrawWireSphere(new Vector3(t.tile_position.x, 0, t.tile_position.y) * CellSize, 0.3f);
        }
    }
}
