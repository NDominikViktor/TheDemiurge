using System.Collections;
using UnityEngine;

// Egy megépíthetõ dolog (kunyhó, szentély). Ha a raktárban van elég nyersanyag,
// a dolgozók felépítik, és az árat levonja a raktárból.
public class HutBuilder : MonoBehaviour
{
    [Header("What to build")]
    public Stockpile stockpile;
    public GameObject hut;              // az épület, kezdetben inaktív
    public float buildDuration = 2.5f;

    [Header("Cost and order")]
    public int woodCost = 10;
    public int foodCost = 0;
    public HutBuilder requiresBuilt;    // opcionális: csak ennek megépülése után válik elérhetõvé

    [Header("Text")]
    public string objectiveText = "Build a hut";
    public string message = "The villagers have a home.";
    public float messageDuration = 6f;

    [Header("New villager")]
    public WorkerNpc workerPrefab;      // opcionális: az épület után ez jelenik meg
    public Transform spawnPoint;

    [Header("Ending")]
    public EndSequence endSequence;     // opcionális: az épület után elindítja a végét

    private bool built;
    private float messageTimer;
    private GUIStyle messageStyle;
    private GUIStyle objectiveStyle;

    public bool IsBuilt
    {
        get { return built; }
    }

    // Elérhetõ-e most az építés (a feltétel épület már áll)
    bool IsAvailable
    {
        get { return !built && (requiresBuilt == null || requiresBuilt.IsBuilt); }
    }

    void Start()
    {
        if (hut != null)
            hut.SetActive(false);
    }

    void Update()
    {
        if (messageTimer > 0f)
            messageTimer -= Time.deltaTime;

        if (!IsAvailable || stockpile == null || hut == null)
            return;

        if (stockpile.wood >= woodCost && stockpile.food >= foodCost)
        {
            built = true;
            stockpile.wood -= woodCost;
            stockpile.food -= foodCost;
            StartCoroutine(Build());
        }
    }

    IEnumerator Build()
    {
        // Csak hang: az épületet a dolgozók építik, nem a játékos, ezért nincs glitch
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayDoorOpen();

        hut.SetActive(true);
        hut.transform.localScale = new Vector3(1f, 0.01f, 1f);

        // Az épület "kinõ" a földbõl
        float t = 0f;
        while (t < buildDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / buildDuration);
            hut.transform.localScale = new Vector3(1f, Mathf.Max(0.01f, k), 1f);
            yield return null;
        }

        hut.transform.localScale = Vector3.one;

        // Új dolgozó érkezik
        if (workerPrefab != null && spawnPoint != null)
        {
            WorkerNpc newWorker = Instantiate(workerPrefab, spawnPoint.position + Vector3.up, Quaternion.identity);
            newWorker.stockpile = stockpile;
        }

        messageTimer = messageDuration;

        if (endSequence != null)
            endSequence.Begin(messageDuration);
    }

    void OnGUI()
    {
        if (messageStyle == null)
        {
            messageStyle = new GUIStyle(GUI.skin.label);
            messageStyle.fontSize = 40;
            messageStyle.alignment = TextAnchor.MiddleCenter;
            messageStyle.normal.textColor = Color.white;

            objectiveStyle = new GUIStyle(GUI.skin.label);
            objectiveStyle.fontSize = 22;
            objectiveStyle.normal.textColor = new Color(0.85f, 0.85f, 0.85f);
        }

        // Aktuális cél a bal felsõ sarokban
        if (IsAvailable && stockpile != null)
        {
            string text = objectiveText + ":  " + stockpile.wood + "/" + woodCost + " wood";
            if (foodCost > 0)
                text += ",  " + stockpile.food + "/" + foodCost + " food";

            GUI.Label(new Rect(20, 105, 800, 36), text, objectiveStyle);
        }

        // Üzenet az építés után
        if (messageTimer > 0f)
            GUI.Label(new Rect(0, Screen.height * 0.2f, Screen.width, 70f), message, messageStyle);
    }
}