using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class WorkerNpc : MonoBehaviour
{
    [Header("Work")]
    public Stockpile stockpile;
    public float chopTime = 3f;

    private NavMeshAgent agent;
    private Coroutine job;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    // A Nav Mesh Agent komponens az Inspectorban ki van kapcsolva.
    // Itt kapcsoljuk be, miután megtaláltuk a NavMesh-t a dolgozó közelében.
    void Start()
    {
        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 10f, NavMesh.AllAreas))
        {
            agent.enabled = true;
            agent.Warp(hit.position);
        }
        else
        {
            Debug.LogError("WorkerNpc: no NavMesh found within 10 m of the worker. " +
                           "Select the Floor and press Bake on its Nav Mesh Surface.");
        }
    }

    bool Ready
    {
        get { return agent != null && agent.enabled && agent.isOnNavMesh; }
    }

    // Egyszerû mozgás egy pontra (megszakítja a munkát)
    public void MoveTo(Vector3 point)
    {
        StopJob();
        SetDestination(point);
    }

    // Fa kivágása és a fa elvitele a raktárba, amíg a fa el nem fogy
    public void ChopTree(ChoppableTree tree)
    {
        if (tree == null || stockpile == null || !Ready)
            return;

        StopJob();
        job = StartCoroutine(WorkRoutine(tree));
    }

    void StopJob()
    {
        if (job != null)
        {
            StopCoroutine(job);
            job = null;
        }
    }

    bool SetDestination(Vector3 point)
    {
        if (!Ready)
            return false;

        if (NavMesh.SamplePosition(point, out NavMeshHit hit, 3f, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
            return true;
        }
        return false;
    }

    IEnumerator WorkRoutine(ChoppableTree tree)
    {
        while (tree != null && tree.HasWood)
        {
            // Odamegy a fához
            if (!SetDestination(tree.transform.position))
                break;
            yield return WaitUntilArrived();

            // Vág
            yield return new WaitForSeconds(chopTime);
            if (!tree.TakeWood())
                break;

            // Viszi a raktárba
            if (!SetDestination(stockpile.transform.position))
                break;
            yield return WaitUntilArrived();

            stockpile.Add(1);
        }

        job = null;
    }

    IEnumerator WaitUntilArrived()
    {
        // Egy kis várakozás, hogy az útvonal kiszámolódjon
        yield return null;
        while (agent.pathPending || agent.remainingDistance > agent.stoppingDistance + 0.2f)
            yield return null;
    }
}