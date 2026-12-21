using NaughtyAttributes;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

[RequireComponent(typeof(EnemyController))]
public class EnemyBehavior : Statemachine
{
    [SerializeField] string ActiveState = "";
    EnemyController controller;

    [SerializeField] int shootRange = 5;
    Transform playerTrans;

    State idleState = new();
    State trackingState = new();
    ActionTimer retrackTimer = new(0.5f);
    ActionTimer idleChillTimer = new(2f);
    State aimingState = new();
    State fleeState = new();

    private void Awake()
    {
        // controller has the animations + moving + shooting
        controller = GetComponent<EnemyController>();
        playerTrans = GameManager.Instance.playerTrans;
    }

    private void Start()
    {
        controller.InitializeController();
        //controller.moveComplete += CheckPlayerRange;

        //// imagine get path would be replaced with "GetDjikstraPath(player.transform.position);"
        //List<Vector2Int> path = GetPath(playerTrans.position);

        //if (path.Count > 0)
        //{
        //    // You add a list of vector2int (the tiles position in gridspace) as the walk buffer.
        //    // The controller will walk automatically once you add a path to it's buffer.
        //    controller.SetMoveBuffer(path);
        //}
        PrepareStates();
        ChangeState(idleState);
    }

    void PrepareStates() {
        //idle - make a short walking path and look for the player, if player found start tracking
        idleState.enterActions.Add(() => ActiveState = "idle state");
        idleState.updateActions.Add(EnemyIdle);
        idleState.exitActions.Add(idleChillTimer.ResetTimer);
        //tracking - use a pathfinder to find the player move towards, if player is close start aiming
        trackingState.enterActions.Add(() => ActiveState = "Tracking state");
        trackingState.updateActions.Add(EnemyTracking);
        trackingState.exitActions.Add(retrackTimer.ResetTimer);
        //aiming - shoot at player x amount of times. See if player is within range, start tracking
        aimingState.enterActions.Add(() => ActiveState = "Aiming state");
        aimingState.enterActions.Add(EnemyFire);
        aimingState.updateActions.Add(EnemyAiming);
        //flee - low health move away from the player
        fleeState.enterActions.Add(() => ActiveState = "Flee state");
        fleeState.updateActions.Add(EnemyFleeing);

        allStates = new() { idleState, trackingState, aimingState, fleeState };

        foreach(State state in allStates) {
            state.updateActions.Add(controller.UpdateController);
        }
    }

    void EnemyIdle() {
        //find a path to just walk around
        int rangeToTrack = 10;
        int idleSteps = 6;
        if(controller.moveBuffer.Count <= 0) {
            if (idleChillTimer.UpdateTimer())
                controller.SetMoveBuffer(GetIdlePath(idleSteps));
            else {
                if(DistanceVectorInt(controller.GetPosition(transform.position), controller.GetPosition(playerTrans.position)) < rangeToTrack){
                    ChangeState(trackingState);
                    return;
                }
            }

        }
    }

    void EnemyTracking() {
        Vector2Int current = controller.GetPosition(transform.position);
        Vector2Int playerPos = controller.GetPosition(playerTrans.position);

        int detectionLost = 15;
        if (DistanceVectorInt(current, playerPos) > detectionLost) {
            ChangeState(idleState);
            return;
        }

        if (!retrackTimer.UpdateTimer()) return;

        CheckPlayerRange(current);
        if (currentState == aimingState) return;

        int rangeForRetrack = 0;
        if (controller.moveBuffer.Count > rangeForRetrack) return;

        
        controller.SetMoveBuffer(GetPath(playerTrans.position));
    }

    void EnemyFleeing() {
        //Run away from player
        if (controller.moveBuffer.Count > 0) return;

        int fearDropRange = 12;

        Vector2Int playerPos = controller.GetPosition(playerTrans.position);
        Vector2Int current = controller.GetPosition(transform.position);

        if (DistanceVectorInt(current, playerPos) > fearDropRange) {
            ChangeState(idleState);
            return;
        }

        //get the distance away from player and pick the tile with the highest distance
        Vector2Int bestEscape = current;
        int bestDistance = DistanceCost(current, playerPos);

        foreach(Vector2Int neighbor in controller.GetNeighbors(current)) {
            if(controller.CanStep(current, neighbor)) {
                int neighborDist = DistanceCost(neighbor, playerPos);
                if(neighborDist > bestDistance) {
                    bestDistance = neighborDist;
                    bestEscape = neighbor;
                }
            }
        }

        if (bestEscape != current)
            controller.AppendMoveBuffer(bestEscape);



        //keep moving away from player
    }

    void EnemyFire() {
        int burst = 4;
        
        for(int i = 0; i < burst; i++) {
            controller.AddShootBuffer(playerTrans.position);
        }

        //CheckPlayerRange() if not in range track else keep shooting
    }

    void EnemyAiming() {
        int shotsBeforeReaim = 2;
        int aimingRangeOffset = 2;

        if (controller.shootBuffer.Count > shotsBeforeReaim) return;

        if(controller.shootBuffer.Count > 0) {
            Vector2Int nextShotPos = controller.GetPosition(controller.shootBuffer[0]);
            if(DistanceVectorInt(nextShotPos, controller.GetPosition(playerTrans.position)) > aimingRangeOffset) {
                controller.shootBuffer.Clear();
                CheckPlayerRange(controller.GetPosition(transform.position));
                return;
            }
        }
        else {
            ChangeState(trackingState);
        }
        
    }
    public void UpdateEnemy()
    {
        //// This is required to update the controller that moves the enemy and makes it shoot.
        //controller.UpdateController();

        ////MoveNorth();

        //// Maybe update your statemachine here? ;)
        //if (controller.moveBuffer.Count == 0)
        //{
        //    controller.SetMoveBuffer(GetPath(playerTrans.position));
        //}
    }

    public void MoveNorth() // The most basic way to move the controller (used only for testing)
    {
        Vector2Int myCurrent = controller.GetPosition(transform.position);
        Vector2Int moveForward = myCurrent += new Vector2Int(0, 1);
        if (controller.CanStep(myCurrent, moveForward)) controller.AppendMoveBuffer(moveForward);
    }

    public List<Vector2Int> GetIdlePath(int steps) {
        List<Vector2Int> path = new();
        HashSet<Vector2Int> visited = new();
        Vector2Int current = controller.GetPosition(transform.position);

        for(int i = 0; i < steps; i++) {
            List<Vector2Int> validNeighbors = new();

            foreach(Vector2Int neighbor in controller.GetNeighbors(current)) {
                if(controller.CanStep(current, neighbor) && !visited.Contains(neighbor)) {
                    validNeighbors.Add(neighbor);
                }
            }

            if (validNeighbors.Count <= 0) break;

            Vector2Int randomTile = validNeighbors[Random.Range(0, validNeighbors.Count)];
            visited.Add(randomTile);
            current = randomTile;
            path.Add(randomTile);
        }

        return path;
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
        

        // This current acts as a marker for where i currently am in the algorithm
        Vector2Int current = start;

        //return BFSPath(goal);
        //return DjikstraPath(goal);
        //return AstarPath(goal);

        return AstarPathing(goal);

        //return AstarPathing(goal);
        //return FloodFillPathing(goal);
        return BFSPathingAgain(goal);

        //visitedNodes.Add(current);
        //unvisitedNodes.Enqueue(current);
        //Dictionary<Vector2Int, Vector2Int> cameFrom = new();
        //bool foundGoal = false;

        //int loopDefense = 1000;
        //int loopCount = 0;

        //while(unvisitedNodes.Count > 0) {
        //    Vector2Int currentNode = unvisitedNodes.Dequeue();
            

        //    if (currentNode == goal) {
        //        foundGoal = true;
        //        break;
        //    }

        //    List<Vector2Int> neighbors = controller.GetNeighbors(currentNode);

        //    foreach (Vector2Int neighbor in neighbors) {
        //        if (!controller.CanStep(currentNode, neighbor)) continue;
        //        if (visitedNodes.Contains(neighbor)) continue;

        //        visitedNodes.Add(neighbor);
        //        cameFrom[neighbor] = currentNode;
        //        unvisitedNodes.Enqueue(neighbor);

        //    }

        //    loopCount++;
        //}

        //if(foundGoal) {
        //    Vector2Int step = goal;
        //    while(step != start) {
        //        path.Add(step);
        //        step = cameFrom[step];
        //    }
        //    path.Reverse();
        //}

        //while(unvisitedNodes.Count > 0) {
        //    List<Vector2Int> neighbors = controller.GetNeighbors(current);

        //    if (neighbors.Contains(prioNeighbor)) {
        //        unvisitedNodes.Enqueue(prioNeighbor);
        //    }
        //    Vector2Int newPos = unvisitedNodes.Dequeue();
        //    if(controller.CanStep(current, newPos)) {
        //        path.Add(newPos);
        //        current = newPos;
        //        prioNeighbor += prioDirection;
        //    }
        //}

        //while(controller.map.ContainsKey(prioNeighbor) && controller.CanStep(current, prioNeighbor)) {
        //    path.Add(prioNeighbor);
        //    current = prioNeighbor;
        //    prioNeighbor += current + prioDirection;
        //}

        //for (int i = 0; i < neighbors.Count; i++)
        //{
        //    // can step will see if you can actually walk to this tile FROM x to y
        //    // if the tile you want to walk to is too far away it won't work
        //    // CanStep will also do a IsWalkable check for you.
        //    if (controller.CanStep(current, neighbors[i]))
        //    {
        //        current = neighbors[i];
        //        path.Add(current);
        //    }
        //}

        //// The following code is just filling the path with more tiles going positive in x.
        //// if at any point i reach a tile that i can't step on, i break the for loop.
        //for (int i = 0; i < 100; i++)
        //{
        //    if (controller.CanStep(current, current + new Vector2Int(1, 0)))
        //    {
        //        current = current + new Vector2Int(1, 0);
        //        path.Add(current);
        //    }
        //    else
        //    {
        //        break;
        //    }
        //}

        //// You can also try to shoot at a position! like the player >:)
        //// Adding multiple at the same time means that the enemy will
        //// stop moving and shoot until it's shoot buffer is empty

        //// Remember! The shoot buffer is not part of the grid positions,
        //// It only lives in world position.
        //controller.AddShootBuffer(transform.position + new Vector3(10, 0, 0));
        //controller.AddShootBuffer(transform.position + new Vector3(-10, 0, 0));
        //controller.AddShootBuffer(transform.position + new Vector3(0, 0, 10));
        //controller.AddShootBuffer(transform.position + new Vector3(0, 0, -10));

        return path;

    }

    Vector2Int GetFastDirection(Vector3 targetPos) {
        Vector3 moveDir = (targetPos - transform.position).normalized;
        //Debug.Log("moveDir on enemy: X" + moveDir.x + " z: " + moveDir.z);
        Vector2Int startDirection = Vector2Int.zero;

        startDirection.x = Mathf.RoundToInt(moveDir.x);
        startDirection.y = Mathf.RoundToInt(moveDir.z); //this is to set the start direction 

        //Debug.Log("Start dir: " + startDirection);
        return startDirection;
    }

    [Button("Go towards player")]
    public void StartTracking() {
        // imagine get path would be replaced with "GetDjikstraPath(player.transform.position);"
        List<Vector2Int> path = GetPath(playerTrans.position);

        if (path.Count > 0) {
            // You add a list of vector2int (the tiles position in gridspace) as the walk buffer.
            // The controller will walk automatically once you add a path to it's buffer.
            controller.SetMoveBuffer(path);
        }
    }

    public void CheckPlayerRange(Vector2Int currentPos) {
        Vector2Int playerPos = controller.GetPosition(playerTrans.position);
        if (DistanceVectorInt(currentPos, playerPos) > shootRange) return;

        Vector3 origin = transform.position + Vector3.up;
        Vector3 target = playerTrans.position;
        Vector3 toTarget = target - origin;
        float distance = toTarget.magnitude;

        Ray ray = new(origin, toTarget.normalized);
        Debug.DrawRay(origin, toTarget, Color.red, 1f);

        if (Physics.Raycast(ray, out RaycastHit hit, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) {
            if (hit.transform == playerTrans || hit.transform.IsChildOf(playerTrans)) {
                //change state to shooting here
                ChangeState(aimingState);
            }
        }
    }

    List<Vector2Int> FloodFillPathing(Vector2Int goal) {
        Queue<Vector2Int> unvisited = new();
        Dictionary<Vector2Int, Vector2Int> cameFrom = new();
        HashSet<Vector2Int> visited = new();

        List<Vector2Int> path = new();

        Vector2Int start = controller.GetPosition(transform.position);
        visited.Add(goal);
        unvisited.Enqueue(goal);

        while(unvisited.Count > 0) {
            Vector2Int current = unvisited.Dequeue();

            if (current == start)
                break;

            foreach(Vector2Int neighbor in controller.GetNeighbors(current)) {
                if (visited.Contains(neighbor)) continue;
                if (!controller.CanStep(neighbor, current)) continue; //Flipping here because pathing is backwards
                visited.Add(neighbor);
                unvisited.Enqueue(neighbor);
                cameFrom[neighbor] = current; 
            }
            
        }

        if (!visited.Contains(start)) //Check if algoritm has visited the start position
            return path;

        Vector2Int pathPos = start; //Start adding from start to goal
        while(pathPos != goal) {
            pathPos = cameFrom[pathPos]; //Get what tile we visited when we got to this tile
            path.Add(pathPos);
        }

        return path;
    }

    List<Vector2Int> BFSPathingAgain(Vector2Int goal) {
        Dictionary<Vector2Int, Vector2Int> cameFrom = new();
        HashSet<Vector2Int> visited = new();
        Queue<Vector2Int> unvisited = new();
        List<Vector2Int> path = new();

        Vector2Int start = controller.GetPosition(transform.position);
        visited.Add(start);

        unvisited.Enqueue(start);

        while(unvisited.Count > 0) {
            Vector2Int current = unvisited.Dequeue();

            foreach(Vector2Int neighbor in controller.GetNeighbors(current)) {
                if (visited.Contains(neighbor)) continue;
                if (!controller.CanStep(current, neighbor)) continue;

                visited.Add(neighbor);
                unvisited.Enqueue(neighbor);
                cameFrom[neighbor] = current;

            }
            Debug.Log(current);
        }

        if(!visited.Contains(goal)) {
            return path;
        }

        Vector2Int pathPos = goal;

        while(pathPos != start) {
            path.Add(pathPos);
            pathPos = cameFrom[pathPos];
            
        }
        path.Reverse();
        return path;
    }





    //BFS search pattern
    List<Vector2Int> BFSPath(Vector2Int targetPos) {
        Dictionary<Vector2Int, Vector2Int> cameFrom = new();
        Queue<Vector2Int> unvisited = new();
        List<Vector2Int> visited = new();
        List<Vector2Int> path = new();

        Vector2Int start = controller.GetPosition(transform.position);

        unvisited.Enqueue(start);

        while(unvisited.Count > 0) {
            Vector2Int current = unvisited.Dequeue();

            foreach(Vector2Int neighbor in controller.GetNeighbors(current)) {
                if(!visited.Contains(neighbor) && !unvisited.Contains(neighbor)) {
                    if(controller.CanStep(current, neighbor)) {
                        unvisited.Enqueue(neighbor);
                        cameFrom[neighbor] = current;
                    }
                }
            }

            visited.Add(current);
        }

        if(!visited.Contains(start)) {
            return null;
        }

        Vector2Int pathPos = targetPos;

        while(pathPos != start) {
            path.Add(pathPos);
            pathPos = cameFrom[pathPos];
        }
        path.Reverse();

        return path;
    }

    List<Vector2Int> DjikstraPath(Vector2Int targetPos) {
        Dictionary<Vector2Int, Vector2Int> cameFrom = new();
        Dictionary<Vector2Int, float> tileCost = new();

        Queue<Vector2Int> unvisited = new();
        List<Vector2Int> visited = new();
        List<Vector2Int> path = new();
        

        Vector2Int start = controller.GetPosition(transform.position);
        tileCost[start] = 0;

        unvisited.Enqueue(start);

        while (unvisited.Count > 0) {
            Vector2Int current = unvisited.Dequeue();

            if (current == targetPos)
                break;

            foreach (Vector2Int neighbor in controller.GetNeighbors(current)) {
                float stepCost = tileCost[current] + GetStepCost(current, neighbor);
                //Debug.Log("Stepcost: " + stepCost);
                if (!tileCost.ContainsKey(neighbor) || stepCost < tileCost[neighbor]) {
                    if (controller.CanStep(current, neighbor)) {
                        unvisited.Enqueue(neighbor);
                        cameFrom[neighbor] = current;
                        tileCost[neighbor] = stepCost;
                    }
                }
            }

            visited.Add(current);
        }

        if (!visited.Contains(start)) {
            return null;
        }

        Vector2Int pathPos = targetPos;

        while (pathPos != start) {
            path.Add(pathPos);
            pathPos = cameFrom[pathPos];
        }
        path.Reverse();

        return path;
    }

    List<Vector2Int> AstarPathing(Vector2Int targetPos) {
        Dictionary<Vector2Int, Vector2Int> cameFrom = new();
        Dictionary<Vector2Int, int> costToReach = new();
        HashSet<Vector2Int> visited = new();
        List<Vector2Int> path = new();
        

        PriorityQue<Vector2Int> priorityQue = new();
        priorityQue.Enqueue(targetPos, 0);
        costToReach[targetPos] = 0;

        Vector2Int start = controller.GetPosition(transform.position);

        while (priorityQue.Count > 0) {
            Vector2Int currentNode = priorityQue.Dequeue();

            if (!visited.Add(currentNode))
                continue;

            if (currentNode == start)
                break;

            foreach(Vector2Int neighbor in controller.GetNeighbors(currentNode)) {
                if (visited.Contains(neighbor)) continue;
                if (!controller.CanStep(currentNode, neighbor)) continue;
                int terrainCost = controller.map[neighbor].tile.gridType.Cost;

                int moveCost = GetStepCost(neighbor, currentNode) + terrainCost;


                int newCost = costToReach[currentNode] + moveCost;
                if (costToReach.ContainsKey(neighbor) == false || newCost < costToReach[neighbor]) {
                    costToReach[neighbor] = newCost;
                    int prio = newCost + DistanceCost(neighbor, start);
                    priorityQue.Enqueue(neighbor, prio);
                    cameFrom[neighbor] = currentNode;
                }
            }
        }

        if (cameFrom.ContainsKey(start) == false)
            return path;

        Vector2Int pathPos = start;

        while (pathPos != targetPos) {
            pathPos = cameFrom[pathPos];
            path.Add(pathPos);
            
        }

        return path;
    }

    List<Vector2Int> AstarPath(Vector2Int targetPos) {

        //f(n) = g(n) + h(n)

        //        g(n)   cost already paid exact, measured along the path actually taken
        //h(n)   cost still to pay     estimated by the heuristic function
        //f(n)   total estimate        the value the priority queue sorts on

        Dictionary<Vector2Int, Vector2Int> cameFrom = new();
        PriorityQue<Vector2Int> prioQue = new();
        Dictionary<Vector2Int, int> tileCost = new();
        Dictionary<Vector2Int, float> prioCost = new();
        Dictionary<Vector2Int, GridTile> gridTiles = MapGrid.Instance.GetTiles();

        Queue<Vector2Int> unvisited = new();
        List<Vector2Int> visited = new();
        List<Vector2Int> path = new();


        Vector2Int start = controller.GetPosition(transform.position);
        tileCost[start] = 0;

        prioQue.Enqueue(start, 0);
        tileCost[start] = 0;

        while(prioQue.Count > 0) {
            Vector2Int currentNode = prioQue.Dequeue();

            if (currentNode == targetPos)
                break;

            foreach(Vector2Int neighbor in controller.GetNeighbors(currentNode)) {
                if (visited.Contains(neighbor)) continue;
                if (!controller.CanStep(currentNode, neighbor)) continue;

                int neighborCost = 0;
                if (gridTiles[neighbor].gridType != null)
                    neighborCost += gridTiles[neighbor].gridType.Cost;

                int newCost = tileCost[currentNode] + neighborCost;
                if (tileCost.ContainsKey(neighbor) == false || newCost < tileCost[neighbor]) {
                    tileCost[neighbor] = newCost;
                    int prio = newCost + DistanceCost(neighbor, currentNode);
                    prioQue.Enqueue(neighbor, prio);
                    cameFrom[neighbor] = currentNode;
                    visited.Add(neighbor);
                }
            }
        }

        if (!visited.Contains(targetPos)) {
            return path;
        }

        Vector2Int pathPos = targetPos;

        while (pathPos != start) {
            path.Add(pathPos);
            pathPos = cameFrom[pathPos];
        }
        path.Reverse();

        return path;
    }


    int DistanceCost(Vector2Int from, Vector2Int target) {
        int dx = Mathf.Abs(from.x - target.x);
        int dy = Mathf.Abs(from.y - target.y);
        int minAxis = Mathf.Min(dx, dy);
        int maxAxis = Mathf.Max(dx, dy);

        return 14 * minAxis + 10 * (maxAxis - minAxis);
    }

    int DistanceVectorInt(Vector2Int from, Vector2Int target) {
        Vector2Int rangeDir = from - target;
        return Mathf.Max(Mathf.Abs(rangeDir.x), Mathf.Abs(rangeDir.y));
    }

    int GetStepCost(Vector2Int from, Vector2Int target) {
        Vector2Int moveDir = target - from;

        if(moveDir.x != 0 && moveDir.y != 0) {
            return 14;
        }
        else {
            return 10;
        }
    }

    [Button("Idle state")]
    public void SwitchStateIdle() => ChangeState(idleState);

    [Button("Tracking state")]
    public void SwitchStateTracking() => ChangeState(trackingState);

    [Button("Aiming state")]
    public void SwitchStateAiming() => ChangeState(aimingState);

    [Button("Flee state")]
    public void SwitchStateFlee() => ChangeState(fleeState);

}
