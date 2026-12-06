using UnityEngine;

// Egyszerû, kódból vezérelt animáció a dolgozó modelljéhez (nincs szükség animációs fájlokra):
// járáskor ugrál és döntött, vágáskor lendít, és mutatja, ha visz valamit.
[RequireComponent(typeof(WorkerNpc))]
public class WorkerAnimator : MonoBehaviour
{
    [Header("References")]
    public Transform model;            // az importált modell (gyerek)
    public GameObject carryObject;     // kis kocka, ami látszik, ha a dolgozó visz valamit
    public Material woodMaterial;
    public Material foodMaterial;

    [Header("Walking")]
    public float walkBob = 0.07f;      // lépésenkénti ugrálás (méter)
    public float walkLean = 8f;        // elõre dõlés (fok)
    public float walkSway = 4f;        // oldalirányú billegés (fok)
    public float walkSpeed = 9f;

    [Header("Working")]
    public float chopLean = 20f;       // elõre dõlés vágáskor (fok)
    public float chopSwing = 25f;      // a lendítés mértéke (fok)
    public float chopSpeed = 10f;

    private WorkerNpc worker;
    private Vector3 baseLocalPosition;
    private Quaternion baseLocalRotation;
    private float feetOffset = -1f;
    private float phase;
    private Renderer carryRenderer;
    private float previousSwing;

    void Start()
    {
        worker = GetComponent<WorkerNpc>();

        if (model == null)
        {
            enabled = false;
            return;
        }

        baseLocalPosition = model.localPosition;
        baseLocalRotation = model.localRotation;

        ModelFitter fitter = GetComponent<ModelFitter>();
        if (fitter != null)
            feetOffset = fitter.groundOffset;

        if (carryObject != null)
        {
            carryRenderer = carryObject.GetComponentInChildren<Renderer>();
            carryObject.SetActive(false);
        }
    }

    void LateUpdate()
    {
        // Minden képkockán az alaphelyzetbõl indulunk
        model.localPosition = baseLocalPosition;
        model.localRotation = baseLocalRotation;

        Vector3 feet = transform.position + Vector3.up * feetOffset;
        float speed = worker.Speed;
        phase += Time.deltaTime;

        if (worker.IsWorking)
        {
            // Vágás: elõre dõlve lendít
            float swing = Mathf.Sin(phase * chopSpeed);

            // A lendítés mélypontján szól az ütés
            if (previousSwing > 0f && swing <= 0f && GameAudio.Instance != null)
                GameAudio.Instance.PlayChopAt(transform.position);
            previousSwing = swing;
            model.RotateAround(feet, transform.right, chopLean + swing * chopSwing);
        }
        else if (speed > 0.15f)
        {
            // Járás: ugrál, elõre dõl, billeg
            float t = phase * walkSpeed * Mathf.Clamp(speed / 3.5f, 0.5f, 1.5f);
            model.position += Vector3.up * Mathf.Abs(Mathf.Sin(t)) * walkBob;
            model.RotateAround(feet, transform.right, walkLean);
            model.RotateAround(feet, transform.forward, Mathf.Sin(t) * walkSway);
        }

        // A cipelt dolog jelzése
        if (carryObject != null)
        {
            carryObject.SetActive(worker.IsCarrying);

            if (worker.IsCarrying && carryRenderer != null)
            {
                Material m = worker.CarryType == ResourceType.Food ? foodMaterial : woodMaterial;
                if (m != null)
                    carryRenderer.sharedMaterial = m;
            }
        }
    }
}