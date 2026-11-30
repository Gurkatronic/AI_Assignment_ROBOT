using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public struct TileContext
    {
        // How the enemy sees and defines the tiles in the world
        // pssst, maybe you could add like idk h cost? g cost? maybe even f cost?
        public TileContext(GridTile aTile) { tile = aTile; }
        public GridTile tile;
    }

    [SerializeField] RobotAnimator controller_Animator;
    [SerializeField] float controller_MovementSpeed;

    public Dictionary<Vector2Int, TileContext> map = new Dictionary<Vector2Int, TileContext>();
    public List<Vector3> moveBuffer = new List<Vector3>();

    Vector3 CurrentWorldPosition;
    public void InitializeController()
    {
        float minDist = float.MaxValue;
        foreach (var t in MapGrid.Instance.GetTiles())
        {
            float curDist = Vector3.Distance(transform.position, t.Value.tile_object.transform.position);
            if (curDist < minDist)
            {
                CurrentWorldPosition = t.Value.tile_object.transform.position;
                minDist = curDist;
            }
            map.Add(t.Key, new TileContext(t.Value));
        }
        transform.position = CurrentWorldPosition;
    }
    public void UpdateController()
    {
        transform.position = Vector3.MoveTowards(transform.position, CurrentWorldPosition, controller_MovementSpeed * Time.deltaTime);

        if (moveBuffer.Count == 0) return;

        float curDistGridPos = Vector3.Distance(transform.position, CurrentWorldPosition);

        if (curDistGridPos > 0.01f) return;

        CurrentWorldPosition = moveBuffer[0];
        moveBuffer.RemoveAt(0);
    }

    public void SetMoveBuffer(List<Vector2Int> somePositions)
    {
        for (int i = 0; i < somePositions.Count; i++)
        {
            if(!TryMove(somePositions[i]))
            {
                return;
            }
        }
    }
    public bool TryMove(Vector2Int aPosition)
    {
        if (!map.ContainsKey(aPosition))
        {
            moveBuffer.Clear();
            return false;
        }

        Vector3 from = moveBuffer.Count > 0 ? moveBuffer[moveBuffer.Count - 1] : transform.position;
        if (Vector3.Distance(from, map[aPosition].tile.tile_object.transform.position) > MapGrid.MapGridMaxDist)
        {
            return false;
        }

        moveBuffer.Add(map[aPosition].tile.tile_object.transform.position);
        return true;
    }

    public Vector2Int GetPosition(Vector3 world)
    {
        Vector2Int returnValue = Vector2Int.zero;
        float minDist = float.MaxValue;
        foreach (var t in map)
        {
            float curDist = Vector3.Distance(transform.position, t.Value.tile.tile_object.transform.position);
            if (curDist < minDist)
            {
                returnValue = t.Key;
                minDist = curDist;
            }
        }
        return returnValue;
    }
    private void OnDrawGizmos()
    {
        if (moveBuffer == null) return;
        Gizmos.color = Color.yellow;
        foreach (Vector3 pos in moveBuffer)
        {
            Gizmos.DrawWireSphere(pos, 0.4f);
        }
    }
}
