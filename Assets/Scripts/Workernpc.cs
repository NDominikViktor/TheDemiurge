using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class WorkerNpc : MonoBehaviour
{
    [Header("Work")]
    public Stockpile stockpile;
    public float chopTime = 3f;

    [Header("Hunger")]
    public float mealInterval = 45f;   // ennyi idõnként kell enni

    [Header("Selection")]
    public GameObject selectionMarker; // kis jel a fej fölött, kijelöléskor látszik

    private NavMeshAgent agent;
    private Coroutine job;
    private Collider[] colliders;
    private Vector3 originalScale;
    private float baseSpeed = 3.5f;
    private float mealTimer;
    private GUIStyle hungerStyle;

    public bool IsHungry { get; private set; }
    public bool IsWorking { get; private set; }     // éppen vág / szed
    public bool IsCarrying { get; private set; }    // visz valamit a raktárba
    public ResourceType CarryType { get; private set; }

    // Az éppen aktuális mozgási sebesség (az animációhoz)
    public float Speed
    {
        get { return agent != null && agent.enabled && agent.isOnNavMesh ? agent.velocity.magnitude : 0f; }
    }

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
            baseSpeed = agent.speed;
            mealTimer = mealInterval;
        }
        else
        {
            Debug.LogError("WorkerNpc: no NavMesh found within 10 m of the worker. " +
                           "Select the Floor and press Bake on its Nav Mesh Surface.");
        }
    }

    void Update()
    {
        if (stockpile == null || !Ready)
            return;

        // Idõnként eszik a raktárból, ha nincs étel, éhes lesz és lassabb
        mealTimer -= Time.deltaTime;
        if (mealTimer > 0f)
            return;

        if (stockpile.TakeFood(1))
        {
            IsHungry = false;
            agent.speed = baseSpeed;
            mealTimer = mealInterval;
        }
        else
        {
            IsHungry = true;
            agent.speed = baseSpeed * 0.4f;
            mealTimer = 1f; // másodpercenként újra megpróbál enni
        }
    }

    void OnGUI()
    {
        if (!IsHungry)
            return;

        Camera cam = Camera.main;
        if (cam == null)
            return;

        Vector3 p = cam.WorldToScreenPoint(transform.position + Vector3.up * 2.2f);
        if (p.z <= 0f)
            return;

        if (hungerStyle == null)
        {
            hungerStyle = new GUIStyle(GUI.skin.label);
            hungerStyle.fontSize = 20;
            hungerStyle.alignment = TextAnchor.MiddleCenter;
            hungerStyle.normal.textColor = new Color(1f, 0.35f, 0.3f);
        }

        GUI.Label(new Rect(p.x - 60f, Screen.height - p.y - 15f, 120f, 30f), "Hungry", hungerStyle);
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
        IsWorking = false;
        IsCarrying = false;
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

            // Vág (a fa felé fordulva)
            FaceTowards(tree.transform.position);
            IsWorking = true;
            yield return new WaitForSeconds(tree.workTime * (IsHungry ? 2f : 1f));
            IsWorking = false;
            if (!tree.TakeWood())
                break;

            IsCarrying = true;
            CarryType = tree.resourceType;

            // Viszi a raktárba
            if (!SetDestination(stockpile.transform.position))
                break;
            yield return WaitUntilArrived();

            stockpile.Add(tree.resourceType, 1);
            IsCarrying = false;
        }

        IsWorking = false;
        IsCarrying = false;
        job = null;
    }

    void FaceTowards(Vector3 target)
    {
        Vector3 dir = target - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(dir);
    }

    IEnumerator WaitUntilArrived()
    {
        // Egy kis várakozás, hogy az útvonal kiszámolódjon
        yield return null;
        while (agent.pathPending || agent.remainingDistance > agent.stoppingDistance + 0.2f)
            yield return null;
    }
}