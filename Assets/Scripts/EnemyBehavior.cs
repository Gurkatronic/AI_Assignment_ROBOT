using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnemyController))]
public class EnemyBehavior : MonoBehaviour
{
    EnemyController controller;
    private void Awake()
    {
        controller = GetComponent<EnemyController>();
    }

    private void Start()
    {
        controller.InitializeController();

        controller.SetMoveBuffer(new List<Vector2Int>{ 
            controller.GetPosition(transform.position) + new Vector2Int(1, 0),
            controller.GetPosition(transform.position) + new Vector2Int(2, 0),
            controller.GetPosition(transform.position) + new Vector2Int(3, 0),
            controller.GetPosition(transform.position) + new Vector2Int(3, 1),
            controller.GetPosition(transform.position) + new Vector2Int(3, 2),
            controller.GetPosition(transform.position) + new Vector2Int(3, 3),
        });
    }
    private void Update()
    {
        controller.UpdateController();
    }
}
