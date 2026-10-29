using System.Collections;
using UnityEngine;

// Ha a raktárban összegyûlt a cél mennyiségû fa, megjelenik a kunyhó.
public class HutBuilder : MonoBehaviour
{
    public Stockpile stockpile;
    public GameObject hut;          // kezdetben inaktív
    public float buildDuration = 2.5f;
    public string message = "The villagers have a home.";
    public float messageDuration = 6f;

    [Header("New villager")]
    public WorkerNpc workerPrefab;   // a kunyhó megépülése után ez jelenik meg
    public Transform spawnPoint;     // a kunyhó elõtt, a NavMesh-en

    [Header("Ending")]
    public EndSequence endSequence; // opcionális: a kunyhó után elindítja a végét

    private bool built;
    private float messageTimer;
    private GUIStyle messageStyle;

    void Start()
    {
        if (hut != null)
            hut.SetActive(false);
    }

    void Update()
    {
        if (messageTimer > 0f)
            messageTimer -= Time.deltaTime;

        if (!built && stockpile != null && hut != null && stockpile.wood >= stockpile.goal)
        {
            built = true;
            StartCoroutine(Build());
        }
    }

    IEnumerator Build()
    {
        // Csak hang: a kunyhót a dolgozó építi, nem a játékos, ezért nincs glitch
        if (GameAudio.Instance != null)
            GameAudio.Instance.PlayDoorOpen();

        hut.SetActive(true);
        hut.transform.localScale = new Vector3(1f, 0.01f, 1f);

        // A kunyhó "kinõ" a földbõl
        float t = 0f;
        while (t < buildDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / buildDuration);
            hut.transform.localScale = new Vector3(1f, Mathf.Max(0.01f, k), 1f);
            yield return null;
        }

        hut.transform.localScale = Vector3.one;

        // Új dolgozó érkezik a kunyhóhoz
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
        if (messageTimer <= 0f)
            return;

        if (messageStyle == null)
        {
            messageStyle = new GUIStyle(GUI.skin.label);
            messageStyle.fontSize = 40;
            messageStyle.alignment = TextAnchor.MiddleCenter;
            messageStyle.normal.textColor = Color.white;
        }

        GUI.Label(new Rect(0, Screen.height * 0.2f, Screen.width, 70f), message, messageStyle);
    }
}