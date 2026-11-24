using System.Collections.Generic;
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

    [Header("Automatic: for imported models")]
    public bool autoFromModel;            // a modell saját anyagaiból készít PS2 változatot
    public Renderer[] ignoreRenderers;    // ezeket nem érinti (pl. a kijelölés-jel)
    [Range(0.3f, 1f)] public float cheapBrightness = 0.75f;
    [Range(20f, 300f)] public float cheapSnap = 90f;

    [Header("Timing")]
    public float lingerTime = 0.7f; // mennyi ideig marad szép, miután elfordulsz

    // Ha igaz, az objektum végig szép (pl. amíg a kezedben van)
    public bool holdNice;

    private Renderer[] renderers;
    private float timer;
    private bool isNice;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);

        if (autoFromModel)
            BuildAutoPairs();

        Apply(false);
    }

    // Az importált modell anyagaiból PS2 stílusú (tompább, PS2Lit shaderes) párt készít
    void BuildAutoPairs()
    {
        Shader shader = Shader.Find("TheDemiurge/PS2Lit");
        if (shader == null)
        {
            Debug.LogWarning("TouchSwap: the TheDemiurge/PS2Lit shader was not found, auto mode skipped.");
            return;
        }

        List<MaterialPair> list = new List<MaterialPair>();
        HashSet<Material> seen = new HashSet<Material>();

        foreach (Renderer r in renderers)
        {
            if (IsIgnored(r))
                continue;

            foreach (Material m in r.sharedMaterials)
            {
                if (m == null || seen.Contains(m))
                    continue;
                seen.Add(m);

                Texture tex = null;
                if (m.HasProperty("_BaseMap")) tex = m.GetTexture("_BaseMap");
                else if (m.HasProperty("_MainTex")) tex = m.GetTexture("_MainTex");

                Color col = Color.white;
                if (m.HasProperty("_BaseColor")) col = m.GetColor("_BaseColor");
                else if (m.HasProperty("_Color")) col = m.GetColor("_Color");

                Material cheap = new Material(shader);
                if (tex != null)
                    cheap.SetTexture("_BaseMap", tex);
                cheap.SetColor("_BaseColor", new Color(col.r * cheapBrightness, col.g * cheapBrightness, col.b * cheapBrightness, 1f));
                cheap.SetFloat("_Snap", cheapSnap);

                list.Add(new MaterialPair { cheap = cheap, nice = m });
            }
        }

        pairs = list.ToArray();
    }

    bool IsIgnored(Renderer r)
    {
        if (ignoreRenderers == null)
            return false;

        foreach (Renderer ignored in ignoreRenderers)
        {
            if (ignored == r)
                return true;
        }
        return false;
    }

    // duration: ha 0 vagy kisebb, az alap lingerTime számít
    public void Touch(float duration = 0f)
    {
        float d = duration > 0f ? duration : lingerTime;
        timer = Mathf.Max(timer, d);
    }

    void Update()
    {
        bool shouldBeNice = timer > 0f || holdNice;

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