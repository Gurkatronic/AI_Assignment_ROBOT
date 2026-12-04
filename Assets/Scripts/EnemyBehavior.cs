using System.Collections.Generic;
using System.IO;
using UnityEngine;

[RequireComponent(typeof(EnemyController))]
public class EnemyBehavior : MonoBehaviour
{
    EnemyController controller;
    private void Awake()
    {
        // controller has the animations + moving + shooting
        controller = GetComponent<EnemyController>();
    }

    private void Start()
    {
        controller.InitializeController();

        // imagine get path would be replaced with "GetDjikstraPath(player.transform.position);"
        List<Vector2Int> path = GetPath(new Vector3(14, 0, -14));

        if (path.Count > 0)
        {
            // You add a list of vector2int (the tiles position in gridspace) as the walk buffer.
            // The controller will walk automatically once you add a path to it's buffer.
            controller.SetMoveBuffer(path);
        }
    }
    private void Update()
    {
        // This is required to update the controller that moves the enemy and makes it shoot.
        controller.UpdateController();

        //MoveNorth();

        // Maybe update your statemachine here? ;)
        if (controller.moveBuffer.Count == 0)
        {
            controller.SetMoveBuffer(GetPath(new Vector3(14, 0, -14)));
        }
    }
    public void MoveNorth() // The most basic way to move the controller (used only for testing)
    {
        Vector2Int myCurrent = controller.GetPosition(transform.position);
        Vector2Int moveForward = myCurrent += new Vector2Int(0, 1);
        controller.AppendMoveBuffer(moveForward);
    }
    public List<Vector2Int> GetPath(Vector3 aGoal)
    {
        List<Vector2Int> path = new List<Vector2Int>();

        // In the beginning for your djikstra you might want a start and goal position in gridspace!
        // GetPosition will return a world pos converted to gridspace
        // (it will always return the closest tile to the position you gave)
        Vector2Int start = controller.GetPosition(transform.position);
        Vector2Int goal = controller.GetPosition(aGoal);


        // you can check if a point is even walkable
        if (!controller.IsWalkable(start) || !controller.IsWalkable(goal))
        {
            return path;
        }

        // you can get the 8 neighbors of a tile
        List<Vector2Int> neighbors = controller.GetNeighbors(start);

        // This current acts as a marker for where i currently am in the algorithm
        Vector2Int current = start;


        controller.map.ContainsKey(new Vector2Int(1, 2));

        for (int i = 0; i < neighbors.Count; i++)
        {
            // can step will see if you can actually walk to this tile FROM x to y
            // if the tile you want to walk to is too far away it won't work
            // CanStep will also do a IsWalkable check for you.
            if (controller.CanStep(current, neighbors[i]))
            {
                current = neighbors[i];
                path.Add(current);
            }
        }

        // The following code is just filling the path with more tiles going positive in x.
        // if at any point i reach a tile that i can't step on, i break the for loop.
        for (int i = 0; i < 100; i++)
        {
            if (controller.CanStep(current, current + new Vector2Int(1, 0)))
            {
                current = current + new Vector2Int(1, 0);
                path.Add(current);
            }
            else
            {
                break;
            }
        }

        // You can also try to shoot at a position! like the player >:)
        // Adding multiple at the same time means that the enemy will
        // stop moving and shoot until it's shoot buffer is empty

        // Remember! The shoot buffer is not part of the grid positions,
        // It only lives in world position.
        controller.AddShootBuffer(transform.position + new Vector3(10, 0, 0));
        controller.AddShootBuffer(transform.position + new Vector3(-10, 0, 0));
        controller.AddShootBuffer(transform.position + new Vector3(0, 0, 10));
        controller.AddShootBuffer(transform.position + new Vector3(0, 0, -10));

        return path;
    }
}
