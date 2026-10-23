using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

// Csak teszt: bal egérgombbal kattintasz a padlóra, a kapszula odasétál.
[RequireComponent(typeof(NavMeshAgent))]
public class ClickToMoveTest : MonoBehaviour
{
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        Debug.Log("Agent on NavMesh: " + agent.isOnNavMesh);
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Debug.Log("Click at " + hit.point + " (on NavMesh: " + agent.isOnNavMesh + ")");
                if (agent.isOnNavMesh)
                    agent.SetDestination(hit.point);
            }
        }
    }
}