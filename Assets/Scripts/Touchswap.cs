using UnityEngine;

// Amihez a játékos hozzáér (rá néz, interaktál), az szép lesz,
// amint elfordul, visszaesik PS2 kinézetre.
public class TouchSwap : MonoBehaviour
{
    [System.Serializable]
    public class MaterialPair
    {
        public Material cheap; // PS2 look
        public Material nice;  // detailed look while touched
    }

    [Header("Simple: one material for the whole object")]
    public Material cheapMaterial;
    public Material niceMaterial;

    [Header("Advanced: several materials (e.g. trunk + leaves)")]
    public MaterialPair[] pairs;

    [Header("Timing")]
    public float lingerTime = 0.7f; // mennyi ideig marad szép, miután elfordulsz

    private Renderer[] renderers;
    private float timer;
    private bool isNice;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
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

        // Több anyagos mód: anyagpáronként cserél
        if (pairs != null && pairs.Length > 0)
        {
            foreach (Renderer r in renderers)
            {
                Material[] mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    foreach (MaterialPair pair in pairs)
                    {
                        if (pair.cheap == null || pair.nice == null)
                            continue;

                        if (nice && mats[i] == pair.cheap)
                            mats[i] = pair.nice;
                        else if (!nice && mats[i] == pair.nice)
                            mats[i] = pair.cheap;
                    }
                }
                r.sharedMaterials = mats;
            }
            return;
        }

        // Egyszerû mód: az egész objektum egy anyagot kap
        Material mat = nice ? niceMaterial : cheapMaterial;
        if (mat == null)
            return;

        foreach (Renderer r in renderers)
            r.sharedMaterial = mat;
    }
}