using UnityEngine;

// Amihez a játékos hozzáér (rá néz, interaktál), az szép lesz,
// amint elfordul, visszaesik PS2 kinézetre.
public class TouchSwap : MonoBehaviour
{
    [Header("Materials")]
    public Material cheapMaterial; // PS2 look
    public Material niceMaterial;  // detailed look while touched

    [Header("Timing")]
    public float lingerTime = 0.7f; // mennyi ideig marad szép, miután elfordulsz

    private Renderer[] renderers;
    private float timer;
    private bool isNice;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        Apply(false);
    }

    // duration: ha 0 vagy kisebb, az alap lingerTime számít
    public void Touch(float duration = 0f)
    {
        float d = duration > 0f ? duration : lingerTime;
        timer = Mathf.Max(timer, d);
    }

    void Update()
    {
        bool shouldBeNice = timer > 0f;

        if (timer > 0f)
            timer -= Time.deltaTime;

        if (shouldBeNice != isNice)
            Apply(shouldBeNice);
    }

    void Apply(bool nice)
    {
        isNice = nice;
        Material mat = nice ? niceMaterial : cheapMaterial;
        if (mat == null)
            return;

        foreach (Renderer r in renderers)
            r.sharedMaterial = mat;
    }
}