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
    [SerializeField] GameObject Projectile;

    public Dictionary<Vector2Int, TileContext> map = new Dictionary<Vector2Int, TileContext>();
    public List<Vector3> moveBuffer = new List<Vector3>();
    public List<Vector3> shootBuffer = new List<Vector3>();

    const float fireRate = 0.7f;
    float nextFire = 0;

    Vector3 CurrentWorldPosition;
    public void InitializeController()
    {
        float minDist = float.MaxValue;
        controller_Animator.SetGrounded(true);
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
        if (shootBuffer.Count > 0)
        {
            if (nextFire < 1) nextFire += Time.deltaTime * fireRate;
            if (nextFire >= 1)
            {
                Shoot(shootBuffer[0]);
                shootBuffer.RemoveAt(0);
                nextFire = 0;
            }

            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, CurrentWorldPosition, controller_MovementSpeed * Time.deltaTime);

        Vector3 forward = Vector3.Scale((CurrentWorldPosition - transform.position).normalized, new Vector3(1, 0, 1));
        if (forward.magnitude > 0.1f) transform.forward = forward.normalized;

        controller_Animator.SetMovement(moveBuffer.Count == 0 ? new Vector2(0, 0) : new Vector2(0, 1));
        if (moveBuffer.Count == 0) return;

        float curDistGridPos = Vector3.Distance(transform.position, CurrentWorldPosition);
        if (curDistGridPos > 0.01f) return;

        CurrentWorldPosition = moveBuffer[0];
        moveBuffer.RemoveAt(0);
    }

    public void AddShootBuffer(Vector3 aPosition)
    {
        shootBuffer.Add(aPosition);
    }

    public void SetMoveBuffer(List<Vector2Int> somePositions)
    {
        for (int i = 0; i < somePositions.Count; i++)
        {
            if (!TryMove(somePositions[i]))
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
            float curDist = Vector3.Distance(world, t.Value.tile.tile_object.transform.position);
            if (curDist < minDist)
            {
                returnValue = t.Key;
                minDist = curDist;
            }
        }
        return returnValue;
    }
    public bool IsWalkable(Vector2Int pos) => map.ContainsKey(pos);
    public bool CanStep(Vector2Int from, Vector2Int to)
    {
        return IsWalkable(to) && Mathf.Abs(to.x - from.x) <= 1 && Mathf.Abs(to.y - from.y) <= 1;
    }
    static readonly Vector2Int[] Directions =
    {
        new Vector2Int( 1,  0), new Vector2Int(-1,  0),
        new Vector2Int( 0,  1), new Vector2Int( 0, -1),
        new Vector2Int( 1,  1), new Vector2Int( 1, -1),
        new Vector2Int(-1,  1), new Vector2Int(-1, -1),
    };
    public List<Vector2Int> GetNeighbors(Vector2Int pos)
    {
        var result = new List<Vector2Int>();

        foreach (Vector2Int dir in Directions)
        {
            Vector2Int next = pos + dir;
            if (!map.ContainsKey(next)) continue;

            bool isDiagonal = dir.x != 0 && dir.y != 0;
            if (isDiagonal &&
                (!map.ContainsKey(pos + new Vector2Int(dir.x, 0)) ||
                 !map.ContainsKey(pos + new Vector2Int(0, dir.y))))
                continue;

            result.Add(next);
        }
        return result;
    }
    private void Shoot(Vector3 aPosition)
    {
        Vector3 direction = aPosition - transform.position;
        transform.forward = direction.normalized;
        controller_Animator.SetTrigger("Shoot");

        Vector3 spawnPos = transform.position;
        spawnPos += transform.forward * 1.1f;
        spawnPos += Vector3.up * 1.1f;

        Projectile bullet = Instantiate(Projectile, spawnPos, Quaternion.identity).GetComponent<Projectile>();
        bullet.Initialize(direction.normalized * 100f, 5.0f);
    }
    private void OnDrawGizmos()
    {
        if (moveBuffer == null) return;
        if (shootBuffer == null) return;

        if(shootBuffer.Count > 0)
        {
            float radius = 0.6f;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position + new Vector3(0, 5, 0), radius);
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position + new Vector3(0, 5, 0), radius * nextFire);
        }

        Gizmos.color = Color.yellow;
        foreach (Vector3 pos in moveBuffer)
        {
            Gizmos.DrawWireSphere(pos, 0.4f);
        }
    }
}
