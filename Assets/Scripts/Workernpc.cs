using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class WorkerNpc : MonoBehaviour
{
    [Header("Work")]
    public Stockpile stockpile;
    public float chopTime = 3f;

    [Header("Selection")]
    public GameObject selectionMarker; // kis jel a fej fölött, kijelöléskor látszik

    private NavMeshAgent agent;
    private Coroutine job;
    private Collider[] colliders;
    private Vector3 originalScale;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        colliders = GetComponentsInChildren<Collider>();
        originalScale = transform.localScale;
    }

    // A Nav Mesh Agent komponens az Inspectorban ki van kapcsolva.
    // Itt kapcsoljuk be, miután megtaláltuk a NavMesh-t a dolgozó közelében.
    void Start()
    {
        SetSelected(false);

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

    public void SetSelected(bool selected)
    {
        if (selectionMarker != null)
            selectionMarker.SetActive(selected);
    }

    // A játékos felveszi a dolgozót: megáll, kicsi lesz, és a kézbe kerül
    public void Grab(Transform holdPoint)
    {
        StopJob();

        if (agent.enabled)
            agent.enabled = false;

        foreach (Collider c in colliders)
            c.enabled = false;

        transform.SetParent(holdPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = originalScale * 0.35f;
    }

    // Leteszi a megadott pontra. Igaz, ha sikerült (a pont bejárható hely)
    public bool Release(Vector3 point)
    {
        if (!NavMesh.SamplePosition(point, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            return false;

        transform.SetParent(null);
        transform.localScale = originalScale;
        transform.rotation = Quaternion.identity;
        transform.position = hit.position;

        foreach (Collider c in colliders)
            c.enabled = true;

        agent.enabled = true;
        agent.Warp(hit.position);
        return true;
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
            yield return new WaitForSeconds(tree.workTime);
            if (!tree.TakeWood())
                break;

            // Viszi a raktárba
            if (!SetDestination(stockpile.transform.position))
                break;
            yield return WaitUntilArrived();

            stockpile.Add(tree.resourceType, 1);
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