using NaughtyAttributes;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public enum GridTileType { //holds values of stepping cost
    Asphalt = 2,
    Dirt = 3,
    Grass = 4,
}

[Serializable]
public class GridTile
{
    public GridTile(GameObject anObject) { tile_object = anObject; }
    public readonly GameObject tile_object;
    public GridLayerCost gridType;
}

[Serializable]
public class GridLayerCost {

    [HideInInspector] public string name;
    public LayerMask layerMask;
    public GridTileType gridTileType;
    public int Cost => (int)gridTileType;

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
    
    public static float MapGridMaxDist;
    [SerializeField] int CellSize;
    public float GetCellSize => CellSize;
    Dictionary<Vector2Int, GridTile> tiles = new();
    public List<GridLayerCost> gridLayers = new();
    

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
            GridTile gridTile = new(t.gameObject);

            GridLayerCost matchedLayer = gridLayers.FirstOrDefault(
            layer => (layer.layerMask.value & (1 << t.gameObject.layer)) != 0);

            gridTile.gridType = matchedLayer ?? new GridLayerCost(); //quick way to check null and set either based on it

            //gridTile.gridType;

            tiles.Add(new Vector2Int((int)dividedPosition.x, (int)dividedPosition.z), new GridTile(t.gameObject));
            Debug.Log("<SPAM WARNING> cost of grid: " + gridTile.gridType.Cost + " t layer: " + t.gameObject.layer);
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

    private void OnValidate() {
        GridTileType[] gridTileTypes = (GridTileType[])Enum.GetValues(typeof(GridTileType));

        while(gridLayers.Count > gridTileTypes.Length) {
            gridLayers.RemoveAt(gridLayers.Count - 1);
        }
        
        while(gridLayers.Count < gridTileTypes.Length) {
            gridLayers.Add(new GridLayerCost());
        }

        for(int i = 0; i < gridLayers.Count; i++) {
            gridLayers[i].name = gridTileTypes[i].ToString();
            gridLayers[i].gridTileType = gridTileTypes[i];
        }
    }
}
